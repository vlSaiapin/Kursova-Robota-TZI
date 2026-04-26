using System;
using System.Windows.Forms;

namespace kursach
{
    public partial class AddPasswordForm : Form
    {
        public AddPasswordForm()
        {
            InitializeComponent();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            string service = serviceBox.Text.Trim();
            string login = loginBox.Text.Trim();
            string password = passwordBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(service) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заповніть усі поля!");
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль має бути мінімум 4 символи!");
                return;
            }

            PasswordRecord record = new PasswordRecord
            {
                Service = service,
                Login = login,
                Password = password
            };

            AppData.Records.Add(record);

            MessageBox.Show("Запис додано.");
            Close();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}