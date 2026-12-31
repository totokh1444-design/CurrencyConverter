using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class MainForm : Form
    {
        public bool LoggedOut { get; private set; }
        private readonly Panel content = new Panel { Dock = DockStyle.Fill };
        private readonly FlowLayoutPanel menu = new FlowLayoutPanel
        { Dock = DockStyle.Right, Width = 200, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Ui.Dark };
        private readonly List<Button> items = new List<Button>();
        private readonly RateArchive archive;
        private readonly Favorites favorites = new Favorites();   // new for every login

        public MainForm(RateArchive archive)
        {
            this.archive = archive;
            Text = "Currency Converter Application";
            Font = new Font("Segoe UI", 11);
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            Controls.Add(content);
            Controls.Add(menu);

            var toggle = MenuButton("☰ القائمة", null);
            toggle.Click += (s, e) =>
            {
                bool collapse = menu.Width > 100;
                menu.Width = collapse ? 55 : 200;
                toggle.Width = menu.Width - 8;
                toggle.Text = collapse ? "☰" : "☰ القائمة";
                foreach (var b in items) b.Visible = !collapse;
            };
            items.Add(MenuButton("الرئيسية", () => Open(new HomePage())));
            items.Add(MenuButton("أسعار العملات", () => Open(new RatesPage(archive))));
            items.Add(MenuButton("تحويل العملات", () => OpenConvert(null)));
            items.Add(MenuButton("المفضلة", () => Open(new FavoritesPage(favorites, OpenConvert))));
            items.Add(MenuButton("التحليل التاريخي", () => Open(new HistoryPage(archive))));
            items.Add(MenuButton("تسجيل الخروج", () => { LoggedOut = true; Close(); }));
            Open(new HomePage());
        }

        private Button MenuButton(string text, Action action)
        {
            var b = Ui.Button(text);
            b.Width = 192; b.Height = 45; b.BackColor = Ui.Dark; b.FlatAppearance.BorderSize = 0;
            if (action != null) b.Click += (s, e) => action();
            menu.Controls.Add(b);
            return b;
        }

        private void OpenConvert(Tuple<string, string> pair) { Open(new ConvertPage(archive, favorites, pair)); }

        // shows a child Form inside the panel
        private void Open(PageForm page)
        {
            while (content.Controls.Count > 0) content.Controls[0].Dispose();
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            content.Controls.Add(page);
            page.Show();
        }
    }
}
