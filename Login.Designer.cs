namespace ComputerShopMS
{
    partial class FormLogin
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
            this.components = new System.ComponentModel.Container();
            this.LbHeading = new System.Windows.Forms.Label();
            this.LbUsername = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TxtBxUsername = new System.Windows.Forms.TextBox();
            this.TxtBxPassword = new System.Windows.Forms.TextBox();
            this.BtnLogin = new System.Windows.Forms.Button();
            this.LbFrgtPswrd = new System.Windows.Forms.Label();
            this.LbLoginPage = new System.Windows.Forms.Label();
            this.LbLine = new System.Windows.Forms.Label();
            this.BtnClear = new System.Windows.Forms.Button();
            this.Gn2Ellipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.Gn2Ellipse2 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.ChkBxPswrd = new System.Windows.Forms.CheckBox();
            this.LbAlreadyAcc = new System.Windows.Forms.Label();
            this.BtnSignUp = new System.Windows.Forms.Button();
            this.PicBxComputer = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PicBxComputer)).BeginInit();
            this.SuspendLayout();
            // 
            // LbHeading
            // 
            this.LbHeading.AutoSize = true;
            this.LbHeading.Font = new System.Drawing.Font("Gill Sans MT", 18F, System.Drawing.FontStyle.Bold);
            this.LbHeading.ForeColor = System.Drawing.Color.Firebrick;
            this.LbHeading.Location = new System.Drawing.Point(45, 15);
            this.LbHeading.Name = "LbHeading";
            this.LbHeading.Size = new System.Drawing.Size(435, 51);
            this.LbHeading.TabIndex = 2;
            this.LbHeading.Text = "FALCON COMPUTERS";
            this.LbHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbUsername
            // 
            this.LbUsername.AutoSize = true;
            this.LbUsername.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbUsername.Location = new System.Drawing.Point(143, 190);
            this.LbUsername.Name = "LbUsername";
            this.LbUsername.Size = new System.Drawing.Size(111, 29);
            this.LbUsername.TabIndex = 3;
            this.LbUsername.Text = "Username";
            this.LbUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(143, 260);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Password";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtBxUsername
            // 
            this.TxtBxUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBxUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxUsername.Location = new System.Drawing.Point(287, 190);
            this.TxtBxUsername.Name = "TxtBxUsername";
            this.TxtBxUsername.Size = new System.Drawing.Size(320, 34);
            this.TxtBxUsername.TabIndex = 4;
            // 
            // TxtBxPassword
            // 
            this.TxtBxPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBxPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxPassword.Location = new System.Drawing.Point(287, 257);
            this.TxtBxPassword.Name = "TxtBxPassword";
            this.TxtBxPassword.Size = new System.Drawing.Size(320, 34);
            this.TxtBxPassword.TabIndex = 5;
            this.TxtBxPassword.UseSystemPasswordChar = true;
            // 
            // BtnLogin
            // 
            this.BtnLogin.AutoSize = true;
            this.BtnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnLogin.FlatAppearance.BorderSize = 0;
            this.BtnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLogin.Font = new System.Drawing.Font("Gill Sans MT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnLogin.ForeColor = System.Drawing.Color.Snow;
            this.BtnLogin.Location = new System.Drawing.Point(143, 420);
            this.BtnLogin.Name = "BtnLogin";
            this.BtnLogin.Size = new System.Drawing.Size(150, 43);
            this.BtnLogin.TabIndex = 1;
            this.BtnLogin.Text = "Login";
            this.BtnLogin.UseVisualStyleBackColor = false;
            this.BtnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            // 
            // LbFrgtPswrd
            // 
            this.LbFrgtPswrd.AutoSize = true;
            this.LbFrgtPswrd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LbFrgtPswrd.Font = new System.Drawing.Font("Gill Sans MT", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbFrgtPswrd.ForeColor = System.Drawing.Color.SteelBlue;
            this.LbFrgtPswrd.Location = new System.Drawing.Point(419, 360);
            this.LbFrgtPswrd.Name = "LbFrgtPswrd";
            this.LbFrgtPswrd.Size = new System.Drawing.Size(188, 29);
            this.LbFrgtPswrd.TabIndex = 7;
            this.LbFrgtPswrd.Text = "Forgot Password ?";
            this.LbFrgtPswrd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LbFrgtPswrd.Click += new System.EventHandler(this.LbFrgtPswrd_Click);
            // 
            // LbLoginPage
            // 
            this.LbLoginPage.AutoSize = true;
            this.LbLoginPage.Font = new System.Drawing.Font("Gill Sans MT", 14F, System.Drawing.FontStyle.Bold);
            this.LbLoginPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.LbLoginPage.Location = new System.Drawing.Point(155, 80);
            this.LbLoginPage.Name = "LbLoginPage";
            this.LbLoginPage.Size = new System.Drawing.Size(204, 39);
            this.LbLoginPage.TabIndex = 9;
            this.LbLoginPage.Text = "LOGIN PAGE";
            this.LbLoginPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbLine
            // 
            this.LbLine.BackColor = System.Drawing.Color.Snow;
            this.LbLine.Font = new System.Drawing.Font("Gill Sans MT", 14F, System.Drawing.FontStyle.Bold);
            this.LbLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.LbLine.Location = new System.Drawing.Point(0, 150);
            this.LbLine.Name = "LbLine";
            this.LbLine.Size = new System.Drawing.Size(778, 4);
            this.LbLine.TabIndex = 10;
            this.LbLine.Text = "LOGIN PAGE";
            this.LbLine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BtnClear
            // 
            this.BtnClear.AutoSize = true;
            this.BtnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnClear.FlatAppearance.BorderSize = 0;
            this.BtnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClear.Font = new System.Drawing.Font("Gill Sans MT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnClear.ForeColor = System.Drawing.Color.Snow;
            this.BtnClear.Location = new System.Drawing.Point(452, 420);
            this.BtnClear.Name = "BtnClear";
            this.BtnClear.Size = new System.Drawing.Size(150, 43);
            this.BtnClear.TabIndex = 2;
            this.BtnClear.Text = "Clear";
            this.BtnClear.UseVisualStyleBackColor = false;
            this.BtnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // Gn2Ellipse1
            // 
            this.Gn2Ellipse1.BorderRadius = 10;
            this.Gn2Ellipse1.TargetControl = this.BtnLogin;
            // 
            // Gn2Ellipse2
            // 
            this.Gn2Ellipse2.BorderRadius = 10;
            this.Gn2Ellipse2.TargetControl = this.BtnClear;
            // 
            // ChkBxPswrd
            // 
            this.ChkBxPswrd.AutoSize = true;
            this.ChkBxPswrd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ChkBxPswrd.Font = new System.Drawing.Font("Gill Sans MT", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkBxPswrd.Location = new System.Drawing.Point(452, 313);
            this.ChkBxPswrd.Name = "ChkBxPswrd";
            this.ChkBxPswrd.Size = new System.Drawing.Size(155, 27);
            this.ChkBxPswrd.TabIndex = 6;
            this.ChkBxPswrd.Text = "Show Password";
            this.ChkBxPswrd.UseVisualStyleBackColor = true;
            this.ChkBxPswrd.CheckedChanged += new System.EventHandler(this.ChkBxPswrd_CheckedChanged);
            // 
            // LbAlreadyAcc
            // 
            this.LbAlreadyAcc.AutoSize = true;
            this.LbAlreadyAcc.Font = new System.Drawing.Font("Gill Sans MT", 9F, System.Drawing.FontStyle.Bold);
            this.LbAlreadyAcc.Location = new System.Drawing.Point(295, 520);
            this.LbAlreadyAcc.Name = "LbAlreadyAcc";
            this.LbAlreadyAcc.Size = new System.Drawing.Size(162, 27);
            this.LbAlreadyAcc.TabIndex = 31;
            this.LbAlreadyAcc.Text = "No Account Yet ?";
            this.LbAlreadyAcc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnSignUp
            // 
            this.BtnSignUp.AutoSize = true;
            this.BtnSignUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSignUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSignUp.Font = new System.Drawing.Font("Gill Sans MT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSignUp.ForeColor = System.Drawing.Color.Snow;
            this.BtnSignUp.Location = new System.Drawing.Point(226, 562);
            this.BtnSignUp.Name = "BtnSignUp";
            this.BtnSignUp.Size = new System.Drawing.Size(300, 45);
            this.BtnSignUp.TabIndex = 3;
            this.BtnSignUp.Text = "SignUp";
            this.BtnSignUp.UseVisualStyleBackColor = false;
            this.BtnSignUp.Click += new System.EventHandler(this.BtnSignUp_Click);
            // 
            // PicBxComputer
            // 
            this.PicBxComputer.Image = global::ComputerShopMS.Properties.Resources.Desktop256;
            this.PicBxComputer.Location = new System.Drawing.Point(626, 30);
            this.PicBxComputer.Name = "PicBxComputer";
            this.PicBxComputer.Size = new System.Drawing.Size(80, 80);
            this.PicBxComputer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicBxComputer.TabIndex = 1;
            this.PicBxComputer.TabStop = false;
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(778, 644);
            this.Controls.Add(this.LbAlreadyAcc);
            this.Controls.Add(this.BtnSignUp);
            this.Controls.Add(this.ChkBxPswrd);
            this.Controls.Add(this.BtnClear);
            this.Controls.Add(this.LbLine);
            this.Controls.Add(this.LbLoginPage);
            this.Controls.Add(this.LbFrgtPswrd);
            this.Controls.Add(this.BtnLogin);
            this.Controls.Add(this.TxtBxPassword);
            this.Controls.Add(this.TxtBxUsername);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LbUsername);
            this.Controls.Add(this.LbHeading);
            this.Controls.Add(this.PicBxComputer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.FormLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PicBxComputer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PicBxComputer;
        private System.Windows.Forms.Label LbHeading;
        private System.Windows.Forms.Label LbUsername;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TxtBxUsername;
        private System.Windows.Forms.TextBox TxtBxPassword;
        private System.Windows.Forms.Button BtnLogin;
        private System.Windows.Forms.Label LbFrgtPswrd;
        private System.Windows.Forms.Label LbLoginPage;
        private System.Windows.Forms.Label LbLine;
        private System.Windows.Forms.Button BtnClear;
        private Guna.UI2.WinForms.Guna2Elipse Gn2Ellipse1;
        private Guna.UI2.WinForms.Guna2Elipse Gn2Ellipse2;
        private System.Windows.Forms.CheckBox ChkBxPswrd;
        private System.Windows.Forms.Label LbAlreadyAcc;
        private System.Windows.Forms.Button BtnSignUp;
    }
}