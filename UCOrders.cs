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
    public partial class UCOrders : UserControl
    {
        public UCOrders()
        {
            InitializeComponent();
        }

        readonly string constring = @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\CSharp\WinFormsNetFmwk1\ComputerShopMS\ComputerShop.mdf;Integrated Security = True";
        
        private void UCOrders_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try
                {
                    FetchProductsInCB();
                }
                catch(Exception ex)
                {
                    Debug.WriteLine(ex.Message, "UCOrdersLoad");
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (CheckEmptyFields())
            {
                MessageBox.Show("Empty Fields..", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return; 
            }
            try
            {
                
                bool flag = false;

                foreach (DataGridViewRow row in DGVOrders.Rows)
                {
                    if (row.Cells[1].Value != null && (string)row.Cells[2].Value == CmbBxProd.Text)
                    {
                        row.Cells[5].Value = TxtBxTotal.Text;
                        row.Cells[3].Value = NUDPrice.Value;
                        row.Cells[4].Value = NUDQty.Value;

                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    DGVOrders.Rows.Add(TxtBxCustname.Text.Trim(), MskdTxtBxCustNum.Text, CmbBxProd.Text, NUDPrice.Value, NUDQty.Value, TxtBxTotal.Text, null);
                }

                CalcTotalAmount();
                
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message, "OrdersAdd");
            }
        }

        private void BtnClear1_Click(object sender, EventArgs e)
        {
            ClearFields1();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (NUDPaidAmnt.Value == 0 || NUDPaidAmnt.Value < Convert.ToDecimal(TxtBxTotalAmount.Text))
            {
                MessageBox.Show("Invalid Amount", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return; 
            }
            else
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                {
                    try
                    {
                        sqlcon.Open();
                        string insdata = "Insert Into Orders (CustName, CustNumb, DateOrder, TotalAmount, PaidAmount, Change, PaymentStatus) Values (@cstnm, @cstnumb, @dtord, @totamnt, @pdamnt, @chng, @ps)";
                        using (SqlCommand inscmd = new SqlCommand(insdata, sqlcon))
                        {
                            inscmd.Parameters.AddWithValue("@cstnm", TxtBxCustname.Text.Trim());
                            inscmd.Parameters.AddWithValue("@cstnumb", MskdTxtBxCustNum.Text);
                            inscmd.Parameters.AddWithValue("@dtord", DTP1.Value);
                            inscmd.Parameters.AddWithValue("@totamnt", TxtBxTotalAmount.Text);
                            inscmd.Parameters.AddWithValue("@pdamnt", NUDPaidAmnt.Value);
                            inscmd.Parameters.AddWithValue("@chng", TxtBxChange.Text);
                            inscmd.Parameters.AddWithValue("@ps", CmbBxPymntSts.Text);

                            int ra = inscmd.ExecuteNonQuery();
                            if (ra > 0)
                            {
                                MessageBox.Show("Order Saved Successfully", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                            }

                            List<string> Prods = new List<string>();
                            List<int> Qtys = new List<int>();

                            foreach (DataGridViewRow row in DGVOrders.Rows)
                            {
                                if (row.Cells[2].Value != null)
                                {
                                    Prods.Add((string)row.Cells[2].Value);
                                    Qtys.Add(Convert.ToInt32(row.Cells[4].Value));
                                }
                            }

                            for (int i = 0; i < Prods.Count; i++)
                            {
                               string getprod = Prods[i];
                               int getqty = Qtys[i];

                                string updstock = "Update Products Set Stock = Stock - @qty Where Product = @prod";
                                using (SqlCommand updstckcmd = new SqlCommand(updstock, sqlcon))
                                {
                                    updstckcmd.Parameters.AddWithValue("@prod", getprod);
                                    updstckcmd.Parameters.AddWithValue("@qty", getqty);

                                    updstckcmd.ExecuteNonQuery();
                                }

                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        Debug.WriteLine(ex.Message, "BtnSave");
                    }
                }
            }
        }

        private void BtnReceipt_Click(object sender, EventArgs e)
        {
            try
            {
                PPD1.ShowDialog();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message, "BtnReceipt");
            }
        }
        
        private void BtnClear2_Click(object sender, EventArgs e)
        {
            TxtBxTotalAmount.Clear();
            TxtBxChange.Clear();
            NUDPaidAmnt.Value = 0;
            CmbBxPymntSts.SelectedIndex = -1;
        }

        private void CmbBxProd_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selprod = CmbBxProd?.Text;
            NUDPrice.Value = 0;
            TxtBxTotal.Text = string.Empty;

            if (selprod != null)
            {
                using (SqlConnection sqlcon = new SqlConnection(constring))
                {
                    try
                    {
                        sqlcon.Open();
                        string seldata = $"Select * From Products Where Product = '{selprod}' AND DateDelete is NULL";
                        using (SqlCommand selcmd =  new SqlCommand(seldata, sqlcon))
                        {
                            SqlDataReader sdr = selcmd.ExecuteReader();
                            if (sdr.Read())
                            {
                                if (sdr["Price"] != DBNull.Value)
                                {
                                    NUDPrice.Value = Convert.ToDecimal(sdr["Price"]);
                                }
                            }
                            sdr.Close();
                        }

                        ptotal = (int)NUDQty.Value * NUDPrice.Value;
                        TxtBxTotal.Text = ptotal.ToString("0.00");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message, "CmbBxProd");
                    }
                }
            }
        }

        decimal ptotal;
        private void NUDQty_ValueChanged(object sender, EventArgs e)
        {
            ptotal = (int)NUDQty.Value * NUDPrice.Value;
            TxtBxTotal.Text = ptotal.ToString("0.00");    
        }

        private void DGVOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 6)
                {
                    DGVOrders.Rows.RemoveAt(DGVOrders.CurrentCell.RowIndex);
                    CalcTotalAmount();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message, "DGVOrdersCellDoubleClick");
            }
        }

        private void DGVOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if(e.RowIndex != -1)
                {
                    DataGridViewRow row = DGVOrders.Rows[e.RowIndex];

                    TxtBxCustname.Text = (string) row.Cells[0].Value;
                    MskdTxtBxCustNum.Text = (string)row.Cells[1].Value;
                    CmbBxProd.Text = (string)row.Cells[2].Value;
                    NUDPrice.Value = (decimal)row.Cells[3].Value;
                    NUDQty.Value = (decimal)row.Cells[4].Value;
                    TxtBxTotal.Text = (string)row.Cells[5].Value;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message, "DGVCellClick");
            }
        }

        private void NUDPaidAmnt_ValueChanged(object sender, EventArgs e)
        {
            decimal totamnt = Convert.ToDecimal(TxtBxTotalAmount.Text);
            decimal paidamount = NUDPaidAmnt.Value;
            decimal change = paidamount - totamnt;

            TxtBxChange.Text = change.ToString("0.00");
        }

        private void PD1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // Recalculate totals and bill number before printing
            CalcTotalAmount();
            BillNo();

            int y = 50;
            int left = 50;
            int colwidth = 120;

            Font headerfont = new Font("Cambria", 18, FontStyle.Bold);
            Font font = new Font("Arial", 12, FontStyle.Bold);
            Font smallfont = new Font("Segoe UI", 10, FontStyle.Bold);

            int centrex1 = (int)(e.PageBounds.Width - e.Graphics.MeasureString("FALCON COMPUTERS", headerfont).Width) / 2;
            int centrex2 = (int)(e.PageBounds.Width - e.Graphics.MeasureString("Thank You for Shopping!", font).Width) / 2;
            int centrex3 = (int)(e.PageBounds.Width - e.Graphics.MeasureString("Visit Again!", font).Width) / 2;

            // Store Header
            e.Graphics.DrawString("FALCON COMPUTERS", headerfont, Brushes.Firebrick, centrex1, y);
            y += 80;

            string date = $"Date: {DateTime.Now:dd/MM/yyyy hh:mm tt}";
            int datex = (int)((e.PageBounds.Width - left) - e.Graphics.MeasureString(date, font).Width);

            // Date + Bill No
            e.Graphics.DrawString($"Bill No: {billnum - 1}", font, Brushes.Black, left, y);
            e.Graphics.DrawString(date, font, Brushes.Black, datex, y);
            y += 30;

            e.Graphics.DrawLine(Pens.Black, left, y, e.PageBounds.Width - left, y);
            y += 20;

            // Table Headers
            string[] headers = { "Sl No.", "ProductName", "Category", "Brand", "Quantity", "Price" };
            for (int i = 0; i < headers.Length; i++)
            {
                e.Graphics.DrawString(headers[i], font, Brushes.Navy, left + (i * colwidth), y);
            }
            y += 25;

            e.Graphics.DrawLine(Pens.Black, left, y, e.PageBounds.Width - left, y);
            y += 10;

            int slnum = 1;

            // Table Rows - iterate normally (no inner i++)
            for (int i = 0; i < DGVOrders.Rows.Count; i++)
            {
                DataGridViewRow row = DGVOrders.Rows[i];

                // Safely get product name; skip rows without a product
                string pname = row.Cells[2].Value?.ToString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(pname))
                {
                    continue;
                }

                // Category and Brand for the Product
                string cat = FetchCatAtProd(pname) ?? string.Empty;
                string brnd = FetchBrandAtProd(pname) ?? string.Empty;

                // Measure and draw wrapped product name
                int textwidth = 120;
                SizeF textsize = e.Graphics.MeasureString(pname, smallfont, textwidth);

                // Serial number
                e.Graphics.DrawString(slnum.ToString(), smallfont, Brushes.Black, left + 0, y);

                // Product name (wrapped into textwidth)
                e.Graphics.DrawString(pname, smallfont, Brushes.Black, new RectangleF(left + 120, y, textwidth, textsize.Height));
                e.Graphics.DrawString(cat, smallfont, Brushes.Black, left + 240, y);
                e.Graphics.DrawString(brnd, smallfont, Brushes.Black, left + 360, y);

                // Quantity and Price/Total - null-safe access
                string qtytext = row.Cells[4].Value?.ToString() ?? "0";
                string pricetext = row.Cells[5].Value?.ToString() ?? "0.00";

                e.Graphics.DrawString(qtytext, smallfont, Brushes.Black, left + 480, y);
                e.Graphics.DrawString(pricetext, smallfont, Brushes.Black, left + 600, y);

                // Advance y by wrapped height (or default row height)
                y += (int)textsize.Height > 25 ? (int)textsize.Height : 25;

                // Increment SlNum
                slnum++;

                // Pagination check
                if (y > e.MarginBounds.Height)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            y += 20;
            e.Graphics.DrawLine(Pens.Black, left, y, e.PageBounds.Width - left, y);
            y += 30;

            // Summary Price Section - format decimals correctly
            decimal totalprice = 0m;
            decimal.TryParse(TxtBxTotalAmount.Text, out totalprice);

            decimal tenderedcash = NUDPaidAmnt.Value;
            decimal changeamt = 0m;
            decimal.TryParse(TxtBxChange.Text, out changeamt);

            DrawRightAligned(e.Graphics, "TotalPrice(₹):", totalprice.ToString("0.00"), font, left, ref y);
            DrawRightAligned(e.Graphics, "TenderedCash(₹):", tenderedcash.ToString("0.00"), font, left, ref y);
            DrawRightAligned(e.Graphics, "TenderedChange(₹):", changeamt.ToString("0.00"), font, left, ref y);

            y += 30;
            e.Graphics.DrawLine(Pens.Black, left, y, e.PageBounds.Width - left, y);
            y += 30;

            // Footer
            e.Graphics.DrawString("Thank You for Shopping!", font, Brushes.Black, centrex2, y);
            y += 25;
            e.Graphics.DrawString("Visit Again!", smallfont, Brushes.Black, centrex3, y);

            e.HasMorePages = false;
        }

        private void DrawRightAligned(Graphics g, string label, string value, Font font, int left, ref int y)
        {
            g.DrawString(label, font, Brushes.Navy, left + 300, y);
            g.DrawString(value, font, Brushes.Black, left + 520, y);
            y += 30;
        }

        #region NormalMethods

        private void FetchProductsInCB()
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
                        if (sdr.HasRows)
                        {
                            while (sdr.Read())
                            {
                                string prod = (string)sdr["Product"];
                                CmbBxProd.Items.Add(prod);
                            }
                        }
                        sdr.Close();
                    }

                }
                catch (SqlException ex)
                {
                    Debug.WriteLine(ex.Message, "FetchProducts");
                }
            }
        }


        string category, brand;
        private string FetchCatAtProd(string product)
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    sqlcon.Open();

                    string seldata = "Select * From Products Where Product = @prod";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        selcmd.Parameters.AddWithValue("@prod", product);
                        SqlDataReader sdr = selcmd.ExecuteReader();
                        if (sdr.Read())
                        {
                            category = (string)sdr["Category"];

                        }
                        sdr.Close();
                    }

                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "FetchCatagoryAtProd");
                }
            }
            return category;
        }

        private string FetchBrandAtProd(string product)
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    sqlcon.Open();

                    string seldata = "Select * From Products Where Product = @prod";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        selcmd.Parameters.AddWithValue("@prod", product);
                        SqlDataReader sdr = selcmd.ExecuteReader();
                        if (sdr.Read())
                        {
                            brand = (string)sdr["Brand"];
                        }
                        sdr.Close();
                    }

                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "FetchBrandAtProd");
                }
            }
            return brand;
        }

        int billnum = 1;
        private void BillNo()
        {
            using (SqlConnection sqlcon = new SqlConnection(constring))
            {
                try
                {
                    sqlcon.Open();

                    string seldata = "Select Count(Id) From Orders";
                    using (SqlCommand selcmd = new SqlCommand(seldata, sqlcon))
                    {
                        object res = selcmd.ExecuteScalar();
                        if (res != DBNull.Value)
                        {
                            billnum = (int)res + 1;
                        }
                    }

                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message, "BillNum");
                }
            }
        }

        private void CalcTotalAmount()
        {
            decimal totalamount = 0;
            foreach (DataGridViewRow row in DGVOrders.Rows)
            {
                if (row.Cells[5].Value != null)
                {
                    totalamount += Convert.ToDecimal(row.Cells[5].Value);
                }
            }
            TxtBxTotalAmount.Text = totalamount.ToString("0.00");
        }

        public void ClearFields1()
        {
            TxtBxCustname.Clear();
            MskdTxtBxCustNum.Clear();
            CmbBxProd.SelectedItem = null;
            NUDPrice.Value = 0;
            NUDQty.Value = 0;
            TxtBxTotal.Clear();
        }

        private bool CheckEmptyFields()
        {
            if (string.IsNullOrEmpty(TxtBxCustname.Text) || !MskdTxtBxCustNum.MaskCompleted || string.IsNullOrEmpty(TxtBxTotal.Text) || NUDPrice.Value == 0 || NUDQty.Value == 0)
            {
                return true;
            }
            return false;
        }

        public void RefreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)RefreshData);
                return;
            }

            FetchProductsInCB();
        }

        #endregion NormalMethods
    }

    

}
