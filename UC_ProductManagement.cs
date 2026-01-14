using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace storeX
{
    public partial class UC_ProductManagement : UserControl
    {
        public UC_ProductManagement()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection("Data Source=LAPTOP-64M2LNRH;Initial Catalog=storeX;Integrated Security=True"); // Liên kết SQL

        public void RefreshData()
        {
            load_DGV();
        }

        private void UC_product_management_Load(object sender, EventArgs e) // Refresh UserControl
        {
            load_DGV();
        }

        private void load_DGV() // Hàm tải dữ liệu vào DataGridView
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM vw_ProductInformations", connection);
            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            pic_product_img.Image = Properties.Resources.NoImage;
            DataGridViewImageColumn imgCol = (DataGridViewImageColumn)product_data.Columns[5];
            imgCol.ImageLayout = DataGridViewImageCellLayout.Stretch;

            clear_inputs();
            product_data.DataSource = dt;
            product_data.EnableHeadersVisualStyles = false;
            product_data.RowHeadersVisible = false;
            product_data.RowTemplate.Height = 60;
            product_data.ReadOnly = true;

            btn_update_product.Show();
            btn_delete_product.Show();
            btn_save_changes.Hide();
            btn_save_changes.SendToBack();
            btn_cancel.Hide();
            btn_upload_img.Hide();
            btn_clear.Hide();

            txt_product_name.Enabled = false;
            txt_cost_price.Enabled = false;
            txt_sell_price.Enabled = false;
            txt_import_qty.Enabled = false;
            txt_date.Enabled = false;
        }

        private void product_data_Click(object sender, EventArgs e) // Sự kiện click vào dòng dữ liệu trong DataGridView
        {
            txt_product_name.Enabled = false;
            txt_cost_price.Enabled = false;
            txt_sell_price.Enabled = false;
            txt_import_qty.Enabled = false;
            txt_date.Enabled = false;

            btn_upload_img.Hide();
            btn_clear.Hide();
            if (btn_save_changes.Visible)
            {
                txt_product_name.Enabled = true;
                txt_cost_price.Enabled = true;
                txt_sell_price.Enabled = true;
                btn_upload_img.Show();
                btn_clear.Show();
            }
            if (product_data.CurrentRow != null && product_data.CurrentRow.Cells[5].Value != DBNull.Value)
            {
                byte[] img = (byte[])product_data.CurrentRow.Cells[5].Value;
                using (MemoryStream ms = new MemoryStream(img))
                {
                    txt_product_name.Text = product_data.CurrentRow.Cells[1].Value.ToString();
                    pic_product_img.Image = Image.FromStream(ms);
                    txt_cost_price.Text = product_data.CurrentRow.Cells[3].Value.ToString();
                    txt_sell_price.Text = product_data.CurrentRow.Cells[4].Value.ToString();
                    txt_import_qty.Text = product_data.CurrentRow.Cells[7].Value.ToString();
                    txt_date.Value = Convert.ToDateTime(product_data.CurrentRow.Cells[6].Value);
                }
            }
        }

        private byte[] Save_Photo() // Hàm lưu ảnh sản phẩm dưới dạng byte[]
        {
            if (pic_product_img.Image != null)
            {
                using (Image img = new Bitmap(pic_product_img.Image))
                {
                    ImageConverter converter = new ImageConverter();
                    return (byte[])converter.ConvertTo(img, typeof(byte[]));
                }
            }
            return null;
        }

        private void btn_upload_img_Click(object sender, EventArgs e) // Sự kiện click nút thêm ảnh
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (var imgTemp = Image.FromFile(ofd.FileName))
                {
                    pic_product_img.Image = new Bitmap(imgTemp);
                }
            }
        }

        private bool validate_inputs(bool includeImage = true) // Hàm kiểm tra đầu vào
        {
            if (string.IsNullOrWhiteSpace(txt_cost_price.Text))
            {
                MessageBox.Show("Enter a valid price", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txt_product_name.Text))
            {
                MessageBox.Show("Product name is required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txt_sell_price.Text, out decimal price))
            {
                MessageBox.Show("Enter a valid price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txt_import_qty.Text, out int quantity))
            {
                MessageBox.Show("Enter a valid quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (includeImage && pic_product_img.Image == null)
            {
                MessageBox.Show("Product image is required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btn_update_product_Click(object sender, EventArgs e) // Sự kiện click nút cập nhật sản phẩm
        {
            btn_update_product.Hide();
            btn_cancel.Show();
            btn_save_changes.Show();
            btn_save_changes.BringToFront();
            btn_delete_product.Hide();
            btn_add_product.Hide();
            txt_product_name.Enabled = true;
            txt_cost_price.Enabled = true;
            txt_sell_price.Enabled = true;
            btn_upload_img.Show();
            btn_clear.Show();
        }

        private void btn_delete_product_Click(object sender, EventArgs e) // Sự kiện click nút xóa sản phẩm
        {
            if (product_data.SelectedRows.Count < 0)
            {
                MessageBox.Show("Please select a product to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in product_data.SelectedRows)
            {
                var confirm = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (confirm != DialogResult.OK)
                    return;

                string productCode = row.Cells[0].Value.ToString();

                try
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        // Delete from ProductImages first if exists
                        using (SqlCommand cmdImg = new SqlCommand("DELETE FROM ProductImages WHERE ProductCode = @productid", connection, transaction))
                        {
                            cmdImg.Parameters.AddWithValue("@productid", productCode);
                            cmdImg.ExecuteNonQuery();
                        }

                        // Delete from Products
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE ProductCode = @productid", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@productid", productCode);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }

                    MessageBox.Show("Product deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    load_DGV();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (connection.State == ConnectionState.Open)
                        connection.Close();
                }
            }
        }


        private void clear_inputs() // Hàm xóa dữ liệu đầu vào
        {
            btn_add_product.Show();
            btn_delete_product.Hide();
            btn_update_product.Hide();
            txt_cost_price.Clear();
            txt_product_name.Clear();
            txt_sell_price.Clear();
            txt_import_qty.Clear();
            pic_product_img.Image = Properties.Resources.NoImage;
        }

        private void btn_clear_Click(object sender, EventArgs e) // Sự kiện click nút làm mới
        {
            clear_inputs();
        }

        private void btn_search_product_Click(object sender, EventArgs e) // Sự kiện click nút tìm kiếm sản phẩm
        {
            var searchService = new CL_Search(connection.ConnectionString);
            string keyword = txt_search_product.Text.Trim();
            product_data.DataSource = searchService.SearchProducts(keyword);
        }

        private void cbb_filter_product_SelectedIndexChanged(object sender, EventArgs e) // Sự kiện thay đổi lựa chọn bộ lọc sản phẩm
        {
            var filterService = new CL_Filter(connection.ConnectionString);
            string name = null;
            decimal? minPrice = null, maxPrice = null;
            string sortColumn = null;
            bool sortAscending = true;
            DateTime? minDate = null, maxDate = null;

            switch (cbb_filter_product.SelectedItem.ToString())
            {
                case "All":
                    break;
                case "Price < 100":
                    maxPrice = 100;
                    break;
                case "Price 100 - 500":
                    minPrice = 100;
                    maxPrice = 500;
                    break;
                case "Price > 500":
                    minPrice = 500;
                    break;
                case "Oldest-Newest":
                    sortColumn = "ImportDate";
                    sortAscending = true;
                    break;
                case "Newest-Oldest":
                    sortColumn = "ImportDate";
                    sortAscending = false;
                    break;
                case "By Name (A-Z)":
                    sortColumn = "ProductName";
                    sortAscending = true;
                    break;
                case "By Name (Z-A)":
                    sortColumn = "ProductName";
                    sortAscending = false;
                    break;
            }

            DataTable result = filterService.FilterProducts(
                code: null,
                id: null,
                name: name,
                minPrice: minPrice,
                maxPrice: maxPrice,
                minDate: minDate,
                maxDate: maxDate
            );

            if (!string.IsNullOrEmpty(sortColumn) && result != null)
            {
                string sortOrder = sortAscending ? "ASC" : "DESC";
                result.DefaultView.Sort = $"{sortColumn} {sortOrder}";
                product_data.DataSource = result.DefaultView.ToTable();
            }
            else
            {
                product_data.DataSource = result;
            }
        }

        private void btn_add_product_Click(object sender, EventArgs e)
        {
            WF_NewProduct newProductForm = new WF_NewProduct();
            newProductForm.Show();
            newProductForm.FormClosed += (s, args) =>
            {
                load_DGV();
            };
        }

        private void btn_save_changes_Click(object sender, EventArgs e) // Sự kiện click nút lưu thay đổi sản phẩm
        {

            if (product_data.CurrentRow == null || product_data.CurrentRow.Cells[0].Value == null ||
                product_data.CurrentRow.Cells[0].Value == DBNull.Value)
            {
                MessageBox.Show("Please select a valid product to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!validate_inputs(false))
                return;

            string productCode = product_data.CurrentRow.Cells[0].Value.ToString();

            try
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    // Update Products table
                    using (SqlCommand cmdProduct = new SqlCommand(@"
                        UPDATE Products 
                        SET ProductName=@ProductName, 
                            SellingPrice=@SellingPrice, 
                            CostPrice=@CostPrice

                        WHERE ProductCode=@ProductCode", connection, transaction))
                    {
                        cmdProduct.Parameters.AddWithValue("@ProductName", txt_product_name.Text);
                        cmdProduct.Parameters.AddWithValue("@SellingPrice", Convert.ToDecimal(txt_sell_price.Text));
                        cmdProduct.Parameters.AddWithValue("@CostPrice", Convert.ToDecimal(txt_cost_price.Text));
                        cmdProduct.Parameters.AddWithValue("@ProductCode", productCode);
                        cmdProduct.ExecuteNonQuery();
                    }
                    // Update ProductImports table
                    using (SqlCommand cmdProductImport = new SqlCommand(@"
                        UPDATE ProductImports 
                        SET ImportDate=@ImportDate, 
                            QuantityImported=@QuantityImported
                        WHERE ProductCode=@ProductCode", connection, transaction))
                    {
                        cmdProductImport.Parameters.AddWithValue("@ImportDate", txt_date.Value);
                        cmdProductImport.Parameters.AddWithValue("@QuantityImported", Convert.ToInt32(txt_import_qty.Text));
                        cmdProductImport.Parameters.AddWithValue("@ProductCode", productCode);
                        cmdProductImport.ExecuteNonQuery();
                    }
                    // Update ProductImages table if image is present
                    byte[] imgData = Save_Photo();
                    if (imgData != null)
                    {
                        using (SqlCommand cmdImage = new SqlCommand(@"
                            IF EXISTS (SELECT 1 FROM ProductImages WHERE ProductCode=@ProductCode)
                                UPDATE ProductImages SET ImageData=@ImageData WHERE ProductCode=@ProductCode
                            ELSE
                                INSERT INTO ProductImages (ProductCode, ImageData) VALUES (@ProductCode, @ImageData)", connection, transaction))
                        {
                            cmdImage.Parameters.AddWithValue("@ProductCode", productCode);
                            cmdImage.Parameters.Add("@ImageData", SqlDbType.VarBinary).Value = imgData;
                            cmdImage.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
                MessageBox.Show("Product updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                load_DGV();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            txt_product_name.Enabled = false;
            txt_cost_price.Enabled = false;
            txt_sell_price.Enabled = false;
            txt_import_qty.Enabled = false;
            txt_date.Enabled = false;

            pic_product_img.Image = Properties.Resources.NoImage;
            btn_save_changes.Hide();
            btn_save_changes.SendToBack();
            btn_upload_img.Hide();
            btn_add_product.Show();
            btn_clear.Hide();
            btn_cancel.Hide();
            btn_update_product.Show();
            btn_update_product.BringToFront();
            btn_delete_product.Show();
        }
    }
}
