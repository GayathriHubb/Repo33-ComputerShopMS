namespace ComputerShopMS
{
    partial class FormForgotPassword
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
            this.TxtBxEmail = new System.Windows.Forms.TextBox();
            this.TxtBxUsername = new System.Windows.Forms.TextBox();
            this.LbEmail = new System.Windows.Forms.Label();
            this.LbUsername = new System.Windows.Forms.Label();
            this.BtnResetPswrd = new System.Windows.Forms.Button();
            this.LbPassword = new System.Windows.Forms.Label();
            this.TxtBxPassword = new System.Windows.Forms.TextBox();
            this.ChkBxPswrd = new System.Windows.Forms.CheckBox();
            this.PicBxComputer = new System.Windows.Forms.PictureBox();
            this.BtnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.PicBxComputer)).BeginInit();
            this.SuspendLayout();
            // 
            // TxtBxEmail
            // 
            this.TxtBxEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBxEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxEmail.Location = new System.Drawing.Point(222, 224);
            this.TxtBxEmail.Name = "TxtBxEmail";
            this.TxtBxEmail.Size = new System.Drawing.Size(320, 34);
            this.TxtBxEmail.TabIndex = 10;
            // 
            // TxtBxUsername
            // 
            this.TxtBxUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBxUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxUsername.Location = new System.Drawing.Point(222, 157);
            this.TxtBxUsername.Name = "TxtBxUsername";
            this.TxtBxUsername.Size = new System.Drawing.Size(320, 34);
            this.TxtBxUsername.TabIndex = 9;
            // 
            // LbEmail
            // 
            this.LbEmail.AutoSize = true;
            this.LbEmail.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbEmail.Location = new System.Drawing.Point(123, 227);
            this.LbEmail.Name = "LbEmail";
            this.LbEmail.Size = new System.Drawing.Size(66, 29);
            this.LbEmail.TabIndex = 8;
            this.LbEmail.Text = "Email";
            this.LbEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LbUsername
            // 
            this.LbUsername.AutoSize = true;
            this.LbUsername.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbUsername.Location = new System.Drawing.Point(78, 157);
            this.LbUsername.Name = "LbUsername";
            this.LbUsername.Size = new System.Drawing.Size(111, 29);
            this.LbUsername.TabIndex = 7;
            this.LbUsername.Text = "Username";
            this.LbUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnResetPswrd
            // 
            this.BtnResetPswrd.AutoSize = true;
            this.BtnResetPswrd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnResetPswrd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnResetPswrd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnResetPswrd.Font = new System.Drawing.Font("Gill Sans MT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnResetPswrd.ForeColor = System.Drawing.Color.Snow;
            this.BtnResetPswrd.Location = new System.Drawing.Point(251, 306);
            this.BtnResetPswrd.Name = "BtnResetPswrd";
            this.BtnResetPswrd.Size = new System.Drawing.Size(186, 43);
            this.BtnResetPswrd.TabIndex = 11;
            this.BtnResetPswrd.Text = "Reset Password";
            this.BtnResetPswrd.UseVisualStyleBackColor = false;
            this.BtnResetPswrd.Click += new System.EventHandler(this.BtnResetPswrd_Click);
            // 
            // LbPassword
            // 
            this.LbPassword.AutoSize = true;
            this.LbPassword.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbPassword.Location = new System.Drawing.Point(12, 382);
            this.LbPassword.Name = "LbPassword";
            this.LbPassword.Size = new System.Drawing.Size(211, 29);
            this.LbPassword.TabIndex = 12;
            this.LbPassword.Text = "Generated Password";
            this.LbPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtBxPassword
            // 
            this.TxtBxPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBxPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxPassword.Location = new System.Drawing.Point(245, 382);
            this.TxtBxPassword.Name = "TxtBxPassword";
            this.TxtBxPassword.Size = new System.Drawing.Size(320, 34);
            this.TxtBxPassword.TabIndex = 20;
            this.TxtBxPassword.UseSystemPasswordChar = true;
            // 
            // ChkBxPswrd
            // 
            this.ChkBxPswrd.AutoSize = true;
            this.ChkBxPswrd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ChkBxPswrd.Font = new System.Drawing.Font("Gill Sans MT", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkBxPswrd.Location = new System.Drawing.Point(416, 434);
            this.ChkBxPswrd.Name = "ChkBxPswrd";
            this.ChkBxPswrd.Size = new System.Drawing.Size(155, 27);
            this.ChkBxPswrd.TabIndex = 26;
            this.ChkBxPswrd.Text = "Show Password";
            this.ChkBxPswrd.UseVisualStyleBackColor = true;
            this.ChkBxPswrd.CheckedChanged += new System.EventHandler(this.ChkBxPswrd_CheckedChanged);
            // 
            // PicBxComputer
            // 
            this.PicBxComputer.Image = global::ComputerShopMS.Properties.Resources.Forgot_Password;
            this.PicBxComputer.Location = new System.Drawing.Point(297, 40);
            this.PicBxComputer.Name = "PicBxComputer";
            this.PicBxComputer.Size = new System.Drawing.Size(80, 80);
            this.PicBxComputer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicBxComputer.TabIndex = 2;
            this.PicBxComputer.TabStop = false;
            // 
            // BtnBack
            // 
            this.BtnBack.AutoSize = true;
            this.BtnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnBack.Font = new System.Drawing.Font("Gill Sans MT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnBack.ForeColor = System.Drawing.Color.Snow;
            this.BtnBack.Location = new System.Drawing.Point(471, 478);
            this.BtnBack.Name = "BtnBack";
            this.BtnBack.Size = new System.Drawing.Size(100, 43);
            this.BtnBack.TabIndex = 27;
            this.BtnBack.Text = "Back";
            this.BtnBack.UseVisualStyleBackColor = false;
            this.BtnBack.Visible = false;
            // 
            // FormForgotPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.ClientSize = new System.Drawing.Size(678, 544);
            this.Controls.Add(this.BtnBack);
            this.Controls.Add(this.ChkBxPswrd);
            this.Controls.Add(this.TxtBxPassword);
            this.Controls.Add(this.LbPassword);
            this.Controls.Add(this.BtnResetPswrd);
            this.Controls.Add(this.TxtBxEmail);
            this.Controls.Add(this.TxtBxUsername);
            this.Controls.Add(this.LbEmail);
            this.Controls.Add(this.LbUsername);
            this.Controls.Add(this.PicBxComputer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormForgotPassword";
            this.Text = "ForgotPassword";
            ((System.ComponentModel.ISupportInitialize)(this.PicBxComputer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PicBxComputer;
        private System.Windows.Forms.TextBox TxtBxEmail;
        private System.Windows.Forms.TextBox TxtBxUsername;
        private System.Windows.Forms.Label LbEmail;
        private System.Windows.Forms.Label LbUsername;
        private System.Windows.Forms.Button BtnResetPswrd;
        private System.Windows.Forms.Label LbPassword;
        private System.Windows.Forms.TextBox TxtBxPassword;
        private System.Windows.Forms.CheckBox ChkBxPswrd;
        private System.Windows.Forms.Button BtnBack;
    }
}