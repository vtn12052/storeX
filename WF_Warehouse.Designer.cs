namespace storeX
{
    partial class WF_Warehouse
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WF_Warehouse));
            this.UC_product_management1 = new storeX.UC_ProductManagement();
            this.SuspendLayout();
            // 
            // UC_product_management1
            // 
            this.UC_product_management1.BackColor = System.Drawing.Color.White;
            this.UC_product_management1.Location = new System.Drawing.Point(0, 0);
            this.UC_product_management1.Name = "UC_product_management1";
            this.UC_product_management1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.UC_product_management1.Size = new System.Drawing.Size(1077, 710);
            this.UC_product_management1.TabIndex = 5;
            // 
            // WF_Warehouse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1073, 709);
            this.Controls.Add(this.UC_product_management1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "WF_Warehouse";
            this.Text = "GDE Store";
            this.Load += new System.EventHandler(this.warehouseForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private UC_ProductManagement UC_product_management1;
    }
}