using MethodsFW;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ComputerShopMS
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        public static string un;

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you Sure to Quit ?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                Application.ExitThread();
            }
            e.Cancel = true;
        }

        private void Gn2BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you Sure to Logout ?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                FormLogin frmlgn = new FormLogin();
                frmlgn.Show();
                Hide();
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            LbDateTime.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LbUser.Text = $"{Solutions.CapitalizeFirstLetter1(un)} !";

            Gn2BtnDashboard.FillColor = Color.FromArgb(192, 64, 0);

            UCDashboard1.Show();
            UCCategories1.Hide();
            UCBrands1.Hide();
            UCProducts1.Hide();
            UCOrders1.Hide();
            UCUsers1.Hide();
        }

        private void MainBtns_Click(object sender, EventArgs e)
        {
            Guna2Button btn = (Guna2Button)sender;

            foreach (Guna2Button b in Pnl1.Controls.OfType<Guna2Button>())
            {
                if ((string)b.Tag == "MainBtns")
                {
                    b.FillColor = Color.Firebrick;
                }
                btn.FillColor = Color.FromArgb(192, 64, 0);
            }

            switch(btn.Name)
            {
                case "Gn2BtnDashboard":
                    SetLbIndc(Gn2BtnDashboard);

                    UCDashboard1.Show();
                    UCCategories1.Hide();
                    UCBrands1.Hide();
                    UCProducts1.Hide();
                    UCOrders1.Hide();
                    UCUsers1.Hide();
                    break;
                case "Gn2BtnCats":
                    SetLbIndc(Gn2BtnCats);

                    UCDashboard1.Hide();
                    UCCategories1.ClearFields();
                    UCCategories1.Show();
                    UCBrands1.Hide();
                    UCProducts1.Hide();
                    UCOrders1.Hide();
                    UCUsers1.Hide();
                    break;
                case "Gn2BtnBrands":
                    SetLbIndc(Gn2BtnBrands);

                    UCDashboard1.Hide();
                    UCCategories1.Hide();
                    UCBrands1.ClearFields();
                    UCBrands1.Show();
                    UCProducts1.Hide();
                    UCOrders1.Hide();
                    UCUsers1.Hide();
                    break;
                case "Gn2BtnProds":
                    SetLbIndc(Gn2BtnProds);

                    UCDashboard1.Hide();
                    UCCategories1.Hide();
                    UCBrands1.Hide();
                    UCProducts1.Show();
                    UCOrders1.Hide();
                    UCUsers1.Hide();
                    break;
                case "Gn2BtnOrders":
                    SetLbIndc(Gn2BtnOrders);

                    UCDashboard1.Hide();
                    UCCategories1.Hide();
                    UCBrands1.Hide();
                    UCProducts1.Hide();
                    UCOrders1.Show();
                    UCUsers1.Hide();
                    break;
                case "Gn2BtnUsers":
                    SetLbIndc(Gn2BtnUsers);

                    UCDashboard1.Hide();
                    UCCategories1.Hide();
                    UCBrands1.Hide();
                    UCProducts1.Hide();
                    UCOrders1.Hide();
                    UCUsers1.ClearFields();
                    UCUsers1.Show();
                    break;
                default: break;
            }
        }

        private void SetLbIndc(Control Btn)
        {
            LbIndc.Top = Btn.Top;
            LbIndc.Height = Btn.Height;
        }

        
    }
}
