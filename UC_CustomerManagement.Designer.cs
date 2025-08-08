namespace storeX
{
    partial class UC_CustomerManagement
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.customer_data = new System.Windows.Forms.DataGridView();
            this.customerNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phoneNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.employeeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sellingPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantitySoldDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vwCustomerOrdersDetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.storeXDataView = new storeX.storeXDataView();
            this.btn_remove_customer = new System.Windows.Forms.Button();
            this.btn_add_new_order = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_customer_address = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_customer_phone = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_customer_name = new System.Windows.Forms.TextBox();
            this.btn_save_changes = new System.Windows.Forms.Button();
            this.btn_edit_customer = new System.Windows.Forms.Button();
            this.vw_CustomerOrdersDetailsTableAdapter = new storeX.storeXDataViewTableAdapters.vw_CustomerOrdersDetailsTableAdapter();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.btn_search = new System.Windows.Forms.Button();
            this.cbb_filter_customer = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_print_bill = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.customer_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwCustomerOrdersDetailsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.storeXDataView)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // customer_data
            // 
            this.customer_data.AllowUserToAddRows = false;
            this.customer_data.AllowUserToOrderColumns = true;
            this.customer_data.AllowUserToResizeColumns = false;
            this.customer_data.AllowUserToResizeRows = false;
            this.customer_data.AutoGenerateColumns = false;
            this.customer_data.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.customer_data.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.customer_data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.customer_data.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.customerNameDataGridViewTextBoxColumn,
            this.phoneNumberDataGridViewTextBoxColumn,
            this.addressDataGridViewTextBoxColumn,
            this.orderIDDataGridViewTextBoxColumn,
            this.orderDateDataGridViewTextBoxColumn,
            this.employeeNameDataGridViewTextBoxColumn,
            this.productNameDataGridViewTextBoxColumn,
            this.sellingPriceDataGridViewTextBoxColumn,
            this.quantitySoldDataGridViewTextBoxColumn,
            this.unitPriceDataGridViewTextBoxColumn});
            this.customer_data.DataSource = this.vwCustomerOrdersDetailsBindingSource;
            this.customer_data.Location = new System.Drawing.Point(382, 150);
            this.customer_data.Name = "customer_data";
            this.customer_data.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.customer_data.RowTemplate.Height = 24;
            this.customer_data.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.customer_data.Size = new System.Drawing.Size(656, 330);
            this.customer_data.TabIndex = 1;
            this.customer_data.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.customer_data_CellClick);
            // 
            // customerNameDataGridViewTextBoxColumn
            // 
            this.customerNameDataGridViewTextBoxColumn.DataPropertyName = "CustomerName";
            this.customerNameDataGridViewTextBoxColumn.HeaderText = "CustomerName";
            this.customerNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.customerNameDataGridViewTextBoxColumn.Name = "customerNameDataGridViewTextBoxColumn";
            this.customerNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // phoneNumberDataGridViewTextBoxColumn
            // 
            this.phoneNumberDataGridViewTextBoxColumn.DataPropertyName = "PhoneNumber";
            this.phoneNumberDataGridViewTextBoxColumn.HeaderText = "PhoneNumber";
            this.phoneNumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.phoneNumberDataGridViewTextBoxColumn.Name = "phoneNumberDataGridViewTextBoxColumn";
            this.phoneNumberDataGridViewTextBoxColumn.Width = 125;
            // 
            // addressDataGridViewTextBoxColumn
            // 
            this.addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
            this.addressDataGridViewTextBoxColumn.HeaderText = "Address";
            this.addressDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
            this.addressDataGridViewTextBoxColumn.Width = 125;
            // 
            // orderIDDataGridViewTextBoxColumn
            // 
            this.orderIDDataGridViewTextBoxColumn.DataPropertyName = "OrderID";
            this.orderIDDataGridViewTextBoxColumn.HeaderText = "OrderID";
            this.orderIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.orderIDDataGridViewTextBoxColumn.Name = "orderIDDataGridViewTextBoxColumn";
            this.orderIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // orderDateDataGridViewTextBoxColumn
            // 
            this.orderDateDataGridViewTextBoxColumn.DataPropertyName = "OrderDate";
            this.orderDateDataGridViewTextBoxColumn.HeaderText = "OrderDate";
            this.orderDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.orderDateDataGridViewTextBoxColumn.Name = "orderDateDataGridViewTextBoxColumn";
            this.orderDateDataGridViewTextBoxColumn.Width = 125;
            // 
            // employeeNameDataGridViewTextBoxColumn
            // 
            this.employeeNameDataGridViewTextBoxColumn.DataPropertyName = "EmployeeName";
            this.employeeNameDataGridViewTextBoxColumn.HeaderText = "EmployeeName";
            this.employeeNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.employeeNameDataGridViewTextBoxColumn.Name = "employeeNameDataGridViewTextBoxColumn";
            this.employeeNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // productNameDataGridViewTextBoxColumn
            // 
            this.productNameDataGridViewTextBoxColumn.DataPropertyName = "ProductName";
            this.productNameDataGridViewTextBoxColumn.HeaderText = "ProductName";
            this.productNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.productNameDataGridViewTextBoxColumn.Name = "productNameDataGridViewTextBoxColumn";
            this.productNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // sellingPriceDataGridViewTextBoxColumn
            // 
            this.sellingPriceDataGridViewTextBoxColumn.DataPropertyName = "SellingPrice";
            this.sellingPriceDataGridViewTextBoxColumn.HeaderText = "SellingPrice";
            this.sellingPriceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sellingPriceDataGridViewTextBoxColumn.Name = "sellingPriceDataGridViewTextBoxColumn";
            this.sellingPriceDataGridViewTextBoxColumn.Width = 125;
            // 
            // quantitySoldDataGridViewTextBoxColumn
            // 
            this.quantitySoldDataGridViewTextBoxColumn.DataPropertyName = "QuantitySold";
            this.quantitySoldDataGridViewTextBoxColumn.HeaderText = "QuantitySold";
            this.quantitySoldDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.quantitySoldDataGridViewTextBoxColumn.Name = "quantitySoldDataGridViewTextBoxColumn";
            this.quantitySoldDataGridViewTextBoxColumn.Width = 125;
            // 
            // unitPriceDataGridViewTextBoxColumn
            // 
            this.unitPriceDataGridViewTextBoxColumn.DataPropertyName = "UnitPrice";
            this.unitPriceDataGridViewTextBoxColumn.HeaderText = "UnitPrice";
            this.unitPriceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.unitPriceDataGridViewTextBoxColumn.Name = "unitPriceDataGridViewTextBoxColumn";
            this.unitPriceDataGridViewTextBoxColumn.Width = 125;
            // 
            // vwCustomerOrdersDetailsBindingSource
            // 
            this.vwCustomerOrdersDetailsBindingSource.DataMember = "vw_CustomerOrdersDetails";
            this.vwCustomerOrdersDetailsBindingSource.DataSource = this.storeXDataView;
            // 
            // storeXDataView
            // 
            this.storeXDataView.DataSetName = "storeXDataView";
            this.storeXDataView.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btn_remove_customer
            // 
            this.btn_remove_customer.Location = new System.Drawing.Point(521, 495);
            this.btn_remove_customer.Name = "btn_remove_customer";
            this.btn_remove_customer.Size = new System.Drawing.Size(120, 55);
            this.btn_remove_customer.TabIndex = 13;
            this.btn_remove_customer.Text = "Remove";
            this.btn_remove_customer.UseVisualStyleBackColor = true;
            this.btn_remove_customer.Click += new System.EventHandler(this.btn_remove_customer_Click);
            // 
            // btn_add_new_order
            // 
            this.btn_add_new_order.Location = new System.Drawing.Point(382, 495);
            this.btn_add_new_order.Name = "btn_add_new_order";
            this.btn_add_new_order.Size = new System.Drawing.Size(127, 55);
            this.btn_add_new_order.TabIndex = 14;
            this.btn_add_new_order.Text = "New Order";
            this.btn_add_new_order.UseVisualStyleBackColor = true;
            this.btn_add_new_order.Click += new System.EventHandler(this.btn_add_new_order_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(21, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 20);
            this.label4.TabIndex = 28;
            this.label4.Text = "Address:";
            // 
            // txt_customer_address
            // 
            this.txt_customer_address.BackColor = System.Drawing.Color.White;
            this.txt_customer_address.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_customer_address.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_customer_address.Location = new System.Drawing.Point(113, 146);
            this.txt_customer_address.Name = "txt_customer_address";
            this.txt_customer_address.Size = new System.Drawing.Size(141, 33);
            this.txt_customer_address.TabIndex = 27;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(21, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 20);
            this.label3.TabIndex = 26;
            this.label3.Text = "Phone:";
            // 
            // txt_customer_phone
            // 
            this.txt_customer_phone.BackColor = System.Drawing.Color.White;
            this.txt_customer_phone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_customer_phone.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_customer_phone.Location = new System.Drawing.Point(113, 95);
            this.txt_customer_phone.Name = "txt_customer_phone";
            this.txt_customer_phone.Size = new System.Drawing.Size(141, 33);
            this.txt_customer_phone.TabIndex = 25;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(21, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 20);
            this.label2.TabIndex = 24;
            this.label2.Text = "Name:";
            // 
            // txt_customer_name
            // 
            this.txt_customer_name.BackColor = System.Drawing.Color.White;
            this.txt_customer_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_customer_name.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_customer_name.Location = new System.Drawing.Point(113, 44);
            this.txt_customer_name.Name = "txt_customer_name";
            this.txt_customer_name.Size = new System.Drawing.Size(141, 33);
            this.txt_customer_name.TabIndex = 23;
            // 
            // btn_save_changes
            // 
            this.btn_save_changes.Location = new System.Drawing.Point(22, 266);
            this.btn_save_changes.Name = "btn_save_changes";
            this.btn_save_changes.Size = new System.Drawing.Size(111, 45);
            this.btn_save_changes.TabIndex = 29;
            this.btn_save_changes.Text = "Save";
            this.btn_save_changes.UseVisualStyleBackColor = true;
            this.btn_save_changes.Click += new System.EventHandler(this.btn_save_changes_Click);
            // 
            // btn_edit_customer
            // 
            this.btn_edit_customer.Location = new System.Drawing.Point(23, 266);
            this.btn_edit_customer.Name = "btn_edit_customer";
            this.btn_edit_customer.Size = new System.Drawing.Size(111, 45);
            this.btn_edit_customer.TabIndex = 30;
            this.btn_edit_customer.Text = "Edit";
            this.btn_edit_customer.UseVisualStyleBackColor = true;
            this.btn_edit_customer.Click += new System.EventHandler(this.btn_edit_customer_Click);
            // 
            // vw_CustomerOrdersDetailsTableAdapter
            // 
            this.vw_CustomerOrdersDetailsTableAdapter.ClearBeforeFill = true;
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(144, 266);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(111, 45);
            this.btn_cancel.TabIndex = 31;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // txt_search
            // 
            this.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_search.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_search.Location = new System.Drawing.Point(730, 101);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(205, 33);
            this.txt_search.TabIndex = 33;
            // 
            // btn_search
            // 
            this.btn_search.Location = new System.Drawing.Point(952, 103);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(85, 30);
            this.btn_search.TabIndex = 34;
            this.btn_search.Text = "Search";
            this.btn_search.UseVisualStyleBackColor = true;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // cbb_filter_customer
            // 
            this.cbb_filter_customer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_filter_customer.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbb_filter_customer.FormattingEnabled = true;
            this.cbb_filter_customer.Items.AddRange(new object[] {
            "Oldest-Newest",
            "Newest-Oldest",
            "Customer Name (A-Z)",
            "Customer Name (Z-A)",
            "Address (A-Z)",
            "Address (Z-A)",
            "Phone (0-9)",
            "Phone (9-0)",
            "Product Name (A-Z)",
            "Product Name (Z-A)"});
            this.cbb_filter_customer.Location = new System.Drawing.Point(454, 101);
            this.cbb_filter_customer.Name = "cbb_filter_customer";
            this.cbb_filter_customer.Size = new System.Drawing.Size(171, 33);
            this.cbb_filter_customer.TabIndex = 35;
            this.cbb_filter_customer.SelectedIndexChanged += new System.EventHandler(this.cbb_filter_customer_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(377, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 25);
            this.label5.TabIndex = 36;
            this.label5.Text = "Sort by:";
            // 
            // btn_print_bill
            // 
            this.btn_print_bill.Location = new System.Drawing.Point(926, 495);
            this.btn_print_bill.Name = "btn_print_bill";
            this.btn_print_bill.Size = new System.Drawing.Size(111, 55);
            this.btn_print_bill.TabIndex = 37;
            this.btn_print_bill.Text = "Print Bill";
            this.btn_print_bill.UseVisualStyleBackColor = true;
            this.btn_print_bill.Click += new System.EventHandler(this.btn_print_bill_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btn_cancel);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txt_customer_name);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txt_customer_address);
            this.panel1.Controls.Add(this.txt_customer_phone);
            this.panel1.Controls.Add(this.btn_edit_customer);
            this.panel1.Controls.Add(this.btn_save_changes);
            this.panel1.Location = new System.Drawing.Point(41, 150);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(283, 330);
            this.panel1.TabIndex = 46;
            // 
            // UC_CustomerManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_print_bill);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbb_filter_customer);
            this.Controls.Add(this.btn_search);
            this.Controls.Add(this.txt_search);
            this.Controls.Add(this.btn_add_new_order);
            this.Controls.Add(this.btn_remove_customer);
            this.Controls.Add(this.customer_data);
            this.Controls.Add(this.panel1);
            this.Name = "UC_CustomerManagement";
            this.Size = new System.Drawing.Size(1077, 710);
            this.Load += new System.EventHandler(this.UC_customer_management_Load);
            ((System.ComponentModel.ISupportInitialize)(this.customer_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwCustomerOrdersDetailsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.storeXDataView)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView customer_data;
        private System.Windows.Forms.Button btn_remove_customer;
        private System.Windows.Forms.Button btn_add_new_order;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_customer_address;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_customer_phone;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_customer_name;
        private System.Windows.Forms.Button btn_save_changes;
        private System.Windows.Forms.Button btn_edit_customer;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn phoneNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeeNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn productNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sellingPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantitySoldDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource vwCustomerOrdersDetailsBindingSource;
        private storeXDataView storeXDataView;
        private storeXDataViewTableAdapters.vw_CustomerOrdersDetailsTableAdapter vw_CustomerOrdersDetailsTableAdapter;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.ComboBox cbb_filter_customer;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_print_bill;
        private System.Windows.Forms.Panel panel1;
    }
}
