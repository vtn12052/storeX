using System;
using System.Windows.Forms;

namespace storeX
{

    public partial class WF_Admin : Form
    {

        public WF_Admin()
        {
            InitializeComponent();
        }
        private void adminForm_Load(object sender, EventArgs e)
        {

            RefreshAllTables();
            UC_customer_management1.Hide();
            UC_employee_management1.Hide();
            UC_statistics1.Hide();
            UC_product_management1.Hide();
            UC_home1.Show();
        }


        // Add this method to move the side_panel to the clicked button's location
        private void MoveSidePanel(Control button)
        {
            side_panel.Top = button.Top;
            side_panel.Height = button.Height;
        }

        // Update each navigation button click handler to call MoveSidePanel

        private void nvg_products_Click(object sender, EventArgs e)
        {
            MoveSidePanel((Control)sender);
            UC_product_management1.Show();
            UC_customer_management1.Hide();
            UC_employee_management1.Hide();
            UC_statistics1.Hide();
            UC_home1.Hide();
            RefreshAllTables();
        }

        private void nvg_home_Click(object sender, EventArgs e)
        {
            MoveSidePanel((Control)sender);
            adminForm_Load(sender, e);
            RefreshAllTables();
        }

        private void nvg_customers_Click(object sender, EventArgs e)
        {
            MoveSidePanel((Control)sender);
            UC_customer_management1.Show();
            UC_employee_management1.Hide();
            UC_statistics1.Hide();
            UC_product_management1.Hide();
            UC_home1.Hide();
            RefreshAllTables();
        }

        private void nvg_employees_Click(object sender, EventArgs e)
        {
            MoveSidePanel((Control)sender);
            UC_employee_management1.Show();
            UC_customer_management1.Hide();
            UC_statistics1.Hide();
            UC_home1.Hide();
            UC_product_management1.Hide();
            RefreshAllTables();
        }

        private void nvg_statistics_Click(object sender, EventArgs e)
        {
            MoveSidePanel((Control)sender);
            UC_statistics1.Show();
            UC_employee_management1.Hide();
            UC_customer_management1.Hide();
            UC_product_management1.Hide();
            UC_home1.Hide();
        }
        private void RefreshAllTables()
        {
            UC_product_management1.RefreshData();
            UC_customer_management1.RefreshData();
            UC_statistics1.RefreshChart("Monthly");
        }
    }
}
