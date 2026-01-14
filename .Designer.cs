namespace storeX
{
    partial class saleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(saleForm));
            this.UC_product_management1 = new storeX.UC_ProductManagement();
            this.UC_customer_management1 = new storeX.UC_CustomerManagement();
            this.panel_left = new System.Windows.Forms.Panel();
            this.side_panel = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.nvg_customers = new System.Windows.Forms.Button();
            this.nvg_products = new System.Windows.Forms.Button();
            this.panel_left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // UC_product_management1
            // 
            this.UC_product_management1.BackColor = System.Drawing.Color.White;
            this.UC_product_management1.Location = new System.Drawing.Point(222, 0);
            this.UC_product_management1.Name = "UC_product_management1";
            this.UC_product_management1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.UC_product_management1.Size = new System.Drawing.Size(1077, 710);
            this.UC_product_management1.TabIndex = 4;
            // 
            // UC_customer_management1
            // 
            this.UC_customer_management1.Location = new System.Drawing.Point(222, 0);
            this.UC_customer_management1.Name = "UC_customer_management1";
            this.UC_customer_management1.Size = new System.Drawing.Size(1077, 710);
            this.UC_customer_management1.TabIndex = 5;
            // 
            // panel_left
            // 
            this.panel_left.BackColor = System.Drawing.Color.Crimson;
            this.panel_left.Controls.Add(this.side_panel);
            this.panel_left.Controls.Add(this.pictureBox1);
            this.panel_left.Controls.Add(this.nvg_customers);
            this.panel_left.Controls.Add(this.nvg_products);
            this.panel_left.Location = new System.Drawing.Point(-8, 0);
            this.panel_left.Name = "panel_left";
            this.panel_left.Size = new System.Drawing.Size(230, 710);
            this.panel_left.TabIndex = 6;
            // 
            // side_panel
            // 
            this.side_panel.BackColor = System.Drawing.Color.White;
            this.side_panel.Location = new System.Drawing.Point(6, 302);
            this.side_panel.Name = "side_panel";
            this.side_panel.Size = new System.Drawing.Size(16, 66);
            this.side_panel.TabIndex = 6;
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
            // nvg_customers
            // 
            this.nvg_customers.FlatAppearance.BorderSize = 0;
            this.nvg_customers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nvg_customers.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nvg_customers.ForeColor = System.Drawing.Color.White;
            this.nvg_customers.Location = new System.Drawing.Point(6, 368);
            this.nvg_customers.Name = "nvg_customers";
            this.nvg_customers.Size = new System.Drawing.Size(224, 66);
            this.nvg_customers.TabIndex = 3;
            this.nvg_customers.Text = "CUSTOMER";
            this.nvg_customers.UseVisualStyleBackColor = true;
            this.nvg_customers.Click += new System.EventHandler(this.nvg_customers_Click);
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
            // saleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1294, 702);
            this.Controls.Add(this.panel_left);
            this.Controls.Add(this.UC_product_management1);
            this.Controls.Add(this.UC_customer_management1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "saleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GDE Store";
            this.Load += new System.EventHandler(this.saleForm_Load);
            this.panel_left.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private UC_ProductManagement UC_product_management1;
        private UC_CustomerManagement UC_customer_management1;
        private System.Windows.Forms.Panel panel_left;
        private System.Windows.Forms.Panel side_panel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button nvg_customers;
        private System.Windows.Forms.Button nvg_products;
    }
}