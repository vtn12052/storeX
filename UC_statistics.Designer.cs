namespace storeX
{
    partial class UC_statistics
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.sales_revenue = new LiveCharts.WinForms.CartesianChart();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Dubai Medium", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(352, 549);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(415, 55);
            this.label1.TabIndex = 9;
            this.label1.Text = "Sales Revenue Each Month";
            // 
            // sales_revenue
            // 
            this.sales_revenue.Location = new System.Drawing.Point(259, 117);
            this.sales_revenue.Name = "sales_revenue";
            this.sales_revenue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.sales_revenue.Size = new System.Drawing.Size(592, 369);
            this.sales_revenue.TabIndex = 10;
            this.sales_revenue.Text = "cartesianChart1";
            // 
            // UC_statistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.sales_revenue);
            this.Controls.Add(this.label1);
            this.Name = "UC_statistics";
            this.Size = new System.Drawing.Size(1077, 710);
            this.Load += new System.EventHandler(this.UC_statistics_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private LiveCharts.WinForms.CartesianChart sales_revenue;
    }
}
