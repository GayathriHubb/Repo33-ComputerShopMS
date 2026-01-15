using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Computer;
using MethodsFW;

namespace ComputerShopMS
{
    public partial class FormForgotPassword : Form
    {
        public FormForgotPassword()
        {
            InitializeComponent();
        }

        readonly string constring = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CSharp\WinFormsNetFmwk1\ComputerShopMS\ComputerShop.mdf;Integrated Security = True";

        
        private void BtnResetPswrd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxUsername.Text) || string.IsNullOrEmpty(TxtBxEmail.Text))
            {
                MessageBox.Show("Empty Fields..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            else 
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                try
                {
                    sqlcon.Open();

                    string seldata = "Select Count(Id) From Users Where Username = @un AND Email = @email";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        selcmd.Parameters.AddWithValue("@un", TxtBxUsername.Text);
                        selcmd.Parameters.AddWithValue("@email", TxtBxEmail.Text);

                        int rc = 0;
                        object res = selcmd.ExecuteScalar();
                        if (res != DBNull.Value)
                        {
                            rc = (int)res;
                        }

                        if (rc > 0)
                        {
                            TxtBxPassword.Text = Solutions.SetPassword();

                            string upddata = "Update Users Set Password = @pswrd Where Username = @un";
                            using (SqlCommand updcmd = new SqlCommand(upddata, sqlcon))
                            {
                                updcmd.Parameters.AddWithValue("@un", TxtBxUsername.Text.Trim());
                                updcmd.Parameters.AddWithValue("@pswrd", TxtBxPassword.Text);

                                updcmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Incorrect Username/Email", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                        }

                    }

                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "ForgotPassword");    
                }
            }
        }

        private void ChkBxPswrd_CheckedChanged(object sender, EventArgs e)
        {
            TxtBxPassword.UseSystemPasswordChar = !ChkBxPswrd.Checked;
        }
    }
}
