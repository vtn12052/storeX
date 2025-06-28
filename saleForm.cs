using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace storeX
{
    public partial class saleForm : Form
    {
        public saleForm()
        {
            InitializeComponent();
        }

        private void saleForm_Load(object sender, EventArgs e)
        {
            RefreshAllTables();
            nvg_home_Click(sender, e);
        }

        private void RefreshAllTables()
        {
            UC_product_management1.RefreshData();
            UC_customer_management1.RefreshData();
        }

        private void nvg_products_Click(object sender, EventArgs e)
        {
            UC_product_management1.Show();
            UC_customer_management1.Hide();
            UC_home1.Hide();
            RefreshAllTables();
        }

        private void nvg_home_Click(object sender, EventArgs e)
        {
            UC_home1.Show();
            UC_product_management1.Hide();
            UC_customer_management1.Hide();
            RefreshAllTables();
        }

        private void nvg_customers_Click(object sender, EventArgs e)
        {
            UC_customer_management1.Show();
            UC_product_management1.Hide();
            RefreshAllTables();
        }
    }
}
