using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace storeX
{
    public partial class UC_statistics : UserControl
    {
        public UC_statistics()
        {
            InitializeComponent();
        }

        SeriesCollection series = new SeriesCollection();
        List<string> labels = new List<string>();
        SqlConnection connection = new SqlConnection("Data Source=LAPTOP-64M2LNRH;Initial Catalog=storeX;Integrated Security=True");

        private void case_select_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshChart(case_select.SelectedItem.ToString());
        }
        // Add this method to the UC_statistics class
        public void RefreshChart(string timeRange)
        {
            try
            {
                // Clear chart
                series.Clear();
                labels.Clear();
                sales_revenue.Series.Clear();
                sales_revenue.AxisX.Clear();
                sales_revenue.AxisY.Clear();

                string groupByClause = "";
                switch (timeRange)
                {
                    case "Weekly":
                        groupByClause = "DATEPART(ISO_WEEK, so.OrderDate), YEAR(so.OrderDate)";
                        break;
                    case "Monthly":
                        groupByClause = "FORMAT(so.OrderDate, 'MMMM yyyy')";
                        break;
                    case "Yearly":
                        groupByClause = "YEAR(so.OrderDate)";
                        break;
                }

                string labelSelector = timeRange == "Monthly"
                    ? "FORMAT(so.OrderDate, 'MMMM yyyy')"
                    : timeRange == "Yearly"
                      ? "YEAR(so.OrderDate)"
                      : "CONCAT('Week ', DATEPART(ISO_WEEK, so.OrderDate), ' - ', YEAR(so.OrderDate))";

                string sql = $@"
            SELECT {labelSelector} AS TimeLabel, 
                   SUM(sod.QuantitySold) AS TotalSales
            FROM SalesOrderDetails sod
            INNER JOIN SalesOrders so ON sod.OrderID = so.OrderID
            GROUP BY {groupByClause}
            ORDER BY MIN(so.OrderDate)";

                SqlConnection conn = new SqlConnection(connection.ConnectionString);
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                ChartValues<int> values = new ChartValues<int>();
                while (reader.Read())
                {
                    labels.Add(reader["TimeLabel"].ToString());
                    values.Add(Convert.ToInt32(reader["TotalSales"]));
                }
                conn.Close();

                series.Add(new LineSeries
                {
                    Title = "Quantity Sold",
                    Values = values
                });

                sales_revenue.Series = series;
                sales_revenue.AxisX.Add(new Axis
                {
                    Title = timeRange,
                    Labels = labels,
                    FontFamily = new System.Windows.Media.FontFamily("Dubai"),
                    FontSize = 16,
                });
                sales_revenue.AxisY.Add(new Axis
                {
                    Title = "Total Sales",
                    LabelFormatter = value => value.ToString("N0"),
                    FontFamily = new System.Windows.Media.FontFamily("Dubai"),
                    FontSize = 16,
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void UC_statistics_Load(object sender, EventArgs e)
        {
            case_select.SelectedIndex = 1;
            RefreshChart("Monthly");
        }
    }

}



