using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class LoginForm : Form
    {
        public LoginForm()
        {
            Text = "Currency Converter Application";
            Font = new Font("Segoe UI", 11);
            ClientSize = new Size(420, 260);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            var user = new TextBox { Location = new Point(140, 70), Width = 230 };
            var pass = new TextBox { Location = new Point(140, 120), Width = 230, UseSystemPasswordChar = true };
            var login = Ui.Button("تسجيل الدخول");
            login.SetBounds(140, 175, 230, 40);
            login.Click += (s, e) =>
            {
                if (user.Text == "Admin" && pass.Text == "123") DialogResult = DialogResult.OK;
                else { Ui.Msg("اسم المستخدم أو كلمة المرور غير صحيحة"); pass.Clear(); pass.Focus(); }
            };
            AcceptButton = login;
            Controls.AddRange(new Control[] {
                new Label { Text = "نظام تحويل العملات", Font = new Font("Segoe UI", 16), AutoSize = true, Location = new Point(120, 15) },
                new Label { Text = "اسم المستخدم", AutoSize = true, Location = new Point(25, 73) }, user,
                new Label { Text = "كلمة المرور", AutoSize = true, Location = new Point(25, 123) }, pass, login });
        }
    }
}
