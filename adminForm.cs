using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.WinForms;
using LiveCharts.Wpf;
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

namespace storeX
{

    public partial class adminForm : Form
    {

        public adminForm()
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


        //SeriesCollection series = new SeriesCollection();
        //List<string> labels = new List<string>();
        //SqlConnection connection = new SqlConnection("Data Source=LAPTOP-64M2LNRH;Initial Catalog=storeX;Integrated Security=True");

        //private void adminForm_Load(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        SqlConnection conn = new SqlConnection(connection.ConnectionString);
        //        string sql = @"SELECT FORMAT(so.OrderDate, 'MMMM yyyy') AS Month, 
        //                              SUM(sod.QuantitySold) AS TotalSales
        //                       FROM SalesOrderDetails sod
        //                       INNER JOIN SalesOrders so ON sod.OrderID = so.OrderID
        //                       GROUP BY FORMAT(so.OrderDate, 'MMMM yyyy')
        //                       ORDER BY Month";

        //        SqlCommand cmd = new SqlCommand(sql, conn);
        //        conn.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();

        //        ChartValues<int> values = new ChartValues<int>();
        //        while (reader.Read())
        //        {
        //            labels.Add(reader["Month"].ToString());
        //            values.Add(Convert.ToInt32(reader["TotalSales"]));
        //        }

        //        series.Add(new LineSeries
        //        {
        //            Title = "Quantity Sold",
        //            Values = values
        //        });

        //        sales_revenue.Series = series;
        //        sales_revenue.AxisX.Add(new Axis
        //        {
        //            Title = "Month",

        //            Labels = labels,
        //            FontFamily = new System.Windows.Media.FontFamily("Dubai"),
        //            FontSize = 16,


        //        });
        //        sales_revenue.AxisY.Add(new Axis
        //        {
        //            Title = "Total Sales",

        //            LabelFormatter = value => value.ToString("N0"),
        //            FontFamily = new System.Windows.Media.FontFamily("Dubai"),
        //            FontSize = 16,

        //        });
        //    }

        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }

        //}
        private void RefreshAllTables()
        {
            UC_product_management1.RefreshData();
            UC_customer_management1.RefreshData();
        }

        private void nvg_products_Click(object sender, EventArgs e)
        {
            UC_product_management1.Show();
            UC_customer_management1.Hide();
            UC_employee_management1.Hide();
            UC_statistics1.Hide();
            UC_home1.Hide();
            RefreshAllTables();
        }

        private void nvg_home_Click(object sender, EventArgs e)
        {
            adminForm_Load(sender, e);
            RefreshAllTables();
        }

        private void nvg_customers_Click(object sender, EventArgs e)
        {
            UC_customer_management1.Show();
            UC_employee_management1.Hide();
            UC_statistics1.Hide();
            UC_product_management1.Hide();
            UC_home1.Hide();
            RefreshAllTables();
        }

        private void nvg_employees_Click(object sender, EventArgs e)
        {
            UC_employee_management1.Show();
            UC_customer_management1.Hide();
            UC_statistics1.Hide();
            UC_home1.Hide();
            UC_product_management1.Hide();
            RefreshAllTables();
        }

        private void nvg_statistics_Click(object sender, EventArgs e)
        {
            UC_statistics1.Show();
            UC_employee_management1.Hide();
            UC_customer_management1.Hide();
            UC_product_management1.Hide();
            UC_home1.Hide();
        }

    }
}
