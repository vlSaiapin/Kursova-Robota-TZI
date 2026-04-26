namespace kursach
{
    partial class PasswordEntry
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            enterBtn = new Button();
            passTextbox = new TextBox();
            exitBtn = new Button();
            forgotBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(145, 148);
            label1.Name = "label1";
            label1.Size = new Size(209, 38);
            label1.TabIndex = 0;
            label1.Text = "Введіть пароль";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(108, 36);
            label2.Name = "label2";
            label2.Size = new Size(286, 46);
            label2.TabIndex = 1;
            label2.Text = "Майстер паролів";
            // 
            // enterBtn
            // 
            enterBtn.BackColor = Color.Tan;
            enterBtn.FlatStyle = FlatStyle.Flat;
            enterBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            enterBtn.Location = new Point(35, 273);
            enterBtn.Name = "enterBtn";
            enterBtn.Size = new Size(209, 47);
            enterBtn.TabIndex = 2;
            enterBtn.Text = "Увійти";
            enterBtn.UseVisualStyleBackColor = false;
            enterBtn.Click += enterBtn_Click;
            // 
            // passTextbox
            // 
            passTextbox.Location = new Point(108, 213);
            passTextbox.Name = "passTextbox";
            passTextbox.Size = new Size(286, 27);
            passTextbox.TabIndex = 3;
            passTextbox.UseSystemPasswordChar = true;
            // 
            // exitBtn
            // 
            exitBtn.BackColor = Color.Tan;
            exitBtn.FlatStyle = FlatStyle.Flat;
            exitBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            exitBtn.Location = new Point(145, 349);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(209, 47);
            exitBtn.TabIndex = 4;
            exitBtn.Text = "Закрити";
            exitBtn.UseVisualStyleBackColor = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // forgotBtn
            // 
            forgotBtn.BackColor = Color.Tan;
            forgotBtn.FlatStyle = FlatStyle.Flat;
            forgotBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            forgotBtn.Location = new Point(270, 273);
            forgotBtn.Name = "forgotBtn";
            forgotBtn.Size = new Size(209, 47);
            forgotBtn.TabIndex = 5;
            forgotBtn.Text = "Забули пароль";
            forgotBtn.UseVisualStyleBackColor = false;
            forgotBtn.Click += forgotBtn_Click;
            // 
            // PasswordEntry
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(510, 425);
            ControlBox = false;
            Controls.Add(forgotBtn);
            Controls.Add(exitBtn);
            Controls.Add(passTextbox);
            Controls.Add(enterBtn);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PasswordEntry";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button enterBtn;
        private TextBox passTextbox;
        private Button exitBtn;
        private Button forgotBtn;
    }
}
