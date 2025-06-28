namespace storeX
{
    partial class warehouseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(warehouseForm));
            this.panel_left = new System.Windows.Forms.Panel();
            this.nvg_products = new System.Windows.Forms.Button();
            this.UC_product_management1 = new storeX.UC_product_management();
            this.panel_left.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_left
            // 
            this.panel_left.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel_left.Controls.Add(this.nvg_products);
            this.panel_left.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_left.Location = new System.Drawing.Point(0, 0);
            this.panel_left.Name = "panel_left";
            this.panel_left.Size = new System.Drawing.Size(230, 709);
            this.panel_left.TabIndex = 4;
            // 
            // nvg_products
            // 
            this.nvg_products.FlatAppearance.BorderSize = 0;
            this.nvg_products.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nvg_products.Font = new System.Drawing.Font("Impact", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nvg_products.ForeColor = System.Drawing.Color.White;
            this.nvg_products.Location = new System.Drawing.Point(3, 294);
            this.nvg_products.Name = "nvg_products";
            this.nvg_products.Size = new System.Drawing.Size(224, 60);
            this.nvg_products.TabIndex = 1;
            this.nvg_products.Text = "PRODUCTS";
            this.nvg_products.UseVisualStyleBackColor = true;
            // 
            // UC_product_management1
            // 
            this.UC_product_management1.BackColor = System.Drawing.Color.White;
            this.UC_product_management1.Location = new System.Drawing.Point(203, 0);
            this.UC_product_management1.Name = "UC_product_management1";
            this.UC_product_management1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.UC_product_management1.Size = new System.Drawing.Size(1077, 710);
            this.UC_product_management1.TabIndex = 5;
            // 
            // warehouseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1258, 709);
            this.Controls.Add(this.panel_left);
            this.Controls.Add(this.UC_product_management1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "warehouseForm";
            this.Text = "Warehouse Staff";
            this.Load += new System.EventHandler(this.warehouseForm_Load);
            this.panel_left.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_left;
        private System.Windows.Forms.Button nvg_products;
        private UC_product_management UC_product_management1;
    }
}