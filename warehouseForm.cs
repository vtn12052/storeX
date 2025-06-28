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
    public partial class warehouseForm : Form
    {
        public warehouseForm()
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
