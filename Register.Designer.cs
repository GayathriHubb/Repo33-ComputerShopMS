namespace ComputerShopMS
{
    partial class FormRegister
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
            this.BtnClear = new System.Windows.Forms.Button();
            this.LbLine = new System.Windows.Forms.Label();
            this.LbLoginPage = new System.Windows.Forms.Label();
            this.BtnSignUp = new System.Windows.Forms.Button();
            this.TxtBxPassword = new System.Windows.Forms.TextBox();
            this.TxtBxUsername = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LbUsername = new System.Windows.Forms.Label();
            this.LbHeading = new System.Windows.Forms.Label();
            this.Gn2Ellipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.Gn2Ellipse2 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.ChkBxPswrd = new System.Windows.Forms.CheckBox();
            this.TxtBxCnfrmPswrd = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.BtnSignIn = new System.Windows.Forms.Button();
            this.LbAlreadyAcc = new System.Windows.Forms.Label();
            this.TxtBxEmail = new System.Windows.Forms.TextBox();
            this.LbEmail = new System.Windows.Forms.Label();
            this.PicBxComputer = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PicBxComputer)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnClear
            // 
            this.BtnClear.AutoSize = true;
            this.BtnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClear.Font = new System.Drawing.Font("Gill Sans MT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnClear.ForeColor = System.Drawing.Color.Snow;
            this.BtnClear.Location = new System.Drawing.Point(444, 462);
            this.BtnClear.Name = "BtnClear";
            this.BtnClear.Size = new System.Drawing.Size(150, 43);
            this.BtnClear.TabIndex = 2;
            this.BtnClear.Text = "Clear";
            this.BtnClear.UseVisualStyleBackColor = false;
            this.BtnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // LbLine
            // 
            this.LbLine.BackColor = System.Drawing.Color.Snow;
            this.LbLine.Font = new System.Drawing.Font("Gill Sans MT", 14F, System.Drawing.FontStyle.Bold);
            this.LbLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.LbLine.Location = new System.Drawing.Point(0, 160);
            this.LbLine.Name = "LbLine";
            this.LbLine.Size = new System.Drawing.Size(778, 4);
            this.LbLine.TabIndex = 23;
            this.LbLine.Text = "LOGIN PAGE";
            this.LbLine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbLoginPage
            // 
            this.LbLoginPage.AutoSize = true;
            this.LbLoginPage.Font = new System.Drawing.Font("Gill Sans MT", 14F, System.Drawing.FontStyle.Bold);
            this.LbLoginPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.LbLoginPage.Location = new System.Drawing.Point(155, 92);
            this.LbLoginPage.Name = "LbLoginPage";
            this.LbLoginPage.Size = new System.Drawing.Size(220, 39);
            this.LbLoginPage.TabIndex = 22;
            this.LbLoginPage.Text = "SIGNUP PAGE";
            this.LbLoginPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BtnSignUp
            // 
            this.BtnSignUp.AutoSize = true;
            this.BtnSignUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSignUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSignUp.Font = new System.Drawing.Font("Gill Sans MT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSignUp.ForeColor = System.Drawing.Color.Snow;
            this.BtnSignUp.Location = new System.Drawing.Point(135, 462);
            this.BtnSignUp.Name = "BtnSignUp";
            this.BtnSignUp.Size = new System.Drawing.Size(150, 43);
            this.BtnSignUp.TabIndex = 1;
            this.BtnSignUp.Text = "SignUp";
            this.BtnSignUp.UseVisualStyleBackColor = false;
            this.BtnSignUp.Click += new System.EventHandler(this.BtnSignUp_Click);
            // 
            // TxtBxPassword
            // 
            this.TxtBxPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBxPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxPassword.Location = new System.Drawing.Point(275, 244);
            this.TxtBxPassword.Name = "TxtBxPassword";
            this.TxtBxPassword.Size = new System.Drawing.Size(350, 34);
            this.TxtBxPassword.TabIndex = 5;
            this.TxtBxPassword.UseSystemPasswordChar = true;
            // 
            // TxtBxUsername
            // 
            this.TxtBxUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBxUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxUsername.Location = new System.Drawing.Point(275, 189);
            this.TxtBxUsername.Name = "TxtBxUsername";
            this.TxtBxUsername.Size = new System.Drawing.Size(350, 34);
            this.TxtBxUsername.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(147, 245);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 29);
            this.label2.TabIndex = 17;
            this.label2.Text = "Password";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LbUsername
            // 
            this.LbUsername.AutoSize = true;
            this.LbUsername.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbUsername.Location = new System.Drawing.Point(140, 189);
            this.LbUsername.Name = "LbUsername";
            this.LbUsername.Size = new System.Drawing.Size(111, 29);
            this.LbUsername.TabIndex = 16;
            this.LbUsername.Text = "Username";
            this.LbUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LbHeading
            // 
            this.LbHeading.AutoSize = true;
            this.LbHeading.Font = new System.Drawing.Font("Gill Sans MT", 18F, System.Drawing.FontStyle.Bold);
            this.LbHeading.ForeColor = System.Drawing.Color.Firebrick;
            this.LbHeading.Location = new System.Drawing.Point(45, 27);
            this.LbHeading.Name = "LbHeading";
            this.LbHeading.Size = new System.Drawing.Size(435, 51);
            this.LbHeading.TabIndex = 15;
            this.LbHeading.Text = "FALCON COMPUTERS";
            this.LbHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Gn2Ellipse1
            // 
            this.Gn2Ellipse1.BorderRadius = 10;
            // 
            // Gn2Ellipse2
            // 
            this.Gn2Ellipse2.BorderRadius = 10;
            // 
            // ChkBxPswrd
            // 
            this.ChkBxPswrd.AutoSize = true;
            this.ChkBxPswrd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ChkBxPswrd.Font = new System.Drawing.Font("Gill Sans MT", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkBxPswrd.Location = new System.Drawing.Point(470, 405);
            this.ChkBxPswrd.Name = "ChkBxPswrd";
            this.ChkBxPswrd.Size = new System.Drawing.Size(155, 27);
            this.ChkBxPswrd.TabIndex = 8;
            this.ChkBxPswrd.Text = "Show Password";
            this.ChkBxPswrd.UseVisualStyleBackColor = true;
            this.ChkBxPswrd.CheckedChanged += new System.EventHandler(this.ChkBxPswrd_CheckedChanged);
            // 
            // TxtBxCnfrmPswrd
            // 
            this.TxtBxCnfrmPswrd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBxCnfrmPswrd.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxCnfrmPswrd.Location = new System.Drawing.Point(275, 299);
            this.TxtBxCnfrmPswrd.Name = "TxtBxCnfrmPswrd";
            this.TxtBxCnfrmPswrd.Size = new System.Drawing.Size(350, 34);
            this.TxtBxCnfrmPswrd.TabIndex = 6;
            this.TxtBxCnfrmPswrd.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(63, 301);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 29);
            this.label1.TabIndex = 26;
            this.label1.Text = "Confirm Password";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnSignIn
            // 
            this.BtnSignIn.AutoSize = true;
            this.BtnSignIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSignIn.Font = new System.Drawing.Font("Gill Sans MT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSignIn.ForeColor = System.Drawing.Color.Snow;
            this.BtnSignIn.Location = new System.Drawing.Point(221, 585);
            this.BtnSignIn.Name = "BtnSignIn";
            this.BtnSignIn.Size = new System.Drawing.Size(300, 45);
            this.BtnSignIn.TabIndex = 3;
            this.BtnSignIn.Text = "SignIn";
            this.BtnSignIn.UseVisualStyleBackColor = false;
            this.BtnSignIn.Click += new System.EventHandler(this.BtnSignIn_Click);
            // 
            // LbAlreadyAcc
            // 
            this.LbAlreadyAcc.AutoSize = true;
            this.LbAlreadyAcc.Font = new System.Drawing.Font("Gill Sans MT", 9F, System.Drawing.FontStyle.Bold);
            this.LbAlreadyAcc.Location = new System.Drawing.Point(267, 545);
            this.LbAlreadyAcc.Name = "LbAlreadyAcc";
            this.LbAlreadyAcc.Size = new System.Drawing.Size(213, 27);
            this.LbAlreadyAcc.TabIndex = 29;
            this.LbAlreadyAcc.Text = "Already have Account ?";
            this.LbAlreadyAcc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtBxEmail
            // 
            this.TxtBxEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBxEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxEmail.Location = new System.Drawing.Point(275, 354);
            this.TxtBxEmail.Name = "TxtBxEmail";
            this.TxtBxEmail.Size = new System.Drawing.Size(350, 34);
            this.TxtBxEmail.TabIndex = 7;
            // 
            // LbEmail
            // 
            this.LbEmail.AutoSize = true;
            this.LbEmail.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbEmail.Location = new System.Drawing.Point(185, 357);
            this.LbEmail.Name = "LbEmail";
            this.LbEmail.Size = new System.Drawing.Size(66, 29);
            this.LbEmail.TabIndex = 30;
            this.LbEmail.Text = "Email";
            this.LbEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PicBxComputer
            // 
            this.PicBxComputer.Image = global::ComputerShopMS.Properties.Resources.Desktop256;
            this.PicBxComputer.Location = new System.Drawing.Point(626, 42);
            this.PicBxComputer.Name = "PicBxComputer";
            this.PicBxComputer.Size = new System.Drawing.Size(80, 80);
            this.PicBxComputer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicBxComputer.TabIndex = 14;
            this.PicBxComputer.TabStop = false;
            // 
            // FormRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(778, 644);
            this.Controls.Add(this.TxtBxEmail);
            this.Controls.Add(this.LbEmail);
            this.Controls.Add(this.LbAlreadyAcc);
            this.Controls.Add(this.BtnSignIn);
            this.Controls.Add(this.TxtBxCnfrmPswrd);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnClear);
            this.Controls.Add(this.LbLine);
            this.Controls.Add(this.LbLoginPage);
            this.Controls.Add(this.BtnSignUp);
            this.Controls.Add(this.TxtBxPassword);
            this.Controls.Add(this.TxtBxUsername);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LbUsername);
            this.Controls.Add(this.LbHeading);
            this.Controls.Add(this.ChkBxPswrd);
            this.Controls.Add(this.PicBxComputer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormRegister";
            this.Text = "Register";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormRegister_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.PicBxComputer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnClear;
        private System.Windows.Forms.Label LbLine;
        private System.Windows.Forms.Label LbLoginPage;
        private System.Windows.Forms.Button BtnSignUp;
        private System.Windows.Forms.TextBox TxtBxPassword;
        private System.Windows.Forms.TextBox TxtBxUsername;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LbUsername;
        private System.Windows.Forms.Label LbHeading;
        private Guna.UI2.WinForms.Guna2Elipse Gn2Ellipse1;
        private Guna.UI2.WinForms.Guna2Elipse Gn2Ellipse2;
        private System.Windows.Forms.CheckBox ChkBxPswrd;
        private System.Windows.Forms.PictureBox PicBxComputer;
        private System.Windows.Forms.TextBox TxtBxCnfrmPswrd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnSignIn;
        private System.Windows.Forms.Label LbAlreadyAcc;
        private System.Windows.Forms.TextBox TxtBxEmail;
        private System.Windows.Forms.Label LbEmail;
    }
}