using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace kursach
{
    public partial class PasswordEntry : Form
    {
        public PasswordEntry()
        {
            InitializeComponent();

            if (File.Exists("passwords.dat"))
            {
                label1.Text = "Введіть пароль";
            }
            else
            {
                label1.Text = "Створіть пароль";
            }
        }

        private void enterBtn_Click(object sender, EventArgs e)
        {
            string password = passTextbox.Text.Trim();

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введіть пароль!");
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль має бути мінімум 4 символи!");
                return;
            }

            AppData.MasterPassword = password;

            if (File.Exists("passwords.dat"))
            {
                var records = StorageService.Load(AppData.MasterPassword);

                if (records == null)
                {
                    return;
                }

                AppData.Records = records;
            }
            else
            {
                AppData.Records = new List<PasswordRecord>();
                MessageBox.Show("Майстер-пароль створено!");
            }

            MainPage mainPage = new MainPage();
            mainPage.Show();
            Hide();
        }

        private void forgotBtn_Click(object sender, EventArgs e)
        {
            if (!File.Exists("passwords.dat"))
            {
                MessageBox.Show("Файл з даними ще не створений.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Якщо ви скинете майстер-пароль, усі старі збережені паролі будуть видалені. Продовжити?",
                "Скидання майстер-пароля",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                StorageService.DeleteStorage();
                AppData.Records.Clear();
                AppData.MasterPassword = "";

                passTextbox.Clear();
                label1.Text = "Створіть пароль";

                MessageBox.Show("Старі дані видалено. Тепер створіть новий майстер-пароль.");
            }
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}