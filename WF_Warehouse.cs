using System;
using System.Windows.Forms;

namespace storeX
{
    public partial class WF_Warehouse : Form
    {
        public WF_Warehouse()
        {
            InitializeComponent();
        }

        private void warehouseForm_Load(object sender, EventArgs e)
        {
            RefreshAllTables();
        }

        private void RefreshAllTables()
        {
            UC_product_management1.RefreshData();
        }

    }
}
