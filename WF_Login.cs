using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace storeX
{
    // This form is used for user login
    // It checks the username and password against the database and redirects the user to the appropriate form based on their role
    // If the user is logging in for the first time, it prompts them to reset their password
    // It also handles the "Forgot Password" functionality
    // It uses BCrypt for password hashing and verification
    // currrentUsername = Current logged-in username
    // password = User's password input
    // storedHash = Hashed password stored in the database
    // nextForm = The form to redirect the user to after successful login
    // fgpassForm = Form for resetting the password

    public partial class WF_Login : Form
    {
        public WF_Login()
        {
            InitializeComponent();
        }

        string connectionString = "Data Source=LAPTOP-64M2LNRH;Initial Catalog=storeX;Integrated Security=True";

        public bool FirstLogin { get; private set; }

        private void loginForm_Load(object sender, EventArgs e)
        {
            txt_password.PasswordChar = '•';
            this.AcceptButton = btn_loggin;
        }

        public static string CurrentUsername { get; private set; } // Static property to hold the current username
        private void btn_loggin_Click(object sender, EventArgs e) // Event handler for the login button
        {
            string currentUsername = txt_username.Text.Trim();
            string password = txt_password.Text.Trim();


            if (string.IsNullOrEmpty(currentUsername) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string accQuery = "SELECT PasswordHash, EmployeeID FROM UserAccounts WHERE Username = @username";
                    using (SqlCommand accCmd = new SqlCommand(accQuery, conn))
                    {
                        accCmd.Parameters.AddWithValue("@username", currentUsername);
                        using (SqlDataReader reader = accCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedHash = reader["PasswordHash"].ToString();
                                int emID = Convert.ToInt32(reader["EmployeeID"]);
                                if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                                {
                                    reader.Close();
                                    string roleQuery = "SELECT Role FROM Employees WHERE EmployeeID = @emid";
                                    using (SqlCommand roleCmd = new SqlCommand(roleQuery, conn))
                                    {
                                        roleCmd.Parameters.AddWithValue("@emid", emID);
                                        object roleObj = roleCmd.ExecuteScalar();
                                        if (roleObj != null)
                                        {
                                            string role = roleObj.ToString();
                                            MessageBox.Show($"Loggin successful with: {role}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            check_if_first_login(currentUsername);
                                            WF_Login.CurrentUsername = txt_username.Text.Trim();

                                            Form nextForm = null;
                                            switch (role)
                                            {
                                                case "Admin":
                                                    nextForm = new WF_Admin();
                                                    break;
                                                case "Sales Staff":
                                                    nextForm = new saleForm();
                                                    break;
                                                case "Warehouse Staff":
                                                    nextForm = new WF_Warehouse();
                                                    break;
                                                default:
                                                    MessageBox.Show("Unknown role.");
                                                    return;
                                            }

                                            // Subscribe to FormClosed event before showing
                                            nextForm.FormClosed += (s, args) =>
                                            {
                                                this.Show();
                                                txt_password.Clear();
                                            };

                                            this.Hide();
                                            nextForm.Show();
                                        }
                                        else
                                        {
                                            MessageBox.Show("Can not find this user role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Incorrect username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Incorrect username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void link_forgotpass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) // Event handler for the "Forgot Password" link
        {
            WF_ResetPass fgpassForm = new WF_ResetPass();
            fgpassForm.Show();
        }
        private void check_if_first_login(string currentUsername) // Method to check if the user is logging in for the first time
        {
            while (true)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT IsFirstLogin FROM UserAccounts WHERE Username = @username";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@username", currentUsername);
                            object isFirstLoginObj = cmd.ExecuteScalar();
                            if (isFirstLoginObj != null && Convert.ToBoolean(isFirstLoginObj))
                            {
                                MessageBox.Show($"Account '{currentUsername}' need to reset password at first login!", "Reset Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                WF_ResetPass fgForm = new WF_ResetPass();
                                fgForm.ShowDialog();
                                // After closing the reset form, re-check IsFirstLogin
                                continue;
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }
                }
            }
        }


        private void btn_exit_Click(object sender, EventArgs e) // Event handler for the exit button
        {
            Application.Exit();
        }

        private async void chk_show_pass_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_showpass.Checked)
            {
                txt_password.PasswordChar = '\0'; // Show password
                await Task.Delay(2000);
                cb_showpass.Checked = false; // Uncheck after 2 seconds
            }
            else
            {
                txt_password.PasswordChar = '•'; // Hide password
            }
        }

        private void link_register_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            WF_NewEmployee newEmployee = new WF_NewEmployee();
            newEmployee.Show();
        }
    }
}
