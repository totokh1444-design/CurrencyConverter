using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    static class Ui
    {
        public static readonly Color Dark = Color.FromArgb(23, 58, 94);
        public static readonly Color Blue = Color.FromArgb(36, 107, 160);

        public static void Msg(string text)
        {
            MessageBox.Show(text, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
        public static Button Button(string text)
        {
            return new Button { Text = text, Width = 150, Height = 35, BackColor = Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        }
        public static Label Label(string text) { return new Label { Text = text, AutoSize = true, Margin = new Padding(8) }; }
        public static ComboBox Combo() { return new ComboBox { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList }; }
        public static DataGridView Grid(params string[] headers)
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White
            };
            foreach (string h in headers) g.Columns.Add(h, h);
            return g;
        }
        public static FlowLayoutPanel Row(params Control[] controls)
        {
            var p = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
            p.Controls.AddRange(controls);
            return p;
        }
    }
}
