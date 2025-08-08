namespace storeX
{
    partial class UC_EmployeeManagement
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
            this.employee_data = new System.Windows.Forms.DataGridView();
            this.employeeIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.employeeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.positionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usernameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vwEmployeeInformationsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.storeXDataView = new storeX.storeXDataView();
            this.vw_EmployeeInformationsTableAdapter = new storeX.storeXDataViewTableAdapters.vw_EmployeeInformationsTableAdapter();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_position = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_employee_name = new System.Windows.Forms.TextBox();
            this.cbb_role = new System.Windows.Forms.ComboBox();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_edit_employee = new System.Windows.Forms.Button();
            this.btn_add_employee = new System.Windows.Forms.Button();
            this.btn_remove_employee = new System.Windows.Forms.Button();
            this.btn_save_changes = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cbb_filter_employee = new System.Windows.Forms.ComboBox();
            this.btn_search = new System.Windows.Forms.Button();
            this.txt_search = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.employee_data)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwEmployeeInformationsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.storeXDataView)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // employee_data
            // 
            this.employee_data.AllowUserToAddRows = false;
            this.employee_data.AllowUserToOrderColumns = true;
            this.employee_data.AllowUserToResizeColumns = false;
            this.employee_data.AllowUserToResizeRows = false;
            this.employee_data.AutoGenerateColumns = false;
            this.employee_data.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.employee_data.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.employee_data.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.employee_data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employee_data.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.employeeIDDataGridViewTextBoxColumn,
            this.employeeNameDataGridViewTextBoxColumn,
            this.positionDataGridViewTextBoxColumn,
            this.roleDataGridViewTextBoxColumn,
            this.usernameDataGridViewTextBoxColumn});
            this.employee_data.DataSource = this.vwEmployeeInformationsBindingSource;
            this.employee_data.Location = new System.Drawing.Point(423, 180);
            this.employee_data.Name = "employee_data";
            this.employee_data.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.employee_data.RowTemplate.Height = 24;
            this.employee_data.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.employee_data.Size = new System.Drawing.Size(554, 330);
            this.employee_data.TabIndex = 0;
            this.employee_data.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.employee_data_CellClick);
            // 
            // employeeIDDataGridViewTextBoxColumn
            // 
            this.employeeIDDataGridViewTextBoxColumn.DataPropertyName = "EmployeeID";
            this.employeeIDDataGridViewTextBoxColumn.HeaderText = "Employee ID";
            this.employeeIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.employeeIDDataGridViewTextBoxColumn.Name = "employeeIDDataGridViewTextBoxColumn";
            this.employeeIDDataGridViewTextBoxColumn.Width = 119;
            // 
            // employeeNameDataGridViewTextBoxColumn
            // 
            this.employeeNameDataGridViewTextBoxColumn.DataPropertyName = "EmployeeName";
            this.employeeNameDataGridViewTextBoxColumn.HeaderText = "Employee Name";
            this.employeeNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.employeeNameDataGridViewTextBoxColumn.Name = "employeeNameDataGridViewTextBoxColumn";
            this.employeeNameDataGridViewTextBoxColumn.Width = 142;
            // 
            // positionDataGridViewTextBoxColumn
            // 
            this.positionDataGridViewTextBoxColumn.DataPropertyName = "Position";
            this.positionDataGridViewTextBoxColumn.HeaderText = "Position";
            this.positionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.positionDataGridViewTextBoxColumn.Name = "positionDataGridViewTextBoxColumn";
            this.positionDataGridViewTextBoxColumn.Width = 95;
            // 
            // roleDataGridViewTextBoxColumn
            // 
            this.roleDataGridViewTextBoxColumn.DataPropertyName = "Role";
            this.roleDataGridViewTextBoxColumn.HeaderText = "Role";
            this.roleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.roleDataGridViewTextBoxColumn.Name = "roleDataGridViewTextBoxColumn";
            this.roleDataGridViewTextBoxColumn.Width = 69;
            // 
            // usernameDataGridViewTextBoxColumn
            // 
            this.usernameDataGridViewTextBoxColumn.DataPropertyName = "Username";
            this.usernameDataGridViewTextBoxColumn.HeaderText = "Username";
            this.usernameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.usernameDataGridViewTextBoxColumn.Name = "usernameDataGridViewTextBoxColumn";
            this.usernameDataGridViewTextBoxColumn.Width = 105;
            // 
            // vwEmployeeInformationsBindingSource
            // 
            this.vwEmployeeInformationsBindingSource.DataMember = "vw_EmployeeInformations";
            this.vwEmployeeInformationsBindingSource.DataSource = this.storeXDataView;
            // 
            // storeXDataView
            // 
            this.storeXDataView.DataSetName = "storeXDataView";
            this.storeXDataView.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // vw_EmployeeInformationsTableAdapter
            // 
            this.vw_EmployeeInformationsTableAdapter.ClearBeforeFill = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(106, 330);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 20);
            this.label4.TabIndex = 34;
            this.label4.Text = "Role:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(106, 275);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 20);
            this.label3.TabIndex = 32;
            this.label3.Text = "Position:";
            // 
            // txt_position
            // 
            this.txt_position.BackColor = System.Drawing.Color.White;
            this.txt_position.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_position.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_position.Location = new System.Drawing.Point(203, 273);
            this.txt_position.Name = "txt_position";
            this.txt_position.Size = new System.Drawing.Size(129, 33);
            this.txt_position.TabIndex = 31;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(106, 228);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 20);
            this.label2.TabIndex = 30;
            this.label2.Text = "Name:";
            // 
            // txt_employee_name
            // 
            this.txt_employee_name.BackColor = System.Drawing.Color.White;
            this.txt_employee_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_employee_name.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_employee_name.Location = new System.Drawing.Point(203, 223);
            this.txt_employee_name.Name = "txt_employee_name";
            this.txt_employee_name.Size = new System.Drawing.Size(129, 33);
            this.txt_employee_name.TabIndex = 29;
            // 
            // cbb_role
            // 
            this.cbb_role.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_role.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbb_role.FormattingEnabled = true;
            this.cbb_role.Items.AddRange(new object[] {
            "Admin",
            "Sales Staff",
            "Warehouse Staff"});
            this.cbb_role.Location = new System.Drawing.Point(203, 323);
            this.cbb_role.Name = "cbb_role";
            this.cbb_role.Size = new System.Drawing.Size(129, 33);
            this.cbb_role.TabIndex = 35;
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(144, 263);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(111, 45);
            this.btn_cancel.TabIndex = 37;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_edit_employee
            // 
            this.btn_edit_employee.Location = new System.Drawing.Point(23, 263);
            this.btn_edit_employee.Name = "btn_edit_employee";
            this.btn_edit_employee.Size = new System.Drawing.Size(111, 45);
            this.btn_edit_employee.TabIndex = 36;
            this.btn_edit_employee.Text = "Edit";
            this.btn_edit_employee.UseVisualStyleBackColor = true;
            this.btn_edit_employee.Click += new System.EventHandler(this.btn_edit_employee_Click);
            // 
            // btn_add_employee
            // 
            this.btn_add_employee.Location = new System.Drawing.Point(422, 527);
            this.btn_add_employee.Name = "btn_add_employee";
            this.btn_add_employee.Size = new System.Drawing.Size(127, 55);
            this.btn_add_employee.TabIndex = 39;
            this.btn_add_employee.Text = "New Employee";
            this.btn_add_employee.UseVisualStyleBackColor = true;
            this.btn_add_employee.Click += new System.EventHandler(this.btn_add_employee_Click);
            // 
            // btn_remove_employee
            // 
            this.btn_remove_employee.Location = new System.Drawing.Point(562, 527);
            this.btn_remove_employee.Name = "btn_remove_employee";
            this.btn_remove_employee.Size = new System.Drawing.Size(120, 55);
            this.btn_remove_employee.TabIndex = 38;
            this.btn_remove_employee.Text = "Remove";
            this.btn_remove_employee.UseVisualStyleBackColor = true;
            this.btn_remove_employee.Click += new System.EventHandler(this.btn_remove_employee_Click);
            // 
            // btn_save_changes
            // 
            this.btn_save_changes.Location = new System.Drawing.Point(23, 263);
            this.btn_save_changes.Name = "btn_save_changes";
            this.btn_save_changes.Size = new System.Drawing.Size(111, 45);
            this.btn_save_changes.TabIndex = 40;
            this.btn_save_changes.Text = "Save";
            this.btn_save_changes.UseVisualStyleBackColor = true;
            this.btn_save_changes.Click += new System.EventHandler(this.btn_save_changes_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(419, 138);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 25);
            this.label5.TabIndex = 44;
            this.label5.Text = "Sort by:";
            // 
            // cbb_filter_employee
            // 
            this.cbb_filter_employee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_filter_employee.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbb_filter_employee.FormattingEnabled = true;
            this.cbb_filter_employee.Items.AddRange(new object[] {
            "All",
            "Employee Name (A-Z)",
            "Employee Name (Z-A)",
            "Position",
            "Admin",
            "Sale",
            "Warehouse"});
            this.cbb_filter_employee.Location = new System.Drawing.Point(496, 130);
            this.cbb_filter_employee.Name = "cbb_filter_employee";
            this.cbb_filter_employee.Size = new System.Drawing.Size(140, 33);
            this.cbb_filter_employee.TabIndex = 43;
            this.cbb_filter_employee.SelectedIndexChanged += new System.EventHandler(this.cbb_filter_employee_SelectedIndexChanged);
            // 
            // btn_search
            // 
            this.btn_search.Location = new System.Drawing.Point(888, 132);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(85, 30);
            this.btn_search.TabIndex = 42;
            this.btn_search.Text = "Search";
            this.btn_search.UseVisualStyleBackColor = true;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // txt_search
            // 
            this.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_search.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_search.Location = new System.Drawing.Point(702, 130);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(169, 33);
            this.txt_search.TabIndex = 41;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btn_save_changes);
            this.panel1.Controls.Add(this.btn_cancel);
            this.panel1.Controls.Add(this.btn_edit_employee);
            this.panel1.Location = new System.Drawing.Point(86, 180);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(278, 330);
            this.panel1.TabIndex = 45;
            // 
            // UC_EmployeeManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbb_filter_employee);
            this.Controls.Add(this.btn_search);
            this.Controls.Add(this.txt_search);
            this.Controls.Add(this.btn_add_employee);
            this.Controls.Add(this.btn_remove_employee);
            this.Controls.Add(this.cbb_role);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_position);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_employee_name);
            this.Controls.Add(this.employee_data);
            this.Controls.Add(this.panel1);
            this.Name = "UC_EmployeeManagement";
            this.Size = new System.Drawing.Size(1077, 710);
            this.Load += new System.EventHandler(this.UC_employee_management_Load);
            ((System.ComponentModel.ISupportInitialize)(this.employee_data)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwEmployeeInformationsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.storeXDataView)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView employee_data;
        private System.Windows.Forms.BindingSource vwEmployeeInformationsBindingSource;
        private storeXDataView storeXDataView;
        private storeXDataViewTableAdapters.vw_EmployeeInformationsTableAdapter vw_EmployeeInformationsTableAdapter;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_position;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_employee_name;
        private System.Windows.Forms.ComboBox cbb_role;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_edit_employee;
        private System.Windows.Forms.Button btn_add_employee;
        private System.Windows.Forms.Button btn_remove_employee;
        private System.Windows.Forms.Button btn_save_changes;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbb_filter_employee;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeeIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeeNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn positionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn usernameDataGridViewTextBoxColumn;
        private System.Windows.Forms.Panel panel1;
    }
}
