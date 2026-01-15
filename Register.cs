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
using System.Diagnostics;
using MethodsFW;
using System.Runtime.InteropServices;

namespace ComputerShopMS
{
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
        }

        readonly string constring = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CSharp\WinFormsNetFmwk1\ComputerShopMS\ComputerShop.mdf;Integrated Security = True";

        private void FormRegister_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void BtnSignUp_Click(object sender, EventArgs e)
        {
            bool fieldsvlad = Solutions.SignUpProcess(TxtBxUsername.Text.Trim(), TxtBxPassword.Text.Trim(), TxtBxCnfrmPswrd.Text.Trim());
            bool email = true;
            if (string.IsNullOrEmpty(TxtBxEmail.Text))
            {
                MessageBox.Show("Email is Empty..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                email = false; return; 
            }
            if (!Solutions.ValdEmail(TxtBxEmail.Text.Trim()))
            {
                MessageBox.Show("Invalid Email..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                email = false; return; 
            }
            if (fieldsvlad && email)
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                {
                    try
                    {
                        sqlcon.Open();

                        string chkun = "Select Count(Id) From Users Where Username = @un";
                        using (SqlCommand chkcmd = new SqlCommand(chkun, sqlcon))
                        {
                            chkcmd.Parameters.AddWithValue("@un", TxtBxUsername.Text.Trim());

                            int rc = 0;
                            object res = chkcmd.ExecuteScalar();
                            if (res != DBNull.Value)
                            {
                                rc = Convert.ToInt32(res);
                            }

                            if (rc != 0)
                            {
                                string tempun = Solutions.CapitalizeFirstLetter1(TxtBxUsername.Text.Trim());
                                MessageBox.Show($"Username: {tempun} is Existing Already", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                return;
                            }

                            string insdata = "Insert Into Users (Username, Password, Email, DateCreate) Values (@un, @pswrd, @email, @dtcrt)";

                            using (SqlCommand inscmd = new SqlCommand(insdata, sqlcon))
                            {
                                inscmd.Parameters.AddWithValue("@un", TxtBxUsername.Text.Trim());
                                inscmd.Parameters.AddWithValue("@pswrd", TxtBxPassword.Text.Trim());
                                inscmd.Parameters.AddWithValue("@email", TxtBxEmail.Text.Trim());
                                inscmd.Parameters.AddWithValue("@dtcrt", DateTime.Today);

                                inscmd.ExecuteNonQuery();

                                MessageBox.Show("Registration Successfull", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                                FormLogin frmlgn = new FormLogin();
                                frmlgn.Show();
                                Hide();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "SignUp");
                    }

                }

            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            TxtBxUsername.Clear();
            TxtBxPassword.Clear();
            TxtBxCnfrmPswrd.Clear();
        }

        private void BtnSignIn_Click(object sender, EventArgs e)
        {
            FormLogin frmlgn = new FormLogin();
            frmlgn.ShowDialog();
            Hide();
        }

        private void ChkBxPswrd_CheckedChanged(object sender, EventArgs e)
        {
            TxtBxPassword.UseSystemPasswordChar = !ChkBxPswrd.Checked;
            TxtBxCnfrmPswrd.UseSystemPasswordChar = !ChkBxPswrd.Checked;
        }

        
    }
    
}
