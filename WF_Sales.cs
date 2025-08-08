using System;
using System.Windows.Forms;

namespace storeX
{
    public partial class saleForm : Form
    {
        public saleForm()
        {
            InitializeComponent();
        }

        private void MoveSidePanel(Control button)
        {
            side_panel.Top = button.Top;
            side_panel.Height = button.Height;
        }

        private void saleForm_Load(object sender, EventArgs e)
        {
            RefreshAllTables();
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
            MoveSidePanel((Control)sender);
            RefreshAllTables();
        }

        private void nvg_customers_Click(object sender, EventArgs e)
        {
            MoveSidePanel((Control)sender);
            UC_customer_management1.Show();
            UC_product_management1.Hide();
            RefreshAllTables();
        }
    }
}
