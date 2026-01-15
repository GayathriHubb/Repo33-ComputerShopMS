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
using System.Web;
using System.Windows.Forms;
using MethodsFW;

namespace ComputerShopMS
{
    public partial class UCUsers : UserControl
    {
        public UCUsers()
        {
            InitializeComponent();
        }

        readonly string constring = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CSharp\WinFormsNetFmwk1\ComputerShopMS\ComputerShop.mdf;Integrated Security = True";

        private void UCUsers_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try
                {
                    DispDGVUsers();
                    FetchUsersInCB();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "UsersLoad");
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxUsername.Text) || string.IsNullOrEmpty(TxtBxPassword.Text) || string.IsNullOrEmpty(TxtBxEmail.Text))
            {
                MessageBox.Show("Empty Fields..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return; 
            }
            if (TxtBxPassword.Text.Length < 8)
            {
                MessageBox.Show("Password Must be Atleast 8 Characters or Up", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                TxtBxPassword.Focus();
                return;
            }
            if (!Solutions.ValdEmail(TxtBxEmail.Text))
            {
                MessageBox.Show("Invalid Email.. Pls Enter Valid Email Id", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                TxtBxEmail.Focus();
                return;
            }
            else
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
                                rc = (int)res;
                            }

                            if (rc > 0)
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
                                DispDGVUsers();
                                FetchUsersInCB();
                                MessageBox.Show("User Record Added Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                ClearFields();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "UsersAdd");
                    }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxUsername.Text) || string.IsNullOrEmpty(TxtBxPassword.Text) || string.IsNullOrEmpty(TxtBxEmail.Text))
            {
                MessageBox.Show("Empty Fields..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            if (TxtBxPassword.Text.Length < 8)
            {

                MessageBox.Show("Password Must be Atleast 8 Characters or Up", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                TxtBxPassword.Focus();
                return;
            }
            if (!Solutions.ValdEmail(TxtBxEmail.Text))
            {
                MessageBox.Show("Invalid Email.. Pls Enter Valid Email Id", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                TxtBxEmail.Focus();
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show($"Are you Sure to Edit Id: {getuserid} ?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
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
                                    rc = (int)res;
                                }

                                if (rc >= 2)
                                {
                                    string tempun = Solutions.CapitalizeFirstLetter1(TxtBxUsername.Text.Trim());
                                    MessageBox.Show($"Username: {tempun} is Existing Already", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                    return;
                                }

                                string upddata = "Update Users Set Username = @un, Password = @pswrd, Email = @email Where Id = @id";
                                using (SqlCommand updcmd = new SqlCommand(upddata, sqlcon))
                                {
                                    updcmd.Parameters.AddWithValue("@un", TxtBxUsername.Text.Trim());
                                    updcmd.Parameters.AddWithValue("@pswrd", TxtBxPassword.Text.Trim());
                                    updcmd.Parameters.AddWithValue("@email", TxtBxEmail.Text.Trim());
                                    updcmd.Parameters.AddWithValue("@id", getuserid);

                                    updcmd.ExecuteNonQuery();
                                    DispDGVUsers();
                                    FetchUsersInCB();
                                    MessageBox.Show("User Record Updated Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                    ClearFields();
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message, "UsersEdit");
                        }
                    }
                }
            }
                
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxUsername.Text) || getuserid == 0)
            {
                MessageBox.Show("Pls Select Record First", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show($"Are you Sure to Remove Id: {getuserid} ?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    using (SqlConnection sqlcon = new SqlConnection(constring))
                    {
                        try
                        {
                            sqlcon.Open();

                            string deldata = "Delete From Users Where Id = @id";
                            using (SqlCommand delcmd = new SqlCommand(deldata, sqlcon))
                            {
                                delcmd.Parameters.AddWithValue("@id", getuserid);

                                delcmd.ExecuteNonQuery();
                                DispDGVUsers();
                                FetchUsersInCB();
                                MessageBox.Show("User Record Deleted Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                ClearFields();
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message, "UsersRemove");
                        }
                    }
                }
                
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        int getuserid;
        private void DGVUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    DataGridViewRow row = DGVUsers.Rows[e.RowIndex];
                    getuserid = (int)row.Cells[0].Value;
                    TxtBxUsername.Text = (string)row.Cells[1].Value;
                    TxtBxPassword.Text = (string)row.Cells[2].Value;
                    TxtBxEmail.Text = (string)row.Cells[3].Value;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message, "DGVUsers");
            }
        }

        private void CmbBxUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selun= CmbBxUser.SelectedItem.ToString();

            if (selun != null)
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                {
                    try
                    {
                        sqlcon.Open();

                        string seldata = $"Select * From Users Where Username = '{selun}'";
                        using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                        {
                            SqlDataAdapter sda = new SqlDataAdapter(selcmd);
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            DGVUsers.DataSource = dt;
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "CmbBxUser");
                    }
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DispDGVUsers();
            CmbBxUser.Text = "Select Username";
        }

        private void DispDGVUsers()
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    sqlcon.Open();

                    string seldata = "Select * From Users";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        SqlDataAdapter sda = new SqlDataAdapter(selcmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        DGVUsers.DataSource = dt;
                        DGVUsers.Columns[0].FillWeight = 50; 
                        LbTRC.Text = DGVUsers.Rows.Count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "DispDGVUsers");
                }
            }
        }

        private void FetchUsersInCB()
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    CmbBxUser.Items.Clear();
                    sqlcon.Open();

                    string seldata = "Select Username From Users Order By Id";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        SqlDataReader sdr = selcmd.ExecuteReader();
                        if (sdr.HasRows)
                        {
                            while (sdr.Read())
                            {
                                string un = (string)sdr["Username"];
                                CmbBxUser.Items.Add(un);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "UsersCB");
                }
            }
        }

        public void ClearFields()
        {
            TxtBxUsername.Clear();  
            TxtBxPassword.Clear();  
            TxtBxEmail.Clear();
        }

        public void RefreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)RefreshData);
                return;
            }
            DispDGVUsers();
            FetchUsersInCB();
        }
    }
}
