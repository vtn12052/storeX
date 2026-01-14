namespace storeX
{
    partial class WF_Admin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WF_Admin));
            this.panel_left = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.nvg_statistics = new System.Windows.Forms.Button();
            this.nvg_customers = new System.Windows.Forms.Button();
            this.nvg_employees = new System.Windows.Forms.Button();
            this.nvg_products = new System.Windows.Forms.Button();
            this.nvg_home = new System.Windows.Forms.Button();
            this.side_panel = new System.Windows.Forms.Panel();
            this.UC_product_management1 = new storeX.UC_ProductManagement();
            this.UC_home1 = new storeX.UC_Home();
            this.UC_statistics1 = new storeX.UC_statistics();
            this.UC_customer_management1 = new storeX.UC_CustomerManagement();
            this.UC_employee_management1 = new storeX.UC_EmployeeManagement();
            this.panel_left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_left
            // 
            this.panel_left.BackColor = System.Drawing.Color.Crimson;
            this.panel_left.Controls.Add(this.side_panel);
            this.panel_left.Controls.Add(this.pictureBox1);
            this.panel_left.Controls.Add(this.nvg_statistics);
            this.panel_left.Controls.Add(this.nvg_customers);
            this.panel_left.Controls.Add(this.nvg_employees);
            this.panel_left.Controls.Add(this.nvg_products);
            this.panel_left.Controls.Add(this.nvg_home);
            this.panel_left.Location = new System.Drawing.Point(-8, 0);
            this.panel_left.Name = "panel_left";
            this.panel_left.Size = new System.Drawing.Size(230, 710);
            this.panel_left.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(60, 111);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(112, 95);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // nvg_statistics
            // 
            this.nvg_statistics.FlatAppearance.BorderSize = 0;
            this.nvg_statistics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nvg_statistics.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nvg_statistics.ForeColor = System.Drawing.Color.White;
            this.nvg_statistics.Location = new System.Drawing.Point(6, 500);
            this.nvg_statistics.Name = "nvg_statistics";
            this.nvg_statistics.Size = new System.Drawing.Size(224, 66);
            this.nvg_statistics.TabIndex = 4;
            this.nvg_statistics.Text = "STATISTIC";
            this.nvg_statistics.UseVisualStyleBackColor = true;
            this.nvg_statistics.Click += new System.EventHandler(this.nvg_statistics_Click);
            // 
            // nvg_customers
            // 
            this.nvg_customers.FlatAppearance.BorderSize = 0;
            this.nvg_customers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nvg_customers.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nvg_customers.ForeColor = System.Drawing.Color.White;
            this.nvg_customers.Location = new System.Drawing.Point(6, 434);
            this.nvg_customers.Name = "nvg_customers";
            this.nvg_customers.Size = new System.Drawing.Size(224, 66);
            this.nvg_customers.TabIndex = 3;
            this.nvg_customers.Text = "CUSTOMER";
            this.nvg_customers.UseVisualStyleBackColor = true;
            this.nvg_customers.Click += new System.EventHandler(this.nvg_customers_Click);
            // 
            // nvg_employees
            // 
            this.nvg_employees.FlatAppearance.BorderSize = 0;
            this.nvg_employees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nvg_employees.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nvg_employees.ForeColor = System.Drawing.Color.White;
            this.nvg_employees.Location = new System.Drawing.Point(6, 368);
            this.nvg_employees.Name = "nvg_employees";
            this.nvg_employees.Size = new System.Drawing.Size(224, 66);
            this.nvg_employees.TabIndex = 2;
            this.nvg_employees.Text = "EMPLOYEE";
            this.nvg_employees.UseVisualStyleBackColor = true;
            this.nvg_employees.Click += new System.EventHandler(this.nvg_employees_Click);
            // 
            // nvg_products
            // 
            this.nvg_products.FlatAppearance.BorderSize = 0;
            this.nvg_products.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nvg_products.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nvg_products.ForeColor = System.Drawing.Color.White;
            this.nvg_products.Location = new System.Drawing.Point(6, 302);
            this.nvg_products.Name = "nvg_products";
            this.nvg_products.Size = new System.Drawing.Size(224, 66);
            this.nvg_products.TabIndex = 1;
            this.nvg_products.Text = "PRODUCT";
            this.nvg_products.UseVisualStyleBackColor = true;
            this.nvg_products.Click += new System.EventHandler(this.nvg_products_Click);
            // 
            // nvg_home
            // 
            this.nvg_home.FlatAppearance.BorderSize = 0;
            this.nvg_home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nvg_home.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nvg_home.ForeColor = System.Drawing.Color.White;
            this.nvg_home.Location = new System.Drawing.Point(6, 236);
            this.nvg_home.Name = "nvg_home";
            this.nvg_home.Size = new System.Drawing.Size(224, 66);
            this.nvg_home.TabIndex = 0;
            this.nvg_home.Text = "HOME";
            this.nvg_home.UseVisualStyleBackColor = true;
            this.nvg_home.Click += new System.EventHandler(this.nvg_home_Click);
            // 
            // side_panel
            // 
            this.side_panel.BackColor = System.Drawing.Color.White;
            this.side_panel.Location = new System.Drawing.Point(6, 236);
            this.side_panel.Name = "side_panel";
            this.side_panel.Size = new System.Drawing.Size(16, 66);
            this.side_panel.TabIndex = 6;
            // 
            // UC_product_management1
            // 
            this.UC_product_management1.BackColor = System.Drawing.Color.White;
            this.UC_product_management1.Location = new System.Drawing.Point(218, -2);
            this.UC_product_management1.Name = "UC_product_management1";
            this.UC_product_management1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.UC_product_management1.Size = new System.Drawing.Size(1077, 710);
            this.UC_product_management1.TabIndex = 6;
            // 
            // UC_home1
            // 
            this.UC_home1.Location = new System.Drawing.Point(218, -2);
            this.UC_home1.Name = "UC_home1";
            this.UC_home1.Size = new System.Drawing.Size(1107, 728);
            this.UC_home1.TabIndex = 3;
            // 
            // UC_statistics1
            // 
            this.UC_statistics1.Location = new System.Drawing.Point(218, -2);
            this.UC_statistics1.Name = "UC_statistics1";
            this.UC_statistics1.Size = new System.Drawing.Size(1077, 710);
            this.UC_statistics1.TabIndex = 7;
            // 
            // UC_customer_management1
            // 
            this.UC_customer_management1.Location = new System.Drawing.Point(218, -2);
            this.UC_customer_management1.Name = "UC_customer_management1";
            this.UC_customer_management1.Size = new System.Drawing.Size(1077, 710);
            this.UC_customer_management1.TabIndex = 5;
            // 
            // UC_employee_management1
            // 
            this.UC_employee_management1.Location = new System.Drawing.Point(218, -2);
            this.UC_employee_management1.Name = "UC_employee_management1";
            this.UC_employee_management1.Size = new System.Drawing.Size(1077, 710);
            this.UC_employee_management1.TabIndex = 4;
            // 
            // WF_Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1294, 702);
            this.Controls.Add(this.panel_left);
            this.Controls.Add(this.UC_product_management1);
            this.Controls.Add(this.UC_home1);
            this.Controls.Add(this.UC_statistics1);
            this.Controls.Add(this.UC_customer_management1);
            this.Controls.Add(this.UC_employee_management1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1312, 749);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1312, 749);
            this.Name = "WF_Admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GDE Store";
            this.Load += new System.EventHandler(this.adminForm_Load);
            this.panel_left.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel_left;
        private System.Windows.Forms.Button nvg_home;
        private System.Windows.Forms.Button nvg_products;
        private System.Windows.Forms.Button nvg_statistics;
        private System.Windows.Forms.Button nvg_customers;
        private System.Windows.Forms.Button nvg_employees;
        private UC_Home UC_home1;
        private UC_EmployeeManagement UC_employee_management1;
        private UC_CustomerManagement UC_customer_management1;
        private UC_ProductManagement UC_product_management1;
        private UC_statistics UC_statistics1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel side_panel;
    }
}

