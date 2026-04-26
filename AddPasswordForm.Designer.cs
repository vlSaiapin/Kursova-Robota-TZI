namespace kursach
{
    partial class AddPasswordForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            serviceBox = new TextBox();
            passwordBox = new TextBox();
            loginBox = new TextBox();
            saveBtn = new Button();
            closeBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(100, 63);
            label1.Name = "label1";
            label1.Size = new Size(71, 28);
            label1.TabIndex = 0;
            label1.Text = "Сервіс";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(100, 148);
            label2.Name = "label2";
            label2.Size = new Size(62, 28);
            label2.TabIndex = 1;
            label2.Text = "Логін";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(100, 239);
            label3.Name = "label3";
            label3.Size = new Size(81, 28);
            label3.TabIndex = 2;
            label3.Text = "Пароль";
            // 
            // serviceBox
            // 
            serviceBox.Location = new Point(213, 67);
            serviceBox.Name = "serviceBox";
            serviceBox.Size = new Size(230, 27);
            serviceBox.TabIndex = 3;
            // 
            // passwordBox
            // 
            passwordBox.Location = new Point(213, 243);
            passwordBox.Name = "passwordBox";
            passwordBox.Size = new Size(230, 27);
            passwordBox.TabIndex = 4;
            // 
            // loginBox
            // 
            loginBox.Location = new Point(213, 152);
            loginBox.Name = "loginBox";
            loginBox.Size = new Size(230, 27);
            loginBox.TabIndex = 5;
            // 
            // saveBtn
            // 
            saveBtn.BackColor = Color.Tan;
            saveBtn.FlatStyle = FlatStyle.Flat;
            saveBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            saveBtn.Location = new Point(90, 322);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(136, 61);
            saveBtn.TabIndex = 6;
            saveBtn.Text = "Зберегти";
            saveBtn.UseVisualStyleBackColor = false;
            saveBtn.Click += saveBtn_Click;
            // 
            // closeBtn
            // 
            closeBtn.BackColor = Color.Tan;
            closeBtn.FlatStyle = FlatStyle.Flat;
            closeBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            closeBtn.ForeColor = SystemColors.WindowText;
            closeBtn.Location = new Point(307, 322);
            closeBtn.Name = "closeBtn";
            closeBtn.Size = new Size(136, 61);
            closeBtn.TabIndex = 7;
            closeBtn.Text = "Закрити";
            closeBtn.UseVisualStyleBackColor = false;
            closeBtn.Click += exitBtn_Click;
            // 
            // AddPasswordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(510, 425);
            ControlBox = false;
            Controls.Add(closeBtn);
            Controls.Add(saveBtn);
            Controls.Add(loginBox);
            Controls.Add(passwordBox);
            Controls.Add(serviceBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddPasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = " ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox serviceBox;
        private TextBox passwordBox;
        private TextBox loginBox;
        private Button saveBtn;
        private Button closeBtn;
    }
}