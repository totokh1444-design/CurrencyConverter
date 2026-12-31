using System;
using System.IO;
using System.Windows.Forms;

namespace CurrencyConverter
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var archive = new RateArchive(new JsonRateReader());
            string folder = Path.Combine(Application.StartupPath, "Data");
            if (Directory.Exists(folder))
            {
                var errors = archive.Import(Directory.GetFiles(folder, "*.json"));
                if (errors.Count > 0) Ui.Msg(string.Join("\n", errors));
            }

            while (true)
            {
                using (var login = new LoginForm())
                    if (login.ShowDialog() != DialogResult.OK) return;
                using (var main = new MainForm(archive))
                {
                    Application.Run(main);
                    if (!main.LoggedOut) return;
                }
            }
        }
    }
}
