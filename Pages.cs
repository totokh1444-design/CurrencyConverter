using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    // Base class for all pages (abstraction + inheritance)
    public abstract class PageForm : Form
    {
        protected abstract string Title { get; }

        protected PageForm() { RightToLeft = RightToLeft.Yes; }

        // add the main (Fill) control first, then the top rows from bottom to top
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Build();
            Controls.Add(new Label { Text = Title, Dock = DockStyle.Top, Height = 50, Font = new Font("Segoe UI", 16), Padding = new Padding(10) });
        }

        protected abstract void Build();   // polymorphism: each page builds itself
    }

    public class HomePage : PageForm
    {
        protected override string Title { get { return "نظام تحويل العملات"; } }
        protected override void Build()
        {
            Controls.Add(new Label { Dock = DockStyle.Fill, Padding = new Padding(10), Text = "مرحباً بك في نظام تحويل العملات\n\nإدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً\n\nاختر إحدى الوظائف من القائمة الجانبية" });
        }
    }

    public class RatesPage : PageForm
    {
        private readonly RateArchive archive;
        private readonly ComboBox dates = Ui.Combo();
        private readonly DataGridView grid = Ui.Grid("الرمز", "العملة", "لكل دولار");
        private readonly Label info = new Label { Dock = DockStyle.Bottom, Height = 30 };
        public RatesPage(RateArchive archive) { this.archive = archive; }
        protected override string Title { get { return "أسعار العملات اليومية"; } }

        protected override void Build()
        {
            var import = Ui.Button("استيراد JSON");
            import.Click += (s, e) => Import();
            dates.FormatString = "yyyy-MM-dd";
            dates.FormattingEnabled = true;
            dates.SelectedIndexChanged += (s, e) => ShowRates();
            Controls.Add(grid);
            Controls.Add(info);
            Controls.Add(Ui.Row(Ui.Label("التاريخ"), dates, import));
            Reload();
        }

        private void Import()
        {
            using (var dialog = new OpenFileDialog { Filter = "JSON|*.json", Multiselect = true })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                var errors = archive.Import(dialog.FileNames);
                Reload();
                Ui.Msg(errors.Count == 0 ? "تم الاستيراد بنجاح" : string.Join("\n", errors));
            }
        }

        private void Reload()
        {
            dates.Items.Clear();
            foreach (DateTime d in archive.Dates) dates.Items.Add(d);
            if (dates.Items.Count > 0) dates.SelectedIndex = dates.Items.Count - 1;
            else info.Text = "لا توجد أسعار، استورد ملف JSON";
        }

        private void ShowRates()
        {
            DailyRates day = archive.Get((DateTime)dates.SelectedItem);
            grid.Rows.Clear();
            foreach (string code in day.Codes)
                grid.Rows.Add(code, CurrencyName(code), day.Get(code).ToString("F4", CultureInfo.InvariantCulture));
            info.Text = "عدد العملات: " + day.Count + "  |  تاريخ البيانات: " + day.Date.ToString("yyyy-MM-dd");
        }

        private static string CurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "دولار أمريكي";
                case "ILS": return "شيكل";
                case "JOD": return "دينار أردني";
                case "EGP": return "جنيه مصري";
                case "SAR": return "ريال سعودي";
                case "AED": return "درهم إماراتي";
                case "KWD": return "دينار كويتي";
                case "QAR": return "ريال قطري";
                case "BHD": return "دينار بحريني";
                case "OMR": return "ريال عماني";
                case "TRY": return "ليرة تركية";
                default: return code;
            }
        }
    }

    public class ConvertPage : PageForm
    {
        private readonly RateArchive archive;
        private readonly Favorites favorites;
        private readonly Tuple<string, string> pair;
        private readonly ComboBox from = Ui.Combo(), to = Ui.Combo();
        private readonly TextBox amount = new TextBox { Width = 180, Text = "100" };
        private readonly TextBox result = new TextBox { Width = 180, ReadOnly = true };
        private readonly Label rate = Ui.Label("");

        public ConvertPage(RateArchive archive, Favorites favorites, Tuple<string, string> pair)
        { this.archive = archive; this.favorites = favorites; this.pair = pair; }
        protected override string Title { get { return "تحويل العملات"; } }

        protected override void Build()
        {
            DailyRates day = archive.Latest;
            if (day == null) { Controls.Add(new Label { Dock = DockStyle.Fill, Text = "لا توجد أسعار" }); return; }

            foreach (string c in day.Codes) { from.Items.Add(c); to.Items.Add(c); }
            from.SelectedItem = pair != null && day.Has(pair.Item1) ? pair.Item1 : "USD";
            to.SelectedItem = pair != null && day.Has(pair.Item2) ? pair.Item2 : day.Has("ILS") ? "ILS" : "USD";

            var swap = Ui.Button("تبديل العملات");
            var convert = Ui.Button("تحويل");
            var add = Ui.Button("إضافة للمفضلة");
            swap.Click += (s, e) => { object x = from.SelectedItem; from.SelectedItem = to.SelectedItem; to.SelectedItem = x; };
            convert.Click += (s, e) => { if (!Calculate()) Ui.Msg("أدخل مبلغاً رقمياً غير سالب"); };
            add.Click += (s, e) => Ui.Msg(favorites.Add(from.Text, to.Text) ? "تمت الإضافة" : "الزوج موجود مسبقاً");
            from.SelectedIndexChanged += (s, e) => Calculate();
            to.SelectedIndexChanged += (s, e) => Calculate();
            amount.TextChanged += (s, e) => Calculate();

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
            Add(table, Ui.Label("أحدث تاريخ"), Ui.Label(day.Date.ToString("yyyy-MM-dd")));
            Add(table, Ui.Label("من عملة"), from);
            Add(table, Ui.Label("المبلغ"), amount);
            Add(table, Ui.Label(""), swap);
            Add(table, Ui.Label("إلى عملة"), to);
            Add(table, Ui.Label("المبلغ بعد التحويل"), result);
            Add(table, convert, add);
            Add(table, Ui.Label(""), rate);
            Controls.Add(table);
            Calculate();
        }

        private static void Add(TableLayoutPanel t, Control a, Control b) { t.Controls.Add(a); t.Controls.Add(b); }

        private bool Calculate()
        {
            decimal value;
            result.Clear();
            DailyRates day = archive.Latest;
            decimal f = day.Get(from.Text == "" ? "USD" : from.Text), t = day.Get(to.Text == "" ? "USD" : to.Text);
            rate.Text = "\u200E1 " + from.Text + " = " + Converter.Convert(1, f, t).ToString("F6", CultureInfo.InvariantCulture) + " " + to.Text;
            if (!decimal.TryParse(amount.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)) return false;
            try { result.Text = Converter.Convert(value, f, t).ToString("F4", CultureInfo.InvariantCulture) + " " + to.Text; }
            catch (OverflowException) { return false; }
            return true;
        }
    }

    public class FavoritesPage : PageForm
    {
        private readonly Favorites favorites;
        private readonly Action<Tuple<string, string>> use;
        private readonly DataGridView grid = Ui.Grid("من عملة", "إلى عملة");
        public FavoritesPage(Favorites favorites, Action<Tuple<string, string>> use) { this.favorites = favorites; this.use = use; }
        protected override string Title { get { return "التحويلات المفضلة"; } }

        protected override void Build()
        {
            var useButton = Ui.Button("استخدام الزوج");
            var delete = Ui.Button("حذف المحدد");
            useButton.Click += (s, e) => { if (grid.CurrentRow != null) Use(grid.CurrentRow.Index); };
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Use(e.RowIndex); };   // ignore headers
            delete.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                favorites.RemoveAt(grid.CurrentRow.Index);
                Fill();
            };
            Controls.Add(grid);
            Controls.Add(Ui.Row(useButton, delete));
            Fill();
        }

        // BeginInvoke: leave the grid event before this page is disposed
        private void Use(int row)
        {
            var pair = favorites.Pairs[row];
            BeginInvoke(new Action(() => use(pair)));
        }

        private void Fill()
        {
            grid.Rows.Clear();
            foreach (var p in favorites.Pairs) grid.Rows.Add(p.Item1, p.Item2);
        }
    }

    public class HistoryPage : PageForm
    {
        private readonly RateArchive archive;
        private readonly DateTimePicker from = Picker(), to = Picker();
        private readonly ComboBox currency = Ui.Combo();
        private readonly Chart chart = new Chart { Dock = DockStyle.Fill, RightToLeft = RightToLeft.No };
        private readonly Label stats = new Label { Dock = DockStyle.Bottom, Height = 30 };
        public HistoryPage(RateArchive archive) { this.archive = archive; }
        protected override string Title { get { return "التحليل التاريخي مقابل الدولار"; } }

        private static DateTimePicker Picker() { return new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", Width = 140 }; }

        protected override void Build()
        {
            foreach (string c in archive.Dates.SelectMany(d => archive.Get(d).Codes).Distinct())
                if (c != "USD") currency.Items.Add(c);
            if (currency.Items.Count > 0) currency.SelectedIndex = 0;
            if (archive.Dates.Count > 0) { from.Value = archive.Dates[0]; to.Value = archive.Latest.Date; }

            chart.ChartAreas.Add(new ChartArea("area"));
            var draw = Ui.Button("عرض الرسم");
            draw.Click += (s, e) => Draw();
            Controls.Add(chart);
            Controls.Add(stats);
            Controls.Add(Ui.Row(Ui.Label("من تاريخ"), from, Ui.Label("إلى تاريخ"), to, Ui.Label("العملة"), currency, draw));
        }

        private void Draw()
        {
            chart.Series.Clear();
            stats.Text = "";
            if (from.Value.Date > to.Value.Date) { Ui.Msg("تاريخ البداية يجب أن يسبق تاريخ النهاية"); return; }
            var data = archive.History(currency.Text, from.Value, to.Value);
            if (data.Count == 0) { Ui.Msg("لا توجد بيانات في هذه الفترة"); return; }

            var series = new Series(currency.Text) { ChartType = SeriesChartType.Line, BorderWidth = 3, MarkerStyle = MarkerStyle.Circle, MarkerSize = 8, IsXValueIndexed = true, XValueType = ChartValueType.Date };
            foreach (var p in data) series.Points.AddXY(p.Item1, p.Item2);
            chart.Series.Add(series);
            var area = chart.ChartAreas[0];
            area.AxisX.LabelStyle.Format = "MM-dd";
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = currency.Text + " / USD";
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "0.####";
            stats.Text = string.Format(CultureInfo.InvariantCulture, "عدد الأيام: {0}  |  أدنى: {1:F4}  |  أعلى: {2:F4}  |  المتوسط: {3:F4}",
                data.Count, data.Min(p => p.Item2), data.Max(p => p.Item2), data.Average(p => p.Item2));
        }
    }
}
