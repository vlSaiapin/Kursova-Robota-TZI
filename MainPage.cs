using System;
using System.Windows.Forms;

namespace kursach
{
    public partial class MainPage : Form
    {
        private BindingSource bindingSource = new BindingSource();

        public MainPage()
        {
            InitializeComponent();
            SetupGrid();

            bindingSource.DataSource = AppData.Records;
            recordsGrid.DataSource = bindingSource;

            LoadRecords();
        }

        private void SetupGrid()
        {
            recordsGrid.AllowUserToAddRows = false;
            recordsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            recordsGrid.MultiSelect = false;
            recordsGrid.ReadOnly = true;

            recordsGrid.CellFormatting += recordsGrid_CellFormatting;
        }

        private void LoadRecords()
        {
            bindingSource.ResetBindings(false);
            recordsGrid.ClearSelection();
        }

        private void recordsGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 &&
                recordsGrid.Columns[e.ColumnIndex].DataPropertyName == "Password" &&
                e.Value != null)
            {
                e.Value = "*****";
                e.FormattingApplied = true;
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            AddPasswordForm form = new AddPasswordForm();
            form.ShowDialog();

            LoadRecords();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (recordsGrid.CurrentRow == null || recordsGrid.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Оберіть запис для видалення.");
                return;
            }

            PasswordRecord selectedRecord = (PasswordRecord)recordsGrid.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show(
                "Ви точно хочете видалити цей запис?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                AppData.Records.Remove(selectedRecord);
                LoadRecords();
                MessageBox.Show("Запис видалено.");
            }
        }

        private void showPasswordBtn_Click(object sender, EventArgs e)
        {
            if (recordsGrid.CurrentRow == null || recordsGrid.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Оберіть запис.");
                return;
            }

            PasswordRecord selectedRecord = (PasswordRecord)recordsGrid.CurrentRow.DataBoundItem;

            MessageBox.Show(
                $"Сервіс: {selectedRecord.Service}\nЛогін: {selectedRecord.Login}\nПароль: {selectedRecord.Password}",
                "Дані запису",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            StorageService.Save(AppData.MasterPassword);
            MessageBox.Show("Дані збережено.");
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            StorageService.Save(AppData.MasterPassword);
            Application.Exit();
        }
    }
}