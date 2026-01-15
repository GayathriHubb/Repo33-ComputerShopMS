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

namespace ComputerShopMS
{
    public partial class UCCategories : UserControl
    {
        public UCCategories()
        {
            InitializeComponent();
        }

        readonly string constring = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CSharp\WinFormsNetFmwk1\ComputerShopMS\ComputerShop.mdf;Integrated Security = True";

        private void UCCategories_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try
                {
                    DispDGVCategories();
                    FetchCategoriesInCB();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "CatsLoad");
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxCategory.Text) || CmbBxStatus.SelectedIndex == -1)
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

                        string chkcat = "Select Count(CatId) From Categories Where Category = @ct";
                        using (SqlCommand chkcmd = new SqlCommand(chkcat, sqlcon))
                        {
                            chkcmd.Parameters.AddWithValue("@ct", TxtBxCategory.Text.Trim());
                            int rc = 0;
                            object res = chkcmd.ExecuteScalar();    
                            if (res != DBNull.Value)
                            {
                                rc = Convert.ToInt32(res);
                            }

                            if (rc > 0)
                            {
                                MessageBox.Show($"Category: {TxtBxCategory.Text.Trim()} is Existing Already", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                return;
                            }

                            string insdata = "Insert Into Categories (Category, Status, DateInsert) Values (@ct, @st, @dtins)";
                            using (SqlCommand inscmd = new SqlCommand(insdata, sqlcon))
                            {
                                inscmd.Parameters.AddWithValue("@ct", TxtBxCategory.Text.Trim());
                                inscmd.Parameters.AddWithValue("@st", CmbBxStatus.Text.Trim());
                                inscmd.Parameters.AddWithValue("@dtins", DateTime.Today);

                                inscmd.ExecuteNonQuery();
                                DispDGVCategories();
                                FetchCategoriesInCB();
                                MessageBox.Show("Category Record Added Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                ClearFields();  
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "CatsAdd");
                    }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxCategory.Text) || CmbBxStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Empty Fields..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show($"Are you Sure to Edit CatId: {getcatid} ?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    using (SqlConnection sqlcon = new SqlConnection(constring))
                    {
                        try
                        {
                            sqlcon.Open();
                            string chkcat = "Select Count(CatId) From Categories Where Category = @ct";
                            using (SqlCommand chkcmd = new SqlCommand(chkcat, sqlcon))
                            {
                                chkcmd.Parameters.AddWithValue("@ct", TxtBxCategory.Text.Trim());
                                int rc = 0;
                                object res = chkcmd.ExecuteScalar();
                                if (res != DBNull.Value)
                                {
                                    rc = Convert.ToInt32(res);
                                }

                                if (rc >= 2)
                                {
                                    MessageBox.Show($"Category: {TxtBxCategory.Text.Trim()} is Existing Already", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                    return;
                                }

                                string upddata = "Update Categories Set Category = @ct, Status = @st, DateUpdate = @dtupd Where CatId = @ctid";
                                using (SqlCommand updcmd = new SqlCommand(upddata, sqlcon))
                                {
                                    updcmd.Parameters.AddWithValue("@ct", TxtBxCategory.Text.Trim());
                                    updcmd.Parameters.AddWithValue("@st", CmbBxStatus.Text.Trim());
                                    updcmd.Parameters.AddWithValue("@dtupd", DateTime.Today);
                                    updcmd.Parameters.AddWithValue("@ctid", getcatid);

                                    updcmd.ExecuteNonQuery();
                                    DispDGVCategories();
                                    FetchCategoriesInCB();
                                    MessageBox.Show("Category Record Updated Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                    ClearFields();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message, "CatsEdit");
                        }
                    }
                }
                
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxCategory.Text.Trim()) || getcatid == 0)
            {
                MessageBox.Show("Pls Select Record First", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show($"Are you Sure to Remove CatId: {getcatid} ?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    using (SqlConnection sqlcon = new SqlConnection(constring))
                    {
                        try
                        {
                            sqlcon.Open();

                            string deldata = "Delete From Categories Where CatId = @ctid";
                            using (SqlCommand delcmd = new SqlCommand(deldata, sqlcon))
                            {
                                delcmd.Parameters.AddWithValue("@ctid", getcatid);

                                delcmd.ExecuteNonQuery();
                                DispDGVCategories();
                                FetchCategoriesInCB();
                                MessageBox.Show("Category Record Deleted Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                ClearFields();
                            }
                        }
                        catch (SqlException ex)
                        {
                            Debug.WriteLine(ex.Message, "CatsRemove");
                        }
                    }
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void CmbBxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selcat = CmbBxCategory.SelectedItem.ToString();

            if (selcat != null)
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                {
                    try
                    {
                        sqlcon.Open();

                        string seldata = $"Select * From Categories Where Category = '{selcat}'";
                        using (SqlCommand selcmd =  new SqlCommand(seldata, sqlcon))
                        {
                            SqlDataAdapter sda = new SqlDataAdapter(selcmd);
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            DGVCategories.DataSource = dt;
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "CmbBxCat");
                    }
                }
            }

        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DispDGVCategories();
            CmbBxCategory.Text = "Select Category";
        }

        public void ClearFields()
        {
           TxtBxCategory.Clear();
           CmbBxStatus.SelectedIndex = -1;
        }

        int getcatid;
        private void DGVCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    DataGridViewRow row = DGVCategories.Rows[e.RowIndex];
                    getcatid = (int)row.Cells[0].Value;
                    TxtBxCategory.Text = (string)row.Cells[1].Value;
                    CmbBxStatus.Text = (string)row.Cells[2].Value;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message, "DGVCats");
            }
        }

        private void DispDGVCategories()
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    sqlcon.Open();

                    string seldata = "Select * From Categories";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        SqlDataAdapter sda = new SqlDataAdapter(selcmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        DGVCategories.DataSource = dt;
                        DGVCategories.Columns[0].FillWeight = 50;
                        LbTRC.Text = DGVCategories.Rows.Count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "DispDGVCats");
                }
            }
        }

        private void FetchCategoriesInCB()
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    CmbBxCategory.Items.Clear();
                    sqlcon.Open();

                    string seldata = "Select Category From Categories Order By CatId";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        SqlDataReader sdr = selcmd.ExecuteReader();
                        if (sdr.HasRows)
                        {
                            while (sdr.Read())
                            {
                                string category = (string)sdr["Category"];
                                CmbBxCategory.Items.Add(category);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "BrandsCB");
                }
            }
        }

       public void RefreshData()
       {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)RefreshData);
                return;
            }
            DispDGVCategories();
       }
    }
}
