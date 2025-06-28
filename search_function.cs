using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace storeX
{
    internal class search_function
    {
        private readonly string _connectionString;

        public search_function(string connectionString)
        {
            _connectionString = connectionString;
        }
        public DataTable SearchProducts(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT * FROM vw_ProductInformations
                    WHERE 
                        LOWER(ProductCode) LIKE @kw OR
                        LOWER(ProductName) LIKE @kw
                ";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    string kw = "%" + keyword.ToLower() + "%";
                    cmd.Parameters.AddWithValue("@kw", kw);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable SearchCustomers(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT * FROM vw_CustomerOrdersDetails
                    WHERE 
                        LOWER(CustomerName) LIKE @kw OR
                        LOWER(PhoneNumber) LIKE @kw OR
                        LOWER(Address) LIKE @kw OR
                        LOWER(OrderID) LIKE @kw OR
                        LOWER(CustomerName) LIKE @kw OR
                        LOWER(ProductName) LIKE @kw
                ";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    string kw = "%" + keyword.ToLower() + "%";
                    cmd.Parameters.AddWithValue("@kw", kw);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable SearchEmployees(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT * FROM vw_EmployeeInformations
                    WHERE 
                        LOWER(EmployeeName) LIKE @kw OR
                        LOWER(Position) LIKE @kw OR
                        LOWER(Role) LIKE @kw
                ";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    string kw = "%" + keyword.ToLower() + "%";
                    cmd.Parameters.AddWithValue("@kw", kw);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }
}

