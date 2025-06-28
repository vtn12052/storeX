using Org.BouncyCastle.Crypto.Generators;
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
using BCrypt.Net; // Ensure you have the BCrypt.Net NuGet package installed

namespace storeX
{
    public partial class newEmployee : Form
    {
        public newEmployee()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection("Data Source=LAPTOP-64M2LNRH;Initial Catalog=storeX;Integrated Security=True");


        private void btn_add_account_Click(object sender, EventArgs e)
        {
            string name = txt_employee_name.Text.Trim();
            string position = txt_position.Text.Trim();
            string role = cbb_role.SelectedItem?.ToString();
            string username = txt_username.Text.Trim();
            string password = txt_password.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(position) ||
                string.IsNullOrEmpty(role) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!checkPass(password))
            {
                MessageBox.Show("Password must be at least 6 characters long and contain uppercase, lowercase, digit, and special character.", "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Database connection
            string connStr = "Data Source=LAPTOP-64M2LNRH;Initial Catalog=storeX;Integrated Security=True";
            using (var conn = new System.Data.SqlClient.SqlConnection(connStr))
            {
                conn.Open();

                // Check if username already exists
                string checkUserSql = "SELECT COUNT(*) FROM UserAccounts WHERE Username = @username";
                using (var checkCmd = new System.Data.SqlClient.SqlCommand(checkUserSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@username", username);
                    int userCount = (int)checkCmd.ExecuteScalar();
                    if (userCount > 0)
                    {
                        MessageBox.Show("Username already exists. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Generate random EmployeeID
                Random rnd = new Random();
                string employeeId = rnd.Next(0, 100000).ToString("D5");
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

                var trans = conn.BeginTransaction();

                try
                {
                    // Insert into Employees table
                    string empSql = "INSERT INTO Employees (EmployeeID, EmployeeName, Position, Role) VALUES (@id, @name, @position, @role)";
                    using (var cmd = new System.Data.SqlClient.SqlCommand(empSql, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@id", employeeId);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@position", position);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.ExecuteNonQuery();
                    }

                    // Insert into UserAccount table
                    string accSql = "INSERT INTO UserAccounts (EmployeeID, Username, PasswordHash) VALUES (@id, @username, @passwordhash)";
                    using (var cmd = new System.Data.SqlClient.SqlCommand(accSql, conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@id", employeeId);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@passwordhash", hashedPassword);
                        cmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                    MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Close the form after successful addition
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Error adding employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool checkPass(string password)
        {
            // Kiểm tra mật khẩu có ít nhất 6 ký tự và các yếu tố cần thiết
            if (password.Length <= 6)
                return false;

            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
            }

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }
    }
}
