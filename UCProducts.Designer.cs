namespace ComputerShopMS
{
    partial class UCProducts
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.Pnl2 = new System.Windows.Forms.Panel();
            this.LbTRC = new System.Windows.Forms.Label();
            this.LbTotRows = new System.Windows.Forms.Label();
            this.BtnRefresh = new System.Windows.Forms.Button();
            this.CmbBxProd = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.LbIndc = new System.Windows.Forms.Label();
            this.DGVProds = new System.Windows.Forms.DataGridView();
            this.Pnl1 = new System.Windows.Forms.Panel();
            this.CmbBxBrand = new System.Windows.Forms.ComboBox();
            this.BtnPhoto = new System.Windows.Forms.Button();
            this.PicBxProd = new System.Windows.Forms.PictureBox();
            this.NUDPrice = new System.Windows.Forms.NumericUpDown();
            this.NUDStock = new System.Windows.Forms.NumericUpDown();
            this.CmbBxStatus = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.CmbBxCategory = new System.Windows.Forms.ComboBox();
            this.BtnClear = new System.Windows.Forms.Button();
            this.BtnRemove = new System.Windows.Forms.Button();
            this.BtnEdit = new System.Windows.Forms.Button();
            this.BtnAdd = new System.Windows.Forms.Button();
            this.TxtBxProd = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Ofd1 = new System.Windows.Forms.OpenFileDialog();
            this.Pnl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVProds)).BeginInit();
            this.Pnl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicBxProd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDStock)).BeginInit();
            this.SuspendLayout();
            // 
            // Pnl2
            // 
            this.Pnl2.BackColor = System.Drawing.Color.Firebrick;
            this.Pnl2.Controls.Add(this.LbTRC);
            this.Pnl2.Controls.Add(this.LbTotRows);
            this.Pnl2.Controls.Add(this.BtnRefresh);
            this.Pnl2.Controls.Add(this.CmbBxProd);
            this.Pnl2.Controls.Add(this.label4);
            this.Pnl2.Controls.Add(this.LbIndc);
            this.Pnl2.Controls.Add(this.DGVProds);
            this.Pnl2.Location = new System.Drawing.Point(4, 212);
            this.Pnl2.Name = "Pnl2";
            this.Pnl2.Size = new System.Drawing.Size(890, 425);
            this.Pnl2.TabIndex = 8;
            // 
            // LbTRC
            // 
            this.LbTRC.AutoSize = true;
            this.LbTRC.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbTRC.ForeColor = System.Drawing.Color.Snow;
            this.LbTRC.Location = new System.Drawing.Point(137, 382);
            this.LbTRC.Name = "LbTRC";
            this.LbTRC.Size = new System.Drawing.Size(35, 28);
            this.LbTRC.TabIndex = 16;
            this.LbTRC.Text = "{?}";
            this.LbTRC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LbTotRows
            // 
            this.LbTotRows.AutoSize = true;
            this.LbTotRows.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbTotRows.ForeColor = System.Drawing.Color.Snow;
            this.LbTotRows.Location = new System.Drawing.Point(6, 382);
            this.LbTotRows.Name = "LbTotRows";
            this.LbTotRows.Size = new System.Drawing.Size(120, 28);
            this.LbTotRows.TabIndex = 15;
            this.LbTotRows.Text = "Total Rows:";
            this.LbTotRows.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.AutoSize = true;
            this.BtnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRefresh.Font = new System.Drawing.Font("Gill Sans MT", 8F, System.Drawing.FontStyle.Bold);
            this.BtnRefresh.ForeColor = System.Drawing.Color.Snow;
            this.BtnRefresh.Location = new System.Drawing.Point(735, 6);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(120, 35);
            this.BtnRefresh.TabIndex = 13;
            this.BtnRefresh.Text = "Refresh";
            this.BtnRefresh.UseVisualStyleBackColor = false;
            this.BtnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // CmbBxProd
            // 
            this.CmbBxProd.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbBxProd.FormattingEnabled = true;
            this.CmbBxProd.Location = new System.Drawing.Point(391, 8);
            this.CmbBxProd.Name = "CmbBxProd";
            this.CmbBxProd.Size = new System.Drawing.Size(295, 33);
            this.CmbBxProd.TabIndex = 12;
            this.CmbBxProd.Text = "Select Product";
            this.CmbBxProd.SelectedIndexChanged += new System.EventHandler(this.CmbBxProd_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Snow;
            this.label4.Location = new System.Drawing.Point(18, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(146, 28);
            this.label4.TabIndex = 13;
            this.label4.Text = "Products Data";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LbIndc
            // 
            this.LbIndc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.LbIndc.Location = new System.Drawing.Point(5, 5);
            this.LbIndc.Name = "LbIndc";
            this.LbIndc.Size = new System.Drawing.Size(8, 40);
            this.LbIndc.TabIndex = 12;
            this.LbIndc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DGVProds
            // 
            this.DGVProds.AllowUserToAddRows = false;
            this.DGVProds.AllowUserToDeleteRows = false;
            this.DGVProds.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.DGVProds.BackgroundColor = System.Drawing.Color.Gray;
            this.DGVProds.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Snow;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVProds.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.DGVProds.ColumnHeadersHeight = 34;
            this.DGVProds.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DGVProds.EnableHeadersVisualStyles = false;
            this.DGVProds.Location = new System.Drawing.Point(5, 50);
            this.DGVProds.Name = "DGVProds";
            this.DGVProds.ReadOnly = true;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.Snow;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVProds.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.DGVProds.RowHeadersWidth = 40;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.Snow;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            this.DGVProds.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.DGVProds.RowTemplate.Height = 28;
            this.DGVProds.Size = new System.Drawing.Size(880, 325);
            this.DGVProds.TabIndex = 0;
            this.DGVProds.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVProds_CellClick);
            // 
            // Pnl1
            // 
            this.Pnl1.BackColor = System.Drawing.Color.Firebrick;
            this.Pnl1.Controls.Add(this.CmbBxBrand);
            this.Pnl1.Controls.Add(this.BtnPhoto);
            this.Pnl1.Controls.Add(this.PicBxProd);
            this.Pnl1.Controls.Add(this.NUDPrice);
            this.Pnl1.Controls.Add(this.NUDStock);
            this.Pnl1.Controls.Add(this.CmbBxStatus);
            this.Pnl1.Controls.Add(this.label6);
            this.Pnl1.Controls.Add(this.label7);
            this.Pnl1.Controls.Add(this.label8);
            this.Pnl1.Controls.Add(this.label5);
            this.Pnl1.Controls.Add(this.CmbBxCategory);
            this.Pnl1.Controls.Add(this.BtnClear);
            this.Pnl1.Controls.Add(this.BtnRemove);
            this.Pnl1.Controls.Add(this.BtnEdit);
            this.Pnl1.Controls.Add(this.BtnAdd);
            this.Pnl1.Controls.Add(this.TxtBxProd);
            this.Pnl1.Controls.Add(this.label3);
            this.Pnl1.Controls.Add(this.label2);
            this.Pnl1.Controls.Add(this.label1);
            this.Pnl1.Location = new System.Drawing.Point(5, 5);
            this.Pnl1.Name = "Pnl1";
            this.Pnl1.Size = new System.Drawing.Size(890, 200);
            this.Pnl1.TabIndex = 7;
            // 
            // CmbBxBrand
            // 
            this.CmbBxBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbBxBrand.FormattingEnabled = true;
            this.CmbBxBrand.Location = new System.Drawing.Point(104, 110);
            this.CmbBxBrand.Name = "CmbBxBrand";
            this.CmbBxBrand.Size = new System.Drawing.Size(250, 33);
            this.CmbBxBrand.TabIndex = 8;
            // 
            // BtnPhoto
            // 
            this.BtnPhoto.AutoSize = true;
            this.BtnPhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnPhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPhoto.Font = new System.Drawing.Font("Gill Sans MT", 9F, System.Drawing.FontStyle.Bold);
            this.BtnPhoto.ForeColor = System.Drawing.Color.Snow;
            this.BtnPhoto.Location = new System.Drawing.Point(700, 140);
            this.BtnPhoto.Name = "BtnPhoto";
            this.BtnPhoto.Size = new System.Drawing.Size(160, 39);
            this.BtnPhoto.TabIndex = 5;
            this.BtnPhoto.Text = "Browse Image";
            this.BtnPhoto.UseVisualStyleBackColor = false;
            this.BtnPhoto.Click += new System.EventHandler(this.BtnPhoto_Click);
            // 
            // PicBxProd
            // 
            this.PicBxProd.BackColor = System.Drawing.Color.Gray;
            this.PicBxProd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PicBxProd.Location = new System.Drawing.Point(720, 10);
            this.PicBxProd.Name = "PicBxProd";
            this.PicBxProd.Size = new System.Drawing.Size(120, 120);
            this.PicBxProd.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicBxProd.TabIndex = 23;
            this.PicBxProd.TabStop = false;
            // 
            // NUDPrice
            // 
            this.NUDPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NUDPrice.DecimalPlaces = 2;
            this.NUDPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDPrice.Location = new System.Drawing.Point(439, 63);
            this.NUDPrice.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.NUDPrice.Name = "NUDPrice";
            this.NUDPrice.Size = new System.Drawing.Size(210, 31);
            this.NUDPrice.TabIndex = 10;
            // 
            // NUDStock
            // 
            this.NUDStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NUDStock.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDStock.Location = new System.Drawing.Point(439, 12);
            this.NUDStock.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.NUDStock.Name = "NUDStock";
            this.NUDStock.Size = new System.Drawing.Size(210, 31);
            this.NUDStock.TabIndex = 9;
            // 
            // CmbBxStatus
            // 
            this.CmbBxStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbBxStatus.FormattingEnabled = true;
            this.CmbBxStatus.Items.AddRange(new object[] {
            "Available",
            "Unavailable"});
            this.CmbBxStatus.Location = new System.Drawing.Point(439, 110);
            this.CmbBxStatus.Name = "CmbBxStatus";
            this.CmbBxStatus.Size = new System.Drawing.Size(210, 33);
            this.CmbBxStatus.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Snow;
            this.label6.Location = new System.Drawing.Point(370, 114);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 25);
            this.label6.TabIndex = 19;
            this.label6.Text = "Status";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Snow;
            this.label7.Location = new System.Drawing.Point(370, 66);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 25);
            this.label7.TabIndex = 18;
            this.label7.Text = "Price";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Snow;
            this.label8.Location = new System.Drawing.Point(370, 13);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 25);
            this.label8.TabIndex = 17;
            this.label8.Text = "Stock";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Snow;
            this.label5.Location = new System.Drawing.Point(8, 114);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 25);
            this.label5.TabIndex = 16;
            this.label5.Text = "Brand";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CmbBxCategory
            // 
            this.CmbBxCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbBxCategory.FormattingEnabled = true;
            this.CmbBxCategory.Location = new System.Drawing.Point(104, 62);
            this.CmbBxCategory.Name = "CmbBxCategory";
            this.CmbBxCategory.Size = new System.Drawing.Size(250, 33);
            this.CmbBxCategory.TabIndex = 7;
            // 
            // BtnClear
            // 
            this.BtnClear.AutoSize = true;
            this.BtnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClear.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold);
            this.BtnClear.ForeColor = System.Drawing.Color.Snow;
            this.BtnClear.Location = new System.Drawing.Point(448, 155);
            this.BtnClear.Name = "BtnClear";
            this.BtnClear.Size = new System.Drawing.Size(120, 41);
            this.BtnClear.TabIndex = 4;
            this.BtnClear.Text = "Clear";
            this.BtnClear.UseVisualStyleBackColor = false;
            this.BtnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // BtnRemove
            // 
            this.BtnRemove.AutoSize = true;
            this.BtnRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRemove.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold);
            this.BtnRemove.ForeColor = System.Drawing.Color.Snow;
            this.BtnRemove.Location = new System.Drawing.Point(300, 155);
            this.BtnRemove.Name = "BtnRemove";
            this.BtnRemove.Size = new System.Drawing.Size(120, 41);
            this.BtnRemove.TabIndex = 3;
            this.BtnRemove.Text = "Remove";
            this.BtnRemove.UseVisualStyleBackColor = false;
            this.BtnRemove.Click += new System.EventHandler(this.BtnRemove_Click);
            // 
            // BtnEdit
            // 
            this.BtnEdit.AutoSize = true;
            this.BtnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEdit.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold);
            this.BtnEdit.ForeColor = System.Drawing.Color.Snow;
            this.BtnEdit.Location = new System.Drawing.Point(153, 155);
            this.BtnEdit.Name = "BtnEdit";
            this.BtnEdit.Size = new System.Drawing.Size(120, 41);
            this.BtnEdit.TabIndex = 2;
            this.BtnEdit.Text = "Edit";
            this.BtnEdit.UseVisualStyleBackColor = false;
            this.BtnEdit.Click += new System.EventHandler(this.BtnEdit_Click);
            // 
            // BtnAdd
            // 
            this.BtnAdd.AutoSize = true;
            this.BtnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.BtnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAdd.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold);
            this.BtnAdd.ForeColor = System.Drawing.Color.Snow;
            this.BtnAdd.Location = new System.Drawing.Point(9, 155);
            this.BtnAdd.Name = "BtnAdd";
            this.BtnAdd.Size = new System.Drawing.Size(120, 41);
            this.BtnAdd.TabIndex = 1;
            this.BtnAdd.Text = "Add";
            this.BtnAdd.UseVisualStyleBackColor = false;
            this.BtnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // TxtBxProd
            // 
            this.TxtBxProd.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBxProd.Location = new System.Drawing.Point(104, 16);
            this.TxtBxProd.Name = "TxtBxProd";
            this.TxtBxProd.Size = new System.Drawing.Size(250, 31);
            this.TxtBxProd.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Snow;
            this.label3.Location = new System.Drawing.Point(8, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Category";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Snow;
            this.label2.Location = new System.Drawing.Point(15, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 25);
            this.label2.TabIndex = 1;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Snow;
            this.label1.Location = new System.Drawing.Point(8, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Product";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Ofd1
            // 
            this.Ofd1.FileName = "Image File";
            this.Ofd1.Filter = "JPG | *.jpg |JPEG | *.jpeg |PNG | *.png";
            this.Ofd1.Title = "Select Image";
            // 
            // UCProducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.Controls.Add(this.Pnl2);
            this.Controls.Add(this.Pnl1);
            this.Name = "UCProducts";
            this.Size = new System.Drawing.Size(900, 644);
            this.Load += new System.EventHandler(this.UCProducts_Load);
            this.Pnl2.ResumeLayout(false);
            this.Pnl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVProds)).EndInit();
            this.Pnl1.ResumeLayout(false);
            this.Pnl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicBxProd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDStock)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Pnl2;
        private System.Windows.Forms.Label LbTRC;
        private System.Windows.Forms.Label LbTotRows;
        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.ComboBox CmbBxProd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label LbIndc;
        private System.Windows.Forms.DataGridView DGVProds;
        private System.Windows.Forms.Panel Pnl1;
        private System.Windows.Forms.ComboBox CmbBxCategory;
        private System.Windows.Forms.Button BtnClear;
        private System.Windows.Forms.Button BtnRemove;
        private System.Windows.Forms.Button BtnEdit;
        private System.Windows.Forms.Button BtnAdd;
        private System.Windows.Forms.TextBox TxtBxProd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox CmbBxStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown NUDPrice;
        private System.Windows.Forms.NumericUpDown NUDStock;
        private System.Windows.Forms.Button BtnPhoto;
        private System.Windows.Forms.PictureBox PicBxProd;
        private System.Windows.Forms.ComboBox CmbBxBrand;
        private System.Windows.Forms.OpenFileDialog Ofd1;
    }
}
