namespace ComputerShopMS
{
    partial class FormLoad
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
            this.Gn2CPB1 = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            this.TimerProgress = new System.Windows.Forms.Timer(this.components);
            this.LbHeading = new System.Windows.Forms.Label();
            this.LbPercent = new System.Windows.Forms.Label();
            this.PicBxComputer = new System.Windows.Forms.PictureBox();
            this.Gn2CPB1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicBxComputer)).BeginInit();
            this.SuspendLayout();
            // 
            // Gn2CPB1
            // 
            this.Gn2CPB1.Controls.Add(this.LbPercent);
            this.Gn2CPB1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.Gn2CPB1.FillThickness = 20;
            this.Gn2CPB1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.Gn2CPB1.ForeColor = System.Drawing.Color.White;
            this.Gn2CPB1.Location = new System.Drawing.Point(264, 360);
            this.Gn2CPB1.Minimum = 0;
            this.Gn2CPB1.Name = "Gn2CPB1";
            this.Gn2CPB1.ProgressBrushMode = Guna.UI2.WinForms.Enums.BrushMode.SolidTransition;
            this.Gn2CPB1.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Gn2CPB1.ProgressColor2 = System.Drawing.Color.Teal;
            this.Gn2CPB1.ProgressThickness = 20;
            this.Gn2CPB1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.Gn2CPB1.Size = new System.Drawing.Size(150, 150);
            this.Gn2CPB1.TabIndex = 1;
            // 
            // TimerProgress
            // 
            this.TimerProgress.Enabled = true;
            this.TimerProgress.Interval = 40;
            this.TimerProgress.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // LbHeading
            // 
            this.LbHeading.AutoSize = true;
            this.LbHeading.Font = new System.Drawing.Font("Gill Sans MT", 18F, System.Drawing.FontStyle.Bold);
            this.LbHeading.ForeColor = System.Drawing.Color.Firebrick;
            this.LbHeading.Location = new System.Drawing.Point(122, 20);
            this.LbHeading.Name = "LbHeading";
            this.LbHeading.Size = new System.Drawing.Size(435, 51);
            this.LbHeading.TabIndex = 0;
            this.LbHeading.Text = "FALCON COMPUTERS";
            this.LbHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbPercent
            // 
            this.LbPercent.AutoSize = true;
            this.LbPercent.Font = new System.Drawing.Font("Gill Sans MT", 10F, System.Drawing.FontStyle.Bold);
            this.LbPercent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.LbPercent.Location = new System.Drawing.Point(54, 58);
            this.LbPercent.Name = "LbPercent";
            this.LbPercent.Size = new System.Drawing.Size(37, 29);
            this.LbPercent.TabIndex = 2;
            this.LbPercent.Text = "{?}";
            this.LbPercent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PicBxComputer
            // 
            this.PicBxComputer.Image = global::ComputerShopMS.Properties.Resources.Desktop256;
            this.PicBxComputer.Location = new System.Drawing.Point(239, 110);
            this.PicBxComputer.Name = "PicBxComputer";
            this.PicBxComputer.Size = new System.Drawing.Size(200, 200);
            this.PicBxComputer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicBxComputer.TabIndex = 0;
            this.PicBxComputer.TabStop = false;
            // 
            // FormLoad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(678, 544);
            this.Controls.Add(this.LbHeading);
            this.Controls.Add(this.Gn2CPB1);
            this.Controls.Add(this.PicBxComputer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormLoad";
            this.Text = "Computer Shop Management";
            this.Gn2CPB1.ResumeLayout(false);
            this.Gn2CPB1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicBxComputer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PicBxComputer;
        private Guna.UI2.WinForms.Guna2CircleProgressBar Gn2CPB1;
        private System.Windows.Forms.Timer TimerProgress;
        private System.Windows.Forms.Label LbHeading;
        private System.Windows.Forms.Label LbPercent;
    }
}

