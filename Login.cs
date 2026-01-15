using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComputerShopMS.Properties;
using System.Diagnostics;
using MethodsFW;

namespace ComputerShopMS
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        readonly string constring = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CSharp\WinFormsNetFmwk1\ComputerShopMS\ComputerShop.mdf;Integrated Security = True";
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxUsername.Text) || string.IsNullOrEmpty(TxtBxPassword.Text))
            {
                MessageBox.Show("Empty Fields..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return; 
            }
            else
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                {
                    try
                    {
                        sqlcon.Open();

                        string seldata = "Select Count(Id) From Users Where Username = @un AND Password = @pswrd";

                        using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                        {
                            selcmd.Parameters.AddWithValue("@un", TxtBxUsername.Text.Trim());
                            selcmd.Parameters.AddWithValue("@pswrd", TxtBxPassword.Text.Trim());

                            int rc = 0;
                            object res = selcmd.ExecuteScalar();
                            if (res != DBNull.Value)
                            {
                                rc = Convert.ToInt32(res);
                            }

                            if (rc != 0)
                            {
                                MessageBox.Show("Login Successfull", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                MainForm.un = TxtBxUsername.Text.Trim();
                                MainForm mnfrm = new MainForm();
                                mnfrm.Show();
                                Hide();
                                
                            }
                            else
                            {
                                MessageBox.Show("Incorrect Username/Password", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "SignIn");
                    }
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            TxtBxUsername.Clear();
            TxtBxPassword.Clear();
        }

        private void ChkBxPswrd_CheckedChanged(object sender, EventArgs e)
        {
            TxtBxPassword.UseSystemPasswordChar = !ChkBxPswrd.Checked;
        }

        private void BtnSignUp_Click(object sender, EventArgs e)
        {
            FormRegister frmreg = new FormRegister();   
            frmreg.Show();
            Hide();
        }

        private void LbFrgtPswrd_Click(object sender, EventArgs e)
        {
            FormForgotPassword frgtpswrd = new FormForgotPassword();
            frgtpswrd.ShowDialog();
            
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
