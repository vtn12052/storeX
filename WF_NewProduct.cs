using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace storeX
{
    public partial class WF_NewProduct : Form
    {
        public WF_NewProduct()
        {
            InitializeComponent();
        }



        SqlConnection connection = new SqlConnection("Data Source=LAPTOP-64M2LNRH;Initial Catalog=storeX;Integrated Security=True"); // Liên kết SQL
        private SqlConnection conn;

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

        private void btn_add_product_Click(object sender, EventArgs e) // Sự kiện click nút thêm sản phẩm
        {
            if (!validate_inputs())
                return;


            byte[] imgTemp;
            using (MemoryStream ms = new MemoryStream())
            {
                pic_product_img.Image.Save(ms, ImageFormat.Jpeg);
                imgTemp = ms.ToArray();
            }

            string name = txt_product_name.Text.Trim();

            string connStr = "Data Source=LAPTOP-64M2LNRH;Initial Catalog=storeX;Integrated Security=True";
            using (var conn = new System.Data.SqlClient.SqlConnection(connStr))
            {
                conn.Open();

                // Check if username already exists
                string checkName = "SELECT COUNT(*) FROM Products WHERE ProductName = @name";
                using (var checkCmd = new System.Data.SqlClient.SqlCommand(checkName, conn))
                {
                    checkCmd.Parameters.AddWithValue("@name", name);
                    int userCount = (int)checkCmd.ExecuteScalar();
                    if (userCount > 0)
                    {
                        MessageBox.Show("Product already exists. Please choose another.", "Duplicate name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }



            string productCode = Guid.NewGuid().ToString("N").Substring(0, 10);
            int importQty = Convert.ToInt32(txt_import_qty.Text);

            try
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    // Insert into Products table, including Quantity
                    using (SqlCommand cmdProduct = new SqlCommand(@"
                        INSERT INTO Products (ProductCode, ProductName, CostPrice, SellingPrice, InventoryQuantity)
                        VALUES (@ProductCode, @ProductName, @CostPrice, @SellingPrice, @InventoryQuantity)", connection, transaction))
                    {
                        cmdProduct.Parameters.AddWithValue("@ProductCode", productCode);
                        cmdProduct.Parameters.AddWithValue("@ProductName", txt_product_name.Text);
                        cmdProduct.Parameters.AddWithValue("@CostPrice", Convert.ToDecimal(txt_cost_price.Text));
                        cmdProduct.Parameters.AddWithValue("@SellingPrice", Convert.ToDecimal(txt_sell_price.Text));
                        cmdProduct.Parameters.AddWithValue("@InventoryQuantity", importQty);
                        cmdProduct.ExecuteNonQuery();
                    }
                    // Insert into ProductImports table
                    using (SqlCommand cmdProductImport = new SqlCommand(@"
                        INSERT INTO ProductImports (ProductCode, ImportDate, QuantityImported)
                        VALUES (@ProductCode, @ImportDate, @QuantityImported)", connection, transaction))
                    {
                        cmdProductImport.Parameters.AddWithValue("@ProductCode", productCode);
                        cmdProductImport.Parameters.AddWithValue("@ImportDate", txt_date.Value.Date);
                        cmdProductImport.Parameters.AddWithValue("@QuantityImported", importQty);
                        cmdProductImport.ExecuteNonQuery();
                    }
                    // Insert into ProductImages table
                    byte[] imgData = Save_Photo();
                    if (imgData != null)
                    {
                        using (SqlCommand cmdImage = new SqlCommand(@"
                        INSERT INTO ProductImages (ProductCode, ImageData)
                        VALUES (@ProductCode, @ImageData)", connection, transaction))
                        {
                            cmdImage.Parameters.AddWithValue("@ProductCode", productCode);
                            cmdImage.Parameters.Add("@ImageData", SqlDbType.VarBinary).Value = imgTemp;
                            cmdImage.ExecuteNonQuery();
                        }

                    }
                    transaction.Commit();
                }

                MessageBox.Show("Operation successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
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
        private void clear_inputs() // Hàm xóa dữ liệu đầu vào
        {
            txt_cost_price.Clear();
            txt_product_name.Clear();
            txt_sell_price.Clear();
            txt_import_qty.Clear();
            pic_product_img.Image = Properties.Resources.NoImage;
        }
        private void btn_clear_Click(object sender, EventArgs e)    // Sự kiện click nút làm mới
        {
            clear_inputs();
        }
    }
}
