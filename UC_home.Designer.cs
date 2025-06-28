namespace storeX
{
    partial class UC_home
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
            this.components = new System.ComponentModel.Container();
            this.salesOrderDetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.storeXDataSet = new storeX.storeXDataSet();
            this.salesOrderDetailsTableAdapter = new storeX.storeXDataSetTableAdapters.SalesOrderDetailsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.salesOrderDetailsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.storeXDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // salesOrderDetailsBindingSource
            // 
            this.salesOrderDetailsBindingSource.DataMember = "SalesOrderDetails";
            this.salesOrderDetailsBindingSource.DataSource = this.storeXDataSet;
            // 
            // storeXDataSet
            // 
            this.storeXDataSet.DataSetName = "storeXDataSet";
            this.storeXDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // salesOrderDetailsTableAdapter
            // 
            this.salesOrderDetailsTableAdapter.ClearBeforeFill = true;
            // 
            // UC_home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "UC_home";
            this.Size = new System.Drawing.Size(1077, 710);
            ((System.ComponentModel.ISupportInitialize)(this.salesOrderDetailsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.storeXDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource salesOrderDetailsBindingSource;
        private storeXDataSet storeXDataSet;
        private storeXDataSetTableAdapters.SalesOrderDetailsTableAdapter salesOrderDetailsTableAdapter;
    }
}
