namespace kursach
{
    partial class MainPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            addBtn = new Button();
            saveBtn = new Button();
            deleteBtn = new Button();
            recordsGrid = new DataGridView();
            serviceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            loginDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            passwordDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            passwordRecordBindingSource = new BindingSource(components);
            exitBtn = new Button();
            showPasswordBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)recordsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)passwordRecordBindingSource).BeginInit();
            SuspendLayout();
            // 
            // addBtn
            // 
            addBtn.BackColor = Color.Tan;
            addBtn.FlatStyle = FlatStyle.Flat;
            addBtn.Location = new Point(38, 309);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(203, 29);
            addBtn.TabIndex = 0;
            addBtn.Text = "Додати";
            addBtn.UseVisualStyleBackColor = false;
            addBtn.Click += addBtn_Click;
            // 
            // saveBtn
            // 
            saveBtn.BackColor = Color.Tan;
            saveBtn.FlatStyle = FlatStyle.Flat;
            saveBtn.Location = new Point(38, 367);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(203, 29);
            saveBtn.TabIndex = 1;
            saveBtn.Text = "Зберегти";
            saveBtn.UseVisualStyleBackColor = false;
            saveBtn.Click += saveBtn_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.BackColor = Color.Tan;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Location = new Point(264, 309);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(203, 29);
            deleteBtn.TabIndex = 3;
            deleteBtn.Text = "Видалити";
            deleteBtn.UseVisualStyleBackColor = false;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // recordsGrid
            // 
            recordsGrid.AllowUserToResizeColumns = false;
            recordsGrid.AutoGenerateColumns = false;
            recordsGrid.BackgroundColor = SystemColors.ControlLight;
            recordsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            recordsGrid.Columns.AddRange(new DataGridViewColumn[] { serviceDataGridViewTextBoxColumn, loginDataGridViewTextBoxColumn, passwordDataGridViewTextBoxColumn });
            recordsGrid.DataSource = passwordRecordBindingSource;
            recordsGrid.Location = new Point(38, 12);
            recordsGrid.Name = "recordsGrid";
            recordsGrid.RowHeadersWidth = 51;
            recordsGrid.Size = new Size(656, 268);
            recordsGrid.TabIndex = 4;
            // 
            // serviceDataGridViewTextBoxColumn
            // 
            serviceDataGridViewTextBoxColumn.DataPropertyName = "Service";
            serviceDataGridViewTextBoxColumn.HeaderText = "Service";
            serviceDataGridViewTextBoxColumn.MinimumWidth = 6;
            serviceDataGridViewTextBoxColumn.Name = "serviceDataGridViewTextBoxColumn";
            serviceDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            serviceDataGridViewTextBoxColumn.Width = 200;
            // 
            // loginDataGridViewTextBoxColumn
            // 
            loginDataGridViewTextBoxColumn.DataPropertyName = "Login";
            loginDataGridViewTextBoxColumn.HeaderText = "Login";
            loginDataGridViewTextBoxColumn.MinimumWidth = 6;
            loginDataGridViewTextBoxColumn.Name = "loginDataGridViewTextBoxColumn";
            loginDataGridViewTextBoxColumn.Width = 200;
            // 
            // passwordDataGridViewTextBoxColumn
            // 
            passwordDataGridViewTextBoxColumn.DataPropertyName = "Password";
            passwordDataGridViewTextBoxColumn.HeaderText = "Password";
            passwordDataGridViewTextBoxColumn.MinimumWidth = 6;
            passwordDataGridViewTextBoxColumn.Name = "passwordDataGridViewTextBoxColumn";
            passwordDataGridViewTextBoxColumn.Width = 200;
            // 
            // passwordRecordBindingSource
            // 
            passwordRecordBindingSource.DataSource = typeof(PasswordRecord);
            // 
            // exitBtn
            // 
            exitBtn.BackColor = Color.Tan;
            exitBtn.FlatStyle = FlatStyle.Flat;
            exitBtn.Location = new Point(264, 367);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(203, 29);
            exitBtn.TabIndex = 5;
            exitBtn.Text = "Вийти";
            exitBtn.UseVisualStyleBackColor = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // showPasswordBtn
            // 
            showPasswordBtn.BackColor = Color.Tan;
            showPasswordBtn.FlatStyle = FlatStyle.Flat;
            showPasswordBtn.Location = new Point(491, 309);
            showPasswordBtn.Name = "showPasswordBtn";
            showPasswordBtn.Size = new Size(203, 29);
            showPasswordBtn.TabIndex = 6;
            showPasswordBtn.Text = "Показати пароль";
            showPasswordBtn.UseVisualStyleBackColor = false;
            showPasswordBtn.Click += showPasswordBtn_Click;
            // 
            // MainPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(726, 425);
            ControlBox = false;
            Controls.Add(showPasswordBtn);
            Controls.Add(exitBtn);
            Controls.Add(recordsGrid);
            Controls.Add(deleteBtn);
            Controls.Add(saveBtn);
            Controls.Add(addBtn);
            Name = "MainPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            ((System.ComponentModel.ISupportInitialize)recordsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)passwordRecordBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button addBtn;
        private Button saveBtn;
        private Button deleteBtn;
        private DataGridView recordsGrid;
        private BindingSource passwordRecordBindingSource;
        private Button exitBtn;
        private Button showPasswordBtn;
        private DataGridViewTextBoxColumn serviceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn loginDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn passwordDataGridViewTextBoxColumn;
    }
}