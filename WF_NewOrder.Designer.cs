namespace storeX
{
    partial class WF_NewOrder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WF_NewOrder));
            this.txt_inven_sq = new System.Windows.Forms.TextBox();
            this.cmb_products = new System.Windows.Forms.ComboBox();
            this.txt_order_date = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_customer_address = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_customer_phone = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_customer_name = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_qty_sold = new System.Windows.Forms.TextBox();
            this.btn_add_customer = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_sell_price = new System.Windows.Forms.TextBox();
            this.lb_total_bill = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txt_emp_name = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_inven_sq
            // 
            this.txt_inven_sq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_inven_sq.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_inven_sq.Location = new System.Drawing.Point(519, 273);
            this.txt_inven_sq.Name = "txt_inven_sq";
            this.txt_inven_sq.Size = new System.Drawing.Size(51, 33);
            this.txt_inven_sq.TabIndex = 14;
            // 
            // cmb_products
            // 
            this.cmb_products.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_products.FormattingEnabled = true;
            this.cmb_products.Location = new System.Drawing.Point(181, 221);
            this.cmb_products.Name = "cmb_products";
            this.cmb_products.Size = new System.Drawing.Size(121, 33);
            this.cmb_products.TabIndex = 13;
            this.cmb_products.SelectedIndexChanged += new System.EventHandler(this.cmb_products_SelectedIndexChanged);
            // 
            // txt_order_date
            // 
            this.txt_order_date.CalendarFont = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_order_date.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_order_date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txt_order_date.Location = new System.Drawing.Point(519, 99);
            this.txt_order_date.Name = "txt_order_date";
            this.txt_order_date.Size = new System.Drawing.Size(121, 33);
            this.txt_order_date.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(413, 232);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 20);
            this.label4.TabIndex = 22;
            this.label4.Text = "Address:";
            // 
            // txt_customer_address
            // 
            this.txt_customer_address.BackColor = System.Drawing.Color.White;
            this.txt_customer_address.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_customer_address.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_customer_address.Location = new System.Drawing.Point(519, 221);
            this.txt_customer_address.Name = "txt_customer_address";
            this.txt_customer_address.Size = new System.Drawing.Size(121, 33);
            this.txt_customer_address.TabIndex = 21;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(413, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 20);
            this.label3.TabIndex = 20;
            this.label3.Text = "Phone:";
            // 
            // txt_customer_phone
            // 
            this.txt_customer_phone.BackColor = System.Drawing.Color.White;
            this.txt_customer_phone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_customer_phone.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_customer_phone.Location = new System.Drawing.Point(519, 160);
            this.txt_customer_phone.Name = "txt_customer_phone";
            this.txt_customer_phone.Size = new System.Drawing.Size(121, 33);
            this.txt_customer_phone.TabIndex = 19;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 20);
            this.label2.TabIndex = 18;
            this.label2.Text = "Customer Name:";
            // 
            // txt_customer_name
            // 
            this.txt_customer_name.BackColor = System.Drawing.Color.White;
            this.txt_customer_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_customer_name.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_customer_name.Location = new System.Drawing.Point(181, 99);
            this.txt_customer_name.Name = "txt_customer_name";
            this.txt_customer_name.Size = new System.Drawing.Size(121, 33);
            this.txt_customer_name.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 165);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 20);
            this.label1.TabIndex = 16;
            this.label1.Text = "Quantity Sold:";
            // 
            // txt_qty_sold
            // 
            this.txt_qty_sold.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_qty_sold.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_qty_sold.Location = new System.Drawing.Point(181, 160);
            this.txt_qty_sold.Name = "txt_qty_sold";
            this.txt_qty_sold.Size = new System.Drawing.Size(64, 33);
            this.txt_qty_sold.TabIndex = 15;
            // 
            // btn_add_customer
            // 
            this.btn_add_customer.Location = new System.Drawing.Point(247, 536);
            this.btn_add_customer.Name = "btn_add_customer";
            this.btn_add_customer.Size = new System.Drawing.Size(178, 55);
            this.btn_add_customer.TabIndex = 24;
            this.btn_add_customer.Text = "CONFIRM";
            this.btn_add_customer.UseVisualStyleBackColor = true;
            this.btn_add_customer.Click += new System.EventHandler(this.btn_add_customer_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(35, 224);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 20);
            this.label5.TabIndex = 25;
            this.label5.Text = "Product:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(413, 282);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 20);
            this.label6.TabIndex = 26;
            this.label6.Text = "Inventory:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(413, 100);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(46, 20);
            this.label7.TabIndex = 27;
            this.label7.Text = "Date:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Malgun Gothic", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Crimson;
            this.label8.Location = new System.Drawing.Point(31, 419);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(168, 45);
            this.label8.TabIndex = 28;
            this.label8.Text = "Total Bill:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(35, 279);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 20);
            this.label9.TabIndex = 29;
            this.label9.Text = "Sell Price:";
            // 
            // txt_sell_price
            // 
            this.txt_sell_price.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_sell_price.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_sell_price.Location = new System.Drawing.Point(181, 273);
            this.txt_sell_price.Name = "txt_sell_price";
            this.txt_sell_price.Size = new System.Drawing.Size(51, 33);
            this.txt_sell_price.TabIndex = 30;
            // 
            // lb_total_bill
            // 
            this.lb_total_bill.AutoSize = true;
            this.lb_total_bill.Font = new System.Drawing.Font("Dubai", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_total_bill.Location = new System.Drawing.Point(226, 419);
            this.lb_total_bill.Name = "lb_total_bill";
            this.lb_total_bill.Size = new System.Drawing.Size(42, 55);
            this.lb_total_bill.TabIndex = 31;
            this.lb_total_bill.Text = "$";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(35, 334);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(128, 20);
            this.label11.TabIndex = 35;
            this.label11.Text = "Employee Name:";
            // 
            // txt_emp_name
            // 
            this.txt_emp_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_emp_name.Font = new System.Drawing.Font("Dubai", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_emp_name.Location = new System.Drawing.Point(181, 331);
            this.txt_emp_name.Name = "txt_emp_name";
            this.txt_emp_name.Size = new System.Drawing.Size(121, 33);
            this.txt_emp_name.TabIndex = 34;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Malgun Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(21, 4);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(186, 38);
            this.label12.TabIndex = 45;
            this.label12.Text = "SALE ORDER";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Crimson;
            this.panel1.Controls.Add(this.label12);
            this.panel1.Location = new System.Drawing.Point(236, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(224, 48);
            this.panel1.TabIndex = 51;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Malgun Gothic", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(406, 409);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(54, 62);
            this.label10.TabIndex = 52;
            this.label10.Text = "$";
            // 
            // WF_NewOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(685, 641);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txt_emp_name);
            this.Controls.Add(this.lb_total_bill);
            this.Controls.Add(this.txt_sell_price);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btn_add_customer);
            this.Controls.Add(this.txt_order_date);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_customer_address);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_customer_phone);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_customer_name);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_qty_sold);
            this.Controls.Add(this.txt_inven_sq);
            this.Controls.Add(this.cmb_products);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WF_NewOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GDE Store";
            this.Load += new System.EventHandler(this.newOrder_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_inven_sq;
        private System.Windows.Forms.ComboBox cmb_products;
        private System.Windows.Forms.DateTimePicker txt_order_date;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_customer_address;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_customer_phone;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_customer_name;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_qty_sold;
        private System.Windows.Forms.Button btn_add_customer;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_sell_price;
        private System.Windows.Forms.Label lb_total_bill;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txt_emp_name;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label10;
    }
}