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
            this.panel1 = new System.Windows.Forms.Panel();
            this.case_select = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Dubai", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(172, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 48);
            this.label1.TabIndex = 9;
            this.label1.Text = "Sales Revenue:";
            // 
            // sales_revenue
            // 
            this.sales_revenue.BackColor = System.Drawing.Color.Lavender;
            this.sales_revenue.Location = new System.Drawing.Point(180, 161);
            this.sales_revenue.Name = "sales_revenue";
            this.sales_revenue.Size = new System.Drawing.Size(698, 440);
            this.sales_revenue.TabIndex = 10;
            this.sales_revenue.Text = "cartesianChart1";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Location = new System.Drawing.Point(172, 150);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(715, 460);
            this.panel1.TabIndex = 11;
            // 
            // case_select
            // 
            this.case_select.Font = new System.Drawing.Font("Dubai Medium", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.case_select.FormattingEnabled = true;
            this.case_select.Items.AddRange(new object[] {
            "Weekly",
            "Monthly",
            "Yearly"});
            this.case_select.Location = new System.Drawing.Point(733, 87);
            this.case_select.Name = "case_select";
            this.case_select.Size = new System.Drawing.Size(154, 38);
            this.case_select.TabIndex = 12;
            this.case_select.SelectedIndexChanged += new System.EventHandler(this.case_select_SelectedIndexChanged);
            // 
            // UC_statistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.case_select);
            this.Controls.Add(this.sales_revenue);
            this.Controls.Add(this.panel1);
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
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox case_select;
    }
}
