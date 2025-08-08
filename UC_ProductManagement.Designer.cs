namespace storeX
{
    partial class UC_ProductManagement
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txt_product_name = new System.Windows.Forms.TextBox();
            this.lb_name = new System.Windows.Forms.Label();
            this.lb_code = new System.Windows.Forms.Label();
            this.txt_cost_price = new System.Windows.Forms.TextBox();
            this.lb_price = new System.Windows.Forms.Label();
            this.txt_sell_price = new System.Windows.Forms.TextBox();
            this.lb_qty = new System.Windows.Forms.Label();
            this.txt_import_qty = new System.Windows.Forms.TextBox();
            this.product_data = new System.Windows.Forms.DataGridView();
            this.productCodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.inventoryQuantityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.costPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sellingPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imageDataDataGridViewImageColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.importDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityImportedDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vwProductInformationsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.storeXDataView = new storeX.storeXDataView();
            this.btn_update_product = new System.Windows.Forms.Button();
            this.btn_delete_product = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_date = new System.Windows.Forms.DateTimePicker();
            this.txt_search_product = new System.Windows.Forms.TextBox();
            this.btn_search_product = new System.Windows.Forms.Button();
            this.cbb_filter_product = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.vw_ProductInformationsTableAdapter = new storeX.storeXDataViewTableAdapters.vw_ProductInformationsTableAdapter();
            this.btn_add_product = new System.Windows.Forms.Button();
            this.pic_product_img = new System.Windows.Forms.PictureBox();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_upload_img = new System.Windows.Forms.Button();
            this.btn_save_changes = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.product_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwProductInformationsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.storeXDataView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_product_img)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_product_name
            // 
            this.txt_product_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_product_name.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_product_name.Location = new System.Drawing.Point(43, 81);
            this.txt_product_name.Name = "txt_product_name";
            this.txt_product_name.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txt_product_name.Size = new System.Drawing.Size(144, 33);
            this.txt_product_name.TabIndex = 1;
            // 
            // lb_name
            // 
            this.lb_name.AutoSize = true;
            this.lb_name.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_name.ForeColor = System.Drawing.Color.Black;
            this.lb_name.Location = new System.Drawing.Point(40, 56);
            this.lb_name.Name = "lb_name";
            this.lb_name.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lb_name.Size = new System.Drawing.Size(115, 20);
            this.lb_name.TabIndex = 3;
            this.lb_name.Text = "Product Name:";
            // 
            // lb_code
            // 
            this.lb_code.AutoSize = true;
            this.lb_code.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_code.ForeColor = System.Drawing.Color.Black;
            this.lb_code.Location = new System.Drawing.Point(243, 56);
            this.lb_code.Name = "lb_code";
            this.lb_code.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lb_code.Size = new System.Drawing.Size(84, 20);
            this.lb_code.TabIndex = 5;
            this.lb_code.Text = "Cost Price:";
            // 
            // txt_cost_price
            // 
            this.txt_cost_price.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_cost_price.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cost_price.Location = new System.Drawing.Point(246, 81);
            this.txt_cost_price.Name = "txt_cost_price";
            this.txt_cost_price.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txt_cost_price.Size = new System.Drawing.Size(102, 33);
            this.txt_cost_price.TabIndex = 4;
            // 
            // lb_price
            // 
            this.lb_price.AutoSize = true;
            this.lb_price.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_price.ForeColor = System.Drawing.Color.Black;
            this.lb_price.Location = new System.Drawing.Point(392, 56);
            this.lb_price.Name = "lb_price";
            this.lb_price.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lb_price.Size = new System.Drawing.Size(76, 20);
            this.lb_price.TabIndex = 7;
            this.lb_price.Text = "Sell Price:";
            // 
            // txt_sell_price
            // 
            this.txt_sell_price.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_sell_price.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_sell_price.Location = new System.Drawing.Point(395, 81);
            this.txt_sell_price.Name = "txt_sell_price";
            this.txt_sell_price.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txt_sell_price.Size = new System.Drawing.Size(102, 33);
            this.txt_sell_price.TabIndex = 6;
            // 
            // lb_qty
            // 
            this.lb_qty.AutoSize = true;
            this.lb_qty.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_qty.ForeColor = System.Drawing.Color.Black;
            this.lb_qty.Location = new System.Drawing.Point(543, 56);
            this.lb_qty.Name = "lb_qty";
            this.lb_qty.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lb_qty.Size = new System.Drawing.Size(75, 20);
            this.lb_qty.TabIndex = 9;
            this.lb_qty.Text = "Quantity:";
            // 
            // txt_import_qty
            // 
            this.txt_import_qty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_import_qty.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_import_qty.Location = new System.Drawing.Point(546, 81);
            this.txt_import_qty.Name = "txt_import_qty";
            this.txt_import_qty.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txt_import_qty.Size = new System.Drawing.Size(64, 33);
            this.txt_import_qty.TabIndex = 8;
            // 
            // product_data
            // 
            this.product_data.AllowUserToAddRows = false;
            this.product_data.AllowUserToOrderColumns = true;
            this.product_data.AllowUserToResizeColumns = false;
            this.product_data.AllowUserToResizeRows = false;
            this.product_data.AutoGenerateColumns = false;
            this.product_data.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.product_data.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.product_data.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.product_data.ColumnHeadersHeight = 40;
            this.product_data.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.productCodeDataGridViewTextBoxColumn,
            this.productNameDataGridViewTextBoxColumn,
            this.inventoryQuantityDataGridViewTextBoxColumn,
            this.costPriceDataGridViewTextBoxColumn,
            this.sellingPriceDataGridViewTextBoxColumn,
            this.imageDataDataGridViewImageColumn,
            this.importDateDataGridViewTextBoxColumn,
            this.quantityImportedDataGridViewTextBoxColumn});
            this.product_data.DataSource = this.vwProductInformationsBindingSource;
            this.product_data.Location = new System.Drawing.Point(44, 225);
            this.product_data.MultiSelect = false;
            this.product_data.Name = "product_data";
            this.product_data.RightToLeft = System.Windows.Forms.RightToLeft.No;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.product_data.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.product_data.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.product_data.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.product_data.RowTemplate.Height = 24;
            this.product_data.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.product_data.Size = new System.Drawing.Size(703, 349);
            this.product_data.TabIndex = 12;
            this.product_data.Click += new System.EventHandler(this.product_data_Click);
            // 
            // productCodeDataGridViewTextBoxColumn
            // 
            this.productCodeDataGridViewTextBoxColumn.DataPropertyName = "ProductCode";
            this.productCodeDataGridViewTextBoxColumn.HeaderText = "Product Code";
            this.productCodeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.productCodeDataGridViewTextBoxColumn.Name = "productCodeDataGridViewTextBoxColumn";
            this.productCodeDataGridViewTextBoxColumn.Width = 128;
            // 
            // productNameDataGridViewTextBoxColumn
            // 
            this.productNameDataGridViewTextBoxColumn.DataPropertyName = "ProductName";
            this.productNameDataGridViewTextBoxColumn.HeaderText = "Product Name";
            this.productNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.productNameDataGridViewTextBoxColumn.Name = "productNameDataGridViewTextBoxColumn";
            this.productNameDataGridViewTextBoxColumn.Width = 133;
            // 
            // inventoryQuantityDataGridViewTextBoxColumn
            // 
            this.inventoryQuantityDataGridViewTextBoxColumn.DataPropertyName = "InventoryQuantity";
            this.inventoryQuantityDataGridViewTextBoxColumn.HeaderText = "Inventory";
            this.inventoryQuantityDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.inventoryQuantityDataGridViewTextBoxColumn.Name = "inventoryQuantityDataGridViewTextBoxColumn";
            this.inventoryQuantityDataGridViewTextBoxColumn.Width = 102;
            // 
            // costPriceDataGridViewTextBoxColumn
            // 
            this.costPriceDataGridViewTextBoxColumn.DataPropertyName = "CostPrice";
            this.costPriceDataGridViewTextBoxColumn.HeaderText = "Cost";
            this.costPriceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.costPriceDataGridViewTextBoxColumn.Name = "costPriceDataGridViewTextBoxColumn";
            this.costPriceDataGridViewTextBoxColumn.Width = 71;
            // 
            // sellingPriceDataGridViewTextBoxColumn
            // 
            this.sellingPriceDataGridViewTextBoxColumn.DataPropertyName = "SellingPrice";
            this.sellingPriceDataGridViewTextBoxColumn.HeaderText = "Selling Price";
            this.sellingPriceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sellingPriceDataGridViewTextBoxColumn.Name = "sellingPriceDataGridViewTextBoxColumn";
            this.sellingPriceDataGridViewTextBoxColumn.Width = 120;
            // 
            // imageDataDataGridViewImageColumn
            // 
            this.imageDataDataGridViewImageColumn.DataPropertyName = "ImageData";
            this.imageDataDataGridViewImageColumn.HeaderText = "Product Image";
            this.imageDataDataGridViewImageColumn.MinimumWidth = 6;
            this.imageDataDataGridViewImageColumn.Name = "imageDataDataGridViewImageColumn";
            this.imageDataDataGridViewImageColumn.Width = 111;
            // 
            // importDateDataGridViewTextBoxColumn
            // 
            this.importDateDataGridViewTextBoxColumn.DataPropertyName = "ImportDate";
            this.importDateDataGridViewTextBoxColumn.HeaderText = "Import Date";
            this.importDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.importDateDataGridViewTextBoxColumn.Name = "importDateDataGridViewTextBoxColumn";
            this.importDateDataGridViewTextBoxColumn.Width = 118;
            // 
            // quantityImportedDataGridViewTextBoxColumn
            // 
            this.quantityImportedDataGridViewTextBoxColumn.DataPropertyName = "QuantityImported";
            this.quantityImportedDataGridViewTextBoxColumn.HeaderText = "Quantity Imported";
            this.quantityImportedDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.quantityImportedDataGridViewTextBoxColumn.Name = "quantityImportedDataGridViewTextBoxColumn";
            this.quantityImportedDataGridViewTextBoxColumn.Width = 160;
            // 
            // vwProductInformationsBindingSource
            // 
            this.vwProductInformationsBindingSource.DataMember = "vw_ProductInformations";
            this.vwProductInformationsBindingSource.DataSource = this.storeXDataView;
            // 
            // storeXDataView
            // 
            this.storeXDataView.DataSetName = "storeXDataView";
            this.storeXDataView.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btn_update_product
            // 
            this.btn_update_product.Location = new System.Drawing.Point(200, 592);
            this.btn_update_product.Name = "btn_update_product";
            this.btn_update_product.Size = new System.Drawing.Size(140, 47);
            this.btn_update_product.TabIndex = 15;
            this.btn_update_product.Text = "Edit";
            this.btn_update_product.UseVisualStyleBackColor = true;
            this.btn_update_product.Click += new System.EventHandler(this.btn_update_product_Click);
            // 
            // btn_delete_product
            // 
            this.btn_delete_product.Location = new System.Drawing.Point(357, 592);
            this.btn_delete_product.Name = "btn_delete_product";
            this.btn_delete_product.Size = new System.Drawing.Size(140, 47);
            this.btn_delete_product.TabIndex = 16;
            this.btn_delete_product.Text = "Remove";
            this.btn_delete_product.UseVisualStyleBackColor = true;
            this.btn_delete_product.Click += new System.EventHandler(this.btn_delete_product_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Dubai", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.Location = new System.Drawing.Point(471, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(22, 29);
            this.label2.TabIndex = 20;
            this.label2.Text = "$";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Dubai", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.Location = new System.Drawing.Point(322, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(22, 29);
            this.label3.TabIndex = 21;
            this.label3.Text = "$";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(658, 56);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label4.Size = new System.Drawing.Size(100, 20);
            this.label4.TabIndex = 22;
            this.label4.Text = "Import Date:";
            // 
            // txt_date
            // 
            this.txt_date.CalendarFont = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_date.CalendarMonthBackground = System.Drawing.Color.White;
            this.txt_date.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.txt_date.CalendarTitleForeColor = System.Drawing.Color.White;
            this.txt_date.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txt_date.Location = new System.Drawing.Point(660, 82);
            this.txt_date.Name = "txt_date";
            this.txt_date.Size = new System.Drawing.Size(124, 33);
            this.txt_date.TabIndex = 23;
            // 
            // txt_search_product
            // 
            this.txt_search_product.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_search_product.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_search_product.Location = new System.Drawing.Point(44, 173);
            this.txt_search_product.Name = "txt_search_product";
            this.txt_search_product.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txt_search_product.Size = new System.Drawing.Size(143, 33);
            this.txt_search_product.TabIndex = 24;
            // 
            // btn_search_product
            // 
            this.btn_search_product.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btn_search_product.Location = new System.Drawing.Point(193, 174);
            this.btn_search_product.Name = "btn_search_product";
            this.btn_search_product.Size = new System.Drawing.Size(89, 33);
            this.btn_search_product.TabIndex = 25;
            this.btn_search_product.Text = "Search";
            this.btn_search_product.UseVisualStyleBackColor = true;
            this.btn_search_product.Click += new System.EventHandler(this.btn_search_product_Click);
            // 
            // cbb_filter_product
            // 
            this.cbb_filter_product.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_filter_product.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbb_filter_product.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbb_filter_product.FormattingEnabled = true;
            this.cbb_filter_product.Items.AddRange(new object[] {
            "All",
            "Price < 100",
            "Price 100 - 500",
            "Price > 500",
            "Oldest-Newest",
            "Newest-Oldest",
            "By Name (A-Z)",
            "By Name (Z-A)"});
            this.cbb_filter_product.Location = new System.Drawing.Point(612, 174);
            this.cbb_filter_product.Name = "cbb_filter_product";
            this.cbb_filter_product.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cbb_filter_product.Size = new System.Drawing.Size(135, 33);
            this.cbb_filter_product.TabIndex = 26;
            this.cbb_filter_product.SelectedIndexChanged += new System.EventHandler(this.cbb_filter_product_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(548, 178);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label5.Size = new System.Drawing.Size(61, 25);
            this.label5.TabIndex = 27;
            this.label5.Text = "Sort By:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(779, 225);
            this.label6.Name = "label6";
            this.label6.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label6.Size = new System.Drawing.Size(117, 20);
            this.label6.TabIndex = 28;
            this.label6.Text = "Product Image:";
            // 
            // vw_ProductInformationsTableAdapter
            // 
            this.vw_ProductInformationsTableAdapter.ClearBeforeFill = true;
            // 
            // btn_add_product
            // 
            this.btn_add_product.Location = new System.Drawing.Point(43, 592);
            this.btn_add_product.Name = "btn_add_product";
            this.btn_add_product.Size = new System.Drawing.Size(140, 47);
            this.btn_add_product.TabIndex = 31;
            this.btn_add_product.Text = "New Product";
            this.btn_add_product.UseVisualStyleBackColor = true;
            this.btn_add_product.Click += new System.EventHandler(this.btn_add_product_Click);
            // 
            // pic_product_img
            // 
            this.pic_product_img.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pic_product_img.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic_product_img.Location = new System.Drawing.Point(780, 254);
            this.pic_product_img.Name = "pic_product_img";
            this.pic_product_img.Size = new System.Drawing.Size(261, 182);
            this.pic_product_img.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_product_img.TabIndex = 10;
            this.pic_product_img.TabStop = false;
            // 
            // btn_clear
            // 
            this.btn_clear.Location = new System.Drawing.Point(923, 454);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Size = new System.Drawing.Size(118, 40);
            this.btn_clear.TabIndex = 46;
            this.btn_clear.Text = "Clear";
            this.btn_clear.UseVisualStyleBackColor = true;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // btn_upload_img
            // 
            this.btn_upload_img.Location = new System.Drawing.Point(780, 454);
            this.btn_upload_img.Name = "btn_upload_img";
            this.btn_upload_img.Size = new System.Drawing.Size(118, 40);
            this.btn_upload_img.TabIndex = 45;
            this.btn_upload_img.Text = "Choose Image";
            this.btn_upload_img.UseVisualStyleBackColor = true;
            this.btn_upload_img.Click += new System.EventHandler(this.btn_upload_img_Click);
            // 
            // btn_save_changes
            // 
            this.btn_save_changes.Location = new System.Drawing.Point(44, 592);
            this.btn_save_changes.Name = "btn_save_changes";
            this.btn_save_changes.Size = new System.Drawing.Size(140, 47);
            this.btn_save_changes.TabIndex = 47;
            this.btn_save_changes.Text = "Save";
            this.btn_save_changes.UseVisualStyleBackColor = true;
            this.btn_save_changes.Click += new System.EventHandler(this.btn_save_changes_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(200, 592);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(140, 47);
            this.btn_cancel.TabIndex = 49;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // UC_ProductManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btn_clear);
            this.Controls.Add(this.btn_upload_img);
            this.Controls.Add(this.btn_add_product);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbb_filter_product);
            this.Controls.Add(this.btn_search_product);
            this.Controls.Add(this.txt_search_product);
            this.Controls.Add(this.txt_date);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.product_data);
            this.Controls.Add(this.pic_product_img);
            this.Controls.Add(this.lb_qty);
            this.Controls.Add(this.txt_import_qty);
            this.Controls.Add(this.lb_price);
            this.Controls.Add(this.txt_sell_price);
            this.Controls.Add(this.lb_code);
            this.Controls.Add(this.txt_cost_price);
            this.Controls.Add(this.lb_name);
            this.Controls.Add(this.txt_product_name);
            this.Controls.Add(this.btn_save_changes);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_update_product);
            this.Controls.Add(this.btn_delete_product);
            this.Name = "UC_ProductManagement";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(1077, 710);
            this.Load += new System.EventHandler(this.UC_product_management_Load);
            ((System.ComponentModel.ISupportInitialize)(this.product_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwProductInformationsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.storeXDataView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_product_img)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txt_product_name;
        private System.Windows.Forms.Label lb_name;
        private System.Windows.Forms.Label lb_code;
        private System.Windows.Forms.TextBox txt_cost_price;
        private System.Windows.Forms.Label lb_price;
        private System.Windows.Forms.TextBox txt_sell_price;
        private System.Windows.Forms.Label lb_qty;
        private System.Windows.Forms.TextBox txt_import_qty;
        private System.Windows.Forms.PictureBox pic_product_img;
        private System.Windows.Forms.DataGridView product_data;
        private System.Windows.Forms.Button btn_update_product;
        private System.Windows.Forms.Button btn_delete_product;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker txt_date;
        private System.Windows.Forms.TextBox txt_search_product;
        private System.Windows.Forms.Button btn_search_product;
        private System.Windows.Forms.ComboBox cbb_filter_product;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.BindingSource vwProductInformationsBindingSource;
        private storeXDataView storeXDataView;
        private storeXDataViewTableAdapters.vw_ProductInformationsTableAdapter vw_ProductInformationsTableAdapter;
        private System.Windows.Forms.Button btn_add_product;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_upload_img;
        private System.Windows.Forms.Button btn_save_changes;
        private System.Windows.Forms.DataGridViewTextBoxColumn productCodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn productNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn inventoryQuantityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn costPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sellingPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewImageColumn imageDataDataGridViewImageColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn importDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityImportedDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btn_cancel;
    }
}
