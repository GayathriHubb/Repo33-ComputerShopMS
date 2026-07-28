using Computer;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComputerShopMS.Services;

namespace ComputerShopMS
{
    public partial class UCProducts : UserControl
    {
        public UCProducts()
        {
            InitializeComponent();
        }

        readonly string constring = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CSharp\WinFormsNetFmwk1\ComputerShopMS\ComputerShop.mdf;Integrated Security = True";

        byte[] imagedata;
        
        private void UCProducts_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try
                {
                    DispDGVProds();
                    FetchProdsInCB();
                    FetchCategoriesInCB();
                    FetchBrandsInCB();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "ProdsLoad");
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (CheckEmptyFields())
            {
                MessageBox.Show("Pls Fill All Fields and Select an Image", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                {
                    try
                    {
                        sqlcon.Open();

                        string chkprod = "Select Count(ProdId) From Products Where Product = @pd";
                        using (SqlCommand chkcmd = new SqlCommand(chkprod, sqlcon))
                        {
                            chkcmd.Parameters.AddWithValue("@pd", TxtBxProd.Text.Trim());

                            int rc = 0;
                            object res = chkcmd.ExecuteScalar();    
                            if (res != DBNull.Value)
                            {
                                rc = Convert.ToInt32(res);
                            }

                            if (rc != 0)
                            {
                                MessageBox.Show($"Product: {TxtBxProd.Text} is Existing Already", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                return;
                            }

                            string insdata = "Insert Into Products (Product, Category, Brand, Stock, Price, Status, Image, DateInsert) Values (@pd, @cat, @brnd, @stck, @price, @sts, @img, @dtins)";
                            using (SqlCommand inscmd =  new SqlCommand(insdata, sqlcon))
                            {
                                imagedata = File.ReadAllBytes(imgpath);

                                inscmd.Parameters.AddWithValue("@pd", TxtBxProd.Text.Trim());
                                inscmd.Parameters.AddWithValue("@cat", CmbBxCategory.SelectedItem.ToString());
                                inscmd.Parameters.AddWithValue("@brnd", CmbBxBrand.SelectedItem.ToString());
                                inscmd.Parameters.AddWithValue("@stck", (int)NUDStock.Value);
                                inscmd.Parameters.AddWithValue("@price", (decimal)NUDPrice.Value);
                                inscmd.Parameters.AddWithValue("@sts", CmbBxStatus.SelectedItem.ToString());
                                inscmd.Parameters.AddWithValue("@img", imagedata);
                                inscmd.Parameters.AddWithValue("@dtins", DateTime.Now);

                                inscmd.ExecuteNonQuery();
                                DispDGVProds();
                                FetchProdsInCB();
                                
                                MessageBox.Show("Product Record Added Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                ClearFields();
                                
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "ProdsAdd");
                    }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (CheckEmptyFields())
            {
                MessageBox.Show("Pls Fill All Fields..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show($"Are you Sure to Edit Id: {getid} ?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    using (SqlConnection sqlcon = new SqlConnection(constring))
                    {
                        try
                        {
                            sqlcon.Open();
                            string chkprod = "Select Count(ProdId) From Products Where Product = @pd";
                            using (SqlCommand chkcmd = new SqlCommand(chkprod, sqlcon))
                            {
                                chkcmd.Parameters.AddWithValue("@pd", TxtBxProd.Text.Trim());

                                int rc = 0;
                                object res = chkcmd.ExecuteScalar();
                                if (res != DBNull.Value)
                                {
                                    rc = Convert.ToInt32(res);
                                }

                                if (rc >= 2)
                                {
                                    MessageBox.Show($"Product: {TxtBxProd.Text} is Existing Already", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                    return;
                                }

                                string upddata = "Update Products Set Product = @pd, Category = @cat, Brand = @brnd, Stock = @stck, Price = @price, Status = @sts, DateUpdate = @dtupd Where ProdId = @id";
                                using (SqlCommand updcmd = new SqlCommand(upddata, sqlcon))
                                {

                                    updcmd.Parameters.AddWithValue("@pd", TxtBxProd.Text.Trim());
                                    updcmd.Parameters.AddWithValue("@cat", CmbBxCategory.SelectedItem.ToString());
                                    updcmd.Parameters.AddWithValue("@brnd", CmbBxBrand.SelectedItem.ToString());
                                    updcmd.Parameters.AddWithValue("@stck", (int)NUDStock.Value);
                                    updcmd.Parameters.AddWithValue("@price", (decimal)NUDPrice.Value);
                                    updcmd.Parameters.AddWithValue("@sts", CmbBxStatus.SelectedItem.ToString());
                                    updcmd.Parameters.AddWithValue("@dtupd", DateTime.Now);
                                    updcmd.Parameters.AddWithValue("@id", getid);

                                    updcmd.ExecuteNonQuery();
                                    DispDGVProds();
                                    FetchProdsInCB();
                                    MessageBox.Show("Product Record Updated Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                    ClearFields();
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message, "ProdsEdit");
                        }
                    }
                }
               
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBxProd.Text) || getid == 0)
            {
                MessageBox.Show("Pls Select Record First", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show($"Are you Sure to Remove Id: {getid} ?", "Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    using (SqlConnection sqlcon = new SqlConnection(constring))
                    {
                        try
                        {
                            sqlcon.Open();

                            string deldata = "Update Products Set DateDelete = @dtdel Where ProdId = @pdid";
                            using (SqlCommand delcmd = new SqlCommand(deldata, sqlcon))
                            {
                                delcmd.Parameters.AddWithValue("@pdid", getid);
                                delcmd.Parameters.AddWithValue("dtdel", DateTime.Today);

                                delcmd.ExecuteNonQuery();
                                DispDGVProds();
                                FetchProdsInCB();
                                MessageBox.Show("Product Record Deleted Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                                ClearFields();  
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message, "ProdsRemove");
                        }
                    }
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        int getid;
        private void DGVProds_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    DataGridViewRow row = DGVProds.Rows[e.RowIndex];
                    getid = (int)row.Cells[0].Value;
                    TxtBxProd.Text = (string)row.Cells[1].Value;
                    CmbBxCategory.Text = (string)row.Cells[2].Value;
                    CmbBxBrand.Text = (string)row.Cells[3].Value;
                    NUDStock.Value = Convert.ToInt32(row.Cells[4].Value);
                    NUDPrice.Value = Convert.ToDecimal(row.Cells[5].Value);
                    CmbBxStatus.Text = (string)row.Cells[6].Value;

                    byte[] image = (byte[])row.Cells[7].Value;
                    MemoryStream ms = new MemoryStream(image);
                    PicBxProd.Image = Image.FromStream(ms);

                    BtnPhoto.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message, "DGVProds");
            }
        }

        string imgpath;
        private void BtnPhoto_Click(object sender, EventArgs e)
        {
            try
            {
                if (Ofd1.ShowDialog() == DialogResult.OK)
                {
                    imgpath = Ofd1.FileName;
                    PicBxProd.Image = Image.FromFile(imgpath);
                    
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message, "BtnPhoto");
            }
            
        }

        private void CmbBxProd_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selprod = CmbBxProd?.Text;    

            if (selprod != null)
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                {
                    try
                    {
                        sqlcon.Open();

                        string seldata = $"Select ProdId, Product, Category, Brand, Stock, Price, Status, Image, DateInsert From Products Where Product = '{selprod}' AND DateDelete is NULL";
                        using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                        {
                            SqlDataAdapter sda = new SqlDataAdapter(selcmd);
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            DGVProds.DataSource = dt;
                        }
                    }
                    catch (SqlException ex)
                    {
                        Debug.WriteLine(ex.Message, "CmbBxProds");
                    }
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DispDGVProds();
            CmbBxProd.Text = "Select Product";
        }

        public void ClearFields()
        {
            TxtBxProd.Clear();
            CmbBxCategory.SelectedIndex = -1;
            CmbBxBrand.SelectedIndex = -1;
            CmbBxStatus.SelectedIndex = -1;
            NUDStock.Value = 0;
            NUDPrice.Value = 0;
            PicBxProd.Image = null;
            BtnPhoto.Enabled = true;
            getid = 0;
        }

        private bool CheckEmptyFields()
        {
            bool IsValid = ProductValidationService.IsProductValid(
                TxtBxProd.Text,
                CmbBxCategory.SelectedIndex != -1,
                CmbBxBrand.SelectedIndex != -1,
                CmbBxStatus.SelectedIndex != -1,
                NUDStock.Value,
                NUDPrice.Value,
                PicBxProd.Image != null);

            return !IsValid;
        }
        

        private void DispDGVProds()
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    sqlcon.Open();

                    string seldata = "Select ProdId, Product, Category, Brand, Stock, Price, Status, Image, DateInsert From Products Where DateDelete is NULL";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        SqlDataAdapter sda = new SqlDataAdapter(selcmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        DGVProds.DataSource = dt;

                        DGVProds.Columns[7].ValueType = typeof(Image);
                        foreach (DataGridViewImageColumn imgcol in DGVProds.Columns.OfType<DataGridViewImageColumn>())
                        {
                            imgcol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                        }
                        
                        LbTRC.Text = DGVProds.Rows.Count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "DispProds");
                }

            }
        }

        private void FetchProdsInCB()
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    CmbBxProd.Items.Clear();
                    sqlcon.Open();

                    string seldata = "Select Product From Products Order By ProdId";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        SqlDataReader sdr = selcmd.ExecuteReader();
                        while (sdr.Read())
                        {
                            string prod = (string)sdr["Product"];
                            CmbBxProd.Items.Add(prod);
                        }
                    }
                    
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "ProdsCB");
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
                    Debug.WriteLine(ex.Message, "CatgsCB");
                }
            }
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
            if(InvokeRequired)
            {
                Invoke((MethodInvoker)RefreshData);
                return;
            }
            DispDGVProds();
            FetchProdsInCB();
            FetchCategoriesInCB();
            FetchBrandsInCB();
        }
    }
}
