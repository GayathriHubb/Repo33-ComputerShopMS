namespace ComputerShopMS
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.Pnl1 = new System.Windows.Forms.Panel();
            this.LbIndc = new System.Windows.Forms.Label();
            this.Gn2BtnLogout = new Guna.UI2.WinForms.Guna2Button();
            this.Gn2BtnUsers = new Guna.UI2.WinForms.Guna2Button();
            this.Gn2BtnOrders = new Guna.UI2.WinForms.Guna2Button();
            this.Gn2BtnBrands = new Guna.UI2.WinForms.Guna2Button();
            this.Gn2BtnProds = new Guna.UI2.WinForms.Guna2Button();
            this.Gn2BtnCats = new Guna.UI2.WinForms.Guna2Button();
            this.Gn2BtnDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.LbDateTime = new System.Windows.Forms.Label();
            this.LbUser = new System.Windows.Forms.Label();
            this.LbWelcome = new System.Windows.Forms.Label();
            this.LbFC = new System.Windows.Forms.Label();
            this.Pnl2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.label3 = new System.Windows.Forms.Label();
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.UCDashboard1 = new ComputerShopMS.UCDashboard();
            this.UCBrands1 = new ComputerShopMS.UCBrands();
            this.UCCategories1 = new ComputerShopMS.UCCategories();
            this.UCOrders1 = new ComputerShopMS.UCOrders();
            this.UCUsers1 = new ComputerShopMS.UCUsers();
            this.UCProducts1 = new ComputerShopMS.UCProducts();
            this.Pnl1.SuspendLayout();
            this.Pnl2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Pnl1
            // 
            this.Pnl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.Pnl1.Controls.Add(this.LbIndc);
            this.Pnl1.Controls.Add(this.Gn2BtnLogout);
            this.Pnl1.Controls.Add(this.Gn2BtnUsers);
            this.Pnl1.Controls.Add(this.Gn2BtnOrders);
            this.Pnl1.Controls.Add(this.Gn2BtnBrands);
            this.Pnl1.Controls.Add(this.Gn2BtnProds);
            this.Pnl1.Controls.Add(this.Gn2BtnCats);
            this.Pnl1.Controls.Add(this.Gn2BtnDashboard);
            this.Pnl1.Controls.Add(this.LbDateTime);
            this.Pnl1.Controls.Add(this.LbUser);
            this.Pnl1.Controls.Add(this.LbWelcome);
            this.Pnl1.Controls.Add(this.LbFC);
            this.Pnl1.Dock = System.Windows.Forms.DockStyle.Left;
            this.Pnl1.Location = new System.Drawing.Point(0, 0);
            this.Pnl1.Name = "Pnl1";
            this.Pnl1.Size = new System.Drawing.Size(278, 644);
            this.Pnl1.TabIndex = 1;
            // 
            // LbIndc
            // 
            this.LbIndc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.LbIndc.Location = new System.Drawing.Point(1, 135);
            this.LbIndc.Name = "LbIndc";
            this.LbIndc.Size = new System.Drawing.Size(8, 45);
            this.LbIndc.TabIndex = 11;
            this.LbIndc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Gn2BtnLogout
            // 
            this.Gn2BtnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Gn2BtnLogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnLogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Gn2BtnLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Gn2BtnLogout.FillColor = System.Drawing.Color.Firebrick;
            this.Gn2BtnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gn2BtnLogout.ForeColor = System.Drawing.Color.White;
            this.Gn2BtnLogout.HoverState.FillColor = System.Drawing.Color.IndianRed;
            this.Gn2BtnLogout.Location = new System.Drawing.Point(0, 535);
            this.Gn2BtnLogout.Name = "Gn2BtnLogout";
            this.Gn2BtnLogout.Size = new System.Drawing.Size(278, 45);
            this.Gn2BtnLogout.TabIndex = 7;
            this.Gn2BtnLogout.Text = "LogOut";
            this.Gn2BtnLogout.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Gn2BtnLogout.TextOffset = new System.Drawing.Point(50, 0);
            this.Gn2BtnLogout.Click += new System.EventHandler(this.Gn2BtnLogout_Click);
            // 
            // Gn2BtnUsers
            // 
            this.Gn2BtnUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Gn2BtnUsers.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnUsers.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnUsers.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Gn2BtnUsers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Gn2BtnUsers.FillColor = System.Drawing.Color.Firebrick;
            this.Gn2BtnUsers.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gn2BtnUsers.ForeColor = System.Drawing.Color.White;
            this.Gn2BtnUsers.HoverState.FillColor = System.Drawing.Color.SaddleBrown;
            this.Gn2BtnUsers.Location = new System.Drawing.Point(0, 410);
            this.Gn2BtnUsers.Name = "Gn2BtnUsers";
            this.Gn2BtnUsers.Size = new System.Drawing.Size(278, 45);
            this.Gn2BtnUsers.TabIndex = 6;
            this.Gn2BtnUsers.Tag = "MainBtns";
            this.Gn2BtnUsers.Text = "Users";
            this.Gn2BtnUsers.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Gn2BtnUsers.TextOffset = new System.Drawing.Point(50, 0);
            this.Gn2BtnUsers.Click += new System.EventHandler(this.MainBtns_Click);
            // 
            // Gn2BtnOrders
            // 
            this.Gn2BtnOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Gn2BtnOrders.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnOrders.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnOrders.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Gn2BtnOrders.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Gn2BtnOrders.FillColor = System.Drawing.Color.Firebrick;
            this.Gn2BtnOrders.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gn2BtnOrders.ForeColor = System.Drawing.Color.White;
            this.Gn2BtnOrders.HoverState.FillColor = System.Drawing.Color.SaddleBrown;
            this.Gn2BtnOrders.Location = new System.Drawing.Point(0, 355);
            this.Gn2BtnOrders.Name = "Gn2BtnOrders";
            this.Gn2BtnOrders.Size = new System.Drawing.Size(278, 45);
            this.Gn2BtnOrders.TabIndex = 5;
            this.Gn2BtnOrders.Tag = "MainBtns";
            this.Gn2BtnOrders.Text = "Orders";
            this.Gn2BtnOrders.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Gn2BtnOrders.TextOffset = new System.Drawing.Point(50, 0);
            this.Gn2BtnOrders.Click += new System.EventHandler(this.MainBtns_Click);
            // 
            // Gn2BtnBrands
            // 
            this.Gn2BtnBrands.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Gn2BtnBrands.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnBrands.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnBrands.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Gn2BtnBrands.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Gn2BtnBrands.FillColor = System.Drawing.Color.Firebrick;
            this.Gn2BtnBrands.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gn2BtnBrands.ForeColor = System.Drawing.Color.White;
            this.Gn2BtnBrands.HoverState.FillColor = System.Drawing.Color.SaddleBrown;
            this.Gn2BtnBrands.Location = new System.Drawing.Point(0, 245);
            this.Gn2BtnBrands.Name = "Gn2BtnBrands";
            this.Gn2BtnBrands.Size = new System.Drawing.Size(278, 45);
            this.Gn2BtnBrands.TabIndex = 3;
            this.Gn2BtnBrands.Tag = "MainBtns";
            this.Gn2BtnBrands.Text = "Brands";
            this.Gn2BtnBrands.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Gn2BtnBrands.TextOffset = new System.Drawing.Point(50, 0);
            this.Gn2BtnBrands.Click += new System.EventHandler(this.MainBtns_Click);
            // 
            // Gn2BtnProds
            // 
            this.Gn2BtnProds.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Gn2BtnProds.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnProds.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnProds.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Gn2BtnProds.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Gn2BtnProds.FillColor = System.Drawing.Color.Firebrick;
            this.Gn2BtnProds.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gn2BtnProds.ForeColor = System.Drawing.Color.White;
            this.Gn2BtnProds.HoverState.FillColor = System.Drawing.Color.SaddleBrown;
            this.Gn2BtnProds.Location = new System.Drawing.Point(0, 300);
            this.Gn2BtnProds.Name = "Gn2BtnProds";
            this.Gn2BtnProds.Size = new System.Drawing.Size(278, 45);
            this.Gn2BtnProds.TabIndex = 4;
            this.Gn2BtnProds.Tag = "MainBtns";
            this.Gn2BtnProds.Text = "Products";
            this.Gn2BtnProds.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Gn2BtnProds.TextOffset = new System.Drawing.Point(50, 0);
            this.Gn2BtnProds.Click += new System.EventHandler(this.MainBtns_Click);
            // 
            // Gn2BtnCats
            // 
            this.Gn2BtnCats.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Gn2BtnCats.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnCats.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnCats.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Gn2BtnCats.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Gn2BtnCats.FillColor = System.Drawing.Color.Firebrick;
            this.Gn2BtnCats.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gn2BtnCats.ForeColor = System.Drawing.Color.White;
            this.Gn2BtnCats.HoverState.FillColor = System.Drawing.Color.SaddleBrown;
            this.Gn2BtnCats.Location = new System.Drawing.Point(0, 190);
            this.Gn2BtnCats.Name = "Gn2BtnCats";
            this.Gn2BtnCats.Size = new System.Drawing.Size(278, 45);
            this.Gn2BtnCats.TabIndex = 2;
            this.Gn2BtnCats.Tag = "MainBtns";
            this.Gn2BtnCats.Text = "Categories";
            this.Gn2BtnCats.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Gn2BtnCats.TextOffset = new System.Drawing.Point(50, 0);
            this.Gn2BtnCats.Click += new System.EventHandler(this.MainBtns_Click);
            // 
            // Gn2BtnDashboard
            // 
            this.Gn2BtnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Gn2BtnDashboard.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnDashboard.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Gn2BtnDashboard.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Gn2BtnDashboard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Gn2BtnDashboard.FillColor = System.Drawing.Color.Firebrick;
            this.Gn2BtnDashboard.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gn2BtnDashboard.ForeColor = System.Drawing.Color.White;
            this.Gn2BtnDashboard.HoverState.FillColor = System.Drawing.Color.SaddleBrown;
            this.Gn2BtnDashboard.Location = new System.Drawing.Point(0, 135);
            this.Gn2BtnDashboard.Name = "Gn2BtnDashboard";
            this.Gn2BtnDashboard.Size = new System.Drawing.Size(278, 45);
            this.Gn2BtnDashboard.TabIndex = 1;
            this.Gn2BtnDashboard.Tag = "MainBtns";
            this.Gn2BtnDashboard.Text = "DashBoard";
            this.Gn2BtnDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Gn2BtnDashboard.TextOffset = new System.Drawing.Point(50, 0);
            this.Gn2BtnDashboard.Click += new System.EventHandler(this.MainBtns_Click);
            // 
            // LbDateTime
            // 
            this.LbDateTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.LbDateTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.LbDateTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.LbDateTime.Location = new System.Drawing.Point(0, 44);
            this.LbDateTime.Name = "LbDateTime";
            this.LbDateTime.Size = new System.Drawing.Size(278, 40);
            this.LbDateTime.TabIndex = 0;
            this.LbDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbUser
            // 
            this.LbUser.AutoSize = true;
            this.LbUser.Font = new System.Drawing.Font("Gill Sans MT", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbUser.Location = new System.Drawing.Point(100, 96);
            this.LbUser.Name = "LbUser";
            this.LbUser.Size = new System.Drawing.Size(33, 27);
            this.LbUser.TabIndex = 2;
            this.LbUser.Text = "{?}";
            this.LbUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LbWelcome
            // 
            this.LbWelcome.AutoSize = true;
            this.LbWelcome.Font = new System.Drawing.Font("Gill Sans MT", 8F, System.Drawing.FontStyle.Bold);
            this.LbWelcome.Location = new System.Drawing.Point(10, 98);
            this.LbWelcome.Name = "LbWelcome";
            this.LbWelcome.Size = new System.Drawing.Size(92, 23);
            this.LbWelcome.TabIndex = 10;
            this.LbWelcome.Text = "Welcome, ";
            this.LbWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LbFC
            // 
            this.LbFC.AutoSize = true;
            this.LbFC.Font = new System.Drawing.Font("Rockwell", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbFC.ForeColor = System.Drawing.Color.Firebrick;
            this.LbFC.Location = new System.Drawing.Point(32, 10);
            this.LbFC.Name = "LbFC";
            this.LbFC.Size = new System.Drawing.Size(214, 22);
            this.LbFC.TabIndex = 1;
            this.LbFC.Text = "FALCON COMPUTERS";
            this.LbFC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Pnl2
            // 
            this.Pnl2.Controls.Add(this.UCProducts1);
            this.Pnl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Pnl2.Location = new System.Drawing.Point(0, 0);
            this.Pnl2.Name = "Pnl2";
            this.Pnl2.Size = new System.Drawing.Size(1178, 644);
            this.Pnl2.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Firebrick;
            this.label2.Location = new System.Drawing.Point(29, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 42);
            this.label2.TabIndex = 0;
            this.label2.Text = "FALCON\r\nCOMPUTERS";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2Button1
            // 
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.Firebrick;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(4, 150);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(200, 45);
            this.guna2Button1.TabIndex = 2;
            this.guna2Button1.Text = "DashBoard";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(64, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "label3";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 1000;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // UCDashboard1
            // 
            this.UCDashboard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.UCDashboard1.Location = new System.Drawing.Point(278, 0);
            this.UCDashboard1.Name = "UCDashboard1";
            this.UCDashboard1.Padding = new System.Windows.Forms.Padding(5);
            this.UCDashboard1.Size = new System.Drawing.Size(900, 644);
            this.UCDashboard1.TabIndex = 6;
            // 
            // UCBrands1
            // 
            this.UCBrands1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.UCBrands1.Location = new System.Drawing.Point(278, 0);
            this.UCBrands1.Name = "UCBrands1";
            this.UCBrands1.Padding = new System.Windows.Forms.Padding(5);
            this.UCBrands1.Size = new System.Drawing.Size(900, 644);
            this.UCBrands1.TabIndex = 5;
            // 
            // UCCategories1
            // 
            this.UCCategories1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.UCCategories1.Location = new System.Drawing.Point(278, 0);
            this.UCCategories1.Name = "UCCategories1";
            this.UCCategories1.Padding = new System.Windows.Forms.Padding(5);
            this.UCCategories1.Size = new System.Drawing.Size(900, 644);
            this.UCCategories1.TabIndex = 4;
            // 
            // UCOrders1
            // 
            this.UCOrders1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.UCOrders1.Location = new System.Drawing.Point(278, 0);
            this.UCOrders1.Name = "UCOrders1";
            this.UCOrders1.Padding = new System.Windows.Forms.Padding(5);
            this.UCOrders1.Size = new System.Drawing.Size(900, 644);
            this.UCOrders1.TabIndex = 3;
            // 
            // UCUsers1
            // 
            this.UCUsers1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.UCUsers1.Location = new System.Drawing.Point(278, 0);
            this.UCUsers1.Name = "UCUsers1";
            this.UCUsers1.Padding = new System.Windows.Forms.Padding(5);
            this.UCUsers1.Size = new System.Drawing.Size(900, 644);
            this.UCUsers1.TabIndex = 2;
            // 
            // UCProducts1
            // 
            this.UCProducts1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.UCProducts1.Location = new System.Drawing.Point(278, 0);
            this.UCProducts1.Name = "UCProducts1";
            this.UCProducts1.Size = new System.Drawing.Size(900, 644);
            this.UCProducts1.TabIndex = 4;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1178, 644);
            this.Controls.Add(this.UCDashboard1);
            this.Controls.Add(this.UCBrands1);
            this.Controls.Add(this.UCCategories1);
            this.Controls.Add(this.UCOrders1);
            this.Controls.Add(this.UCUsers1);
            this.Controls.Add(this.Pnl1);
            this.Controls.Add(this.Pnl2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "ComputerShop Management";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Pnl1.ResumeLayout(false);
            this.Pnl1.PerformLayout();
            this.Pnl2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Pnl1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel Pnl2;
        private System.Windows.Forms.Label LbFC;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.Label LbWelcome;
        private System.Windows.Forms.Label LbDateTime;
        private System.Windows.Forms.Label LbUser;
        private System.Windows.Forms.Timer Timer1;
        private Guna.UI2.WinForms.Guna2Button Gn2BtnDashboard;
        private Guna.UI2.WinForms.Guna2Button Gn2BtnCats;
        private Guna.UI2.WinForms.Guna2Button Gn2BtnLogout;
        private Guna.UI2.WinForms.Guna2Button Gn2BtnUsers;
        private Guna.UI2.WinForms.Guna2Button Gn2BtnOrders;
        private Guna.UI2.WinForms.Guna2Button Gn2BtnBrands;
        private Guna.UI2.WinForms.Guna2Button Gn2BtnProds;
        private System.Windows.Forms.Label LbIndc;
        private UCProducts UCProducts1;
        private UCUsers UCUsers1;
        private UCOrders UCOrders1;
        private UCCategories UCCategories1;
        private UCBrands UCBrands1;
        private UCDashboard UCDashboard1;
    }
}