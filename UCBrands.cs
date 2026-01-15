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

namespace ComputerShopMS
{
    public partial class UCBrands : UserControl
    {
        public UCBrands()
        {
            InitializeComponent();
        }

        readonly string constring = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CSharp\WinFormsNetFmwk1\ComputerShopMS\ComputerShop.mdf;Integrated Security = True";

        private void UCBrands_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try
                {
                    DispDGVBrands();
                    FetchBrandsInCB();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "CatsLoad");
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxBrand.Text) || CmbBxStatus.SelectedIndex == -1)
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

                        string chkcatid = "Select Count(BrdId) From Brands Where Brand = @brd";
                        using (SqlCommand chkcmd = new SqlCommand(chkcatid, sqlcon))
                        {
                            chkcmd.Parameters.AddWithValue("@brd", TxtBxBrand.Text.Trim());
                            int rc = 0;
                            object res = chkcmd.ExecuteScalar();
                            if (res != DBNull.Value)
                            {
                                rc = Convert.ToInt32(res);
                            }

                            if (rc > 0)
                            {
                                MessageBox.Show($"Brand: {TxtBxBrand.Text.Trim()} is Existing Already", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                return;
                            }

                            string insdata = "Insert Into Brands (Brand, Status, DateInsert) Values (@brd, @st, @dtins)";
                            using (SqlCommand inscmd = new SqlCommand(insdata, sqlcon))
                            {
                                inscmd.Parameters.AddWithValue("@brd", TxtBxBrand.Text.Trim());
                                inscmd.Parameters.AddWithValue("@st", CmbBxStatus.Text.Trim());
                                inscmd.Parameters.AddWithValue("@dtins", DateTime.Today);

                                inscmd.ExecuteNonQuery();
                                DispDGVBrands();
                                FetchBrandsInCB();
                                MessageBox.Show("Brand Record Added Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                ClearFields();
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "BrandsAdd");
                    }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxBrand.Text) || CmbBxStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Empty Fields..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show($"Are you Sure to Edit Id: {getbrndid} ?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    using (SqlConnection sqlcon = new SqlConnection(constring))
                    {
                        try
                        {
                            sqlcon.Open();
                            string chkcatid = "Select Count(BrdId) From Brands Where Brand = @brd";
                            using (SqlCommand chkcmd = new SqlCommand(chkcatid, sqlcon))
                            {
                                chkcmd.Parameters.AddWithValue("@brd", TxtBxBrand.Text.Trim());
                                int rc = 0;
                                object res = chkcmd.ExecuteScalar();
                                if (res != DBNull.Value)
                                {
                                    rc = Convert.ToInt32(res);
                                }

                                if (rc >= 2)
                                {
                                    MessageBox.Show($"Brand: {TxtBxBrand.Text.Trim()} is Existing Already", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                    return;
                                }

                                string upddata = "Update Brands Set Brand = @brd, Status = @st, DateUpdate = @dtupd Where BrdId = @brdid";
                                using (SqlCommand updcmd = new SqlCommand(upddata, sqlcon))
                                {
                                    updcmd.Parameters.AddWithValue("@brd", TxtBxBrand.Text.Trim());
                                    updcmd.Parameters.AddWithValue("@st", CmbBxStatus.Text.Trim());
                                    updcmd.Parameters.AddWithValue("@dtupd", DateTime.Today);
                                    updcmd.Parameters.AddWithValue("@brdid", getbrndid);

                                    updcmd.ExecuteNonQuery();
                                    DispDGVBrands();
                                    FetchBrandsInCB();  
                                    MessageBox.Show("Brand Record Updated Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                    ClearFields();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message, "BrandsEdit");
                        }
                    }
                }

            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxBrand.Text.Trim()) || getbrndid == 0)
            {
                MessageBox.Show("Pls Select Record First", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show($"Are you Sure to Remove Id: {getbrndid} ?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    using (SqlConnection sqlcon = new SqlConnection(constring))
                    {
                        try
                        {
                            sqlcon.Open();

                            string deldata = "Delete From Brands Where BrdId = @brdid";
                            using (SqlCommand delcmd = new SqlCommand(deldata, sqlcon))
                            {
                                delcmd.Parameters.AddWithValue("@brdid", getbrndid);

                                delcmd.ExecuteNonQuery();
                                DispDGVBrands();
                                FetchBrandsInCB();
                                MessageBox.Show("Brand Record Deleted Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                ClearFields();
                            }
                        }
                        catch (SqlException ex)
                        {
                            Debug.WriteLine(ex.Message, "BrandsRemove");
                        }
                    }
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        int getbrndid;
        private void DGVBrands_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    DataGridViewRow row = DGVBrands.Rows[e.RowIndex];
                    getbrndid = (int)row.Cells[0].Value;
                    TxtBxBrand.Text = (string)row.Cells[1].Value;
                    CmbBxStatus.Text = (string)row.Cells[2].Value;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message, "DGVBrands");
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DispDGVBrands();
            CmbBxBrand.Text = "Select Brand";
        }

        private void CmbBxBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selbrnd = CmbBxBrand.SelectedItem.ToString();

            if (selbrnd != null)
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                {
                    try
                    {
                        sqlcon.Open();

                        string seldata = $"Select * From Brands Where Brand = '{selbrnd}'";
                        using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                        {
                            SqlDataAdapter sda = new SqlDataAdapter(selcmd);
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            DGVBrands.DataSource = dt;
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "CmbBxBrand");
                    }
                }
            }
        }

        private void DispDGVBrands()
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    sqlcon.Open();

                    string seldata = "Select * From Brands";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        SqlDataAdapter sda = new SqlDataAdapter(selcmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        DGVBrands.DataSource = dt;
                        DGVBrands.Columns[0].FillWeight = 50;
                        LbTRC.Text = DGVBrands.Rows.Count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "DispDGVBrands");
                }
            }
        }

        public void ClearFields()
        {
            TxtBxBrand.Clear();
            CmbBxStatus.SelectedIndex = -1;
        }

        private void FetchBrandsInCB()
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    CmbBxBrand.Items.Clear();
                    sqlcon.Open();

                    string seldata = "Select Brand From Brands Order By BrdId";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        SqlDataReader sdr = selcmd.ExecuteReader();
                        if (sdr.HasRows)
                        {
                            while (sdr.Read())
                            {
                                string brand = (string)sdr["Brand"];
                                CmbBxBrand.Items.Add(brand);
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
            DispDGVBrands();
            FetchBrandsInCB();
        }
    }
}
