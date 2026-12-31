using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    // Data for one day
    public class DailyRates
    {
        private readonly Dictionary<string, decimal> rates;   // encapsulation
        public DateTime Date { get; private set; }
        public DailyRates(DateTime date, Dictionary<string, decimal> r) { Date = date; rates = r; }
        public IEnumerable<string> Codes { get { return rates.Keys; } }
        public int Count { get { return rates.Count; } }
        public bool Has(string code) { return rates.ContainsKey(code); }
        public decimal Get(string code) { return rates[code]; }
    }

    public interface IRateReader { DailyRates Read(string path); }

    public class JsonRateReader : IRateReader
    {
        private class Dto
        {
            public string date { get; set; }
            public string @base { get; set; }
            public Dictionary<string, decimal> rates { get; set; }
        }

        public DailyRates Read(string path)
        {
            Dto d = new JavaScriptSerializer().Deserialize<Dto>(File.ReadAllText(path));
            DateTime date;
            if (d == null || !DateTime.TryParseExact(d.date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new FormatException("التاريخ غير صالح");
            if (d.@base != "USD" || d.rates == null || !d.rates.ContainsKey("USD") || d.rates["USD"] != 1m)
                throw new FormatException("يجب أن يكون الدولار هو الأساس بسعر 1");
            foreach (var p in d.rates)
                if (p.Value <= 0) throw new FormatException("سعر غير موجب: " + p.Key);
            return new DailyRates(date, d.rates);
        }
    }

    public class RateArchive
    {
        private readonly SortedList<DateTime, DailyRates> days = new SortedList<DateTime, DailyRates>();
        private readonly IRateReader reader;
        public RateArchive(IRateReader reader) { this.reader = reader; }
        public IList<DateTime> Dates { get { return days.Keys; } }
        public DailyRates Latest { get { return days.Count == 0 ? null : days.Values[days.Count - 1]; } }
        public DailyRates Get(DateTime date) { return days[date]; }

        // returns the error messages; a file with an existing date replaces it
        public List<string> Import(IEnumerable<string> paths)
        {
            var errors = new List<string>();
            foreach (string path in paths)
            {
                try { DailyRates r = reader.Read(path); days[r.Date] = r; }
                catch (Exception ex) { errors.Add(Path.GetFileName(path) + ": " + ex.Message); }
            }
            return errors;
        }

        public List<Tuple<DateTime, decimal>> History(string code, DateTime from, DateTime to)
        {
            var list = new List<Tuple<DateTime, decimal>>();
            foreach (var p in days)
                if (p.Key >= from.Date && p.Key <= to.Date && p.Value.Has(code))
                    list.Add(Tuple.Create(p.Key, p.Value.Get(code)));
            return list;
        }
    }

    public static class Converter
    {
        public static decimal Convert(decimal amount, decimal rateFrom, decimal rateTo)
        {
            return amount * rateTo / rateFrom;
        }
    }

    // Lives only during one login session
    public class Favorites
    {
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();
        public IList<Tuple<string, string>> Pairs { get { return pairs; } }
        public bool Add(string from, string to)
        {
            var pair = Tuple.Create(from, to);
            if (pairs.Contains(pair)) return false;
            pairs.Add(pair);
            return true;
        }
        public void RemoveAt(int i) { pairs.RemoveAt(i); }
    }
}
