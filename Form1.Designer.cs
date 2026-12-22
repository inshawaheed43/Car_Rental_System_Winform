namespace CarRentalSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            tbxCustomerName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dtRented = new DateTimePicker();
            cmbxCar = new ComboBox();
            button1 = new Button();
            dtReturned = new DateTimePicker();
            label6 = new Label();
            tbxDeliveryAddress = new TextBox();
            btnPickLocation = new Button();
            tbxCost = new TextBox();
            label7 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(171, 9);
            label1.Name = "label1";
            label1.Size = new Size(153, 25);
            label1.TabIndex = 0;
            label1.Text = "Car Rental System";
            // 
            // tbxCustomerName
            // 
            tbxCustomerName.Location = new Point(15, 90);
            tbxCustomerName.Name = "tbxCustomerName";
            tbxCustomerName.Size = new Size(217, 31);
            tbxCustomerName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 62);
            label2.Name = "label2";
            label2.Size = new Size(141, 25);
            label2.TabIndex = 2;
            label2.Text = "Customer Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 187);
            label3.Name = "label3";
            label3.Size = new Size(102, 25);
            label3.TabIndex = 4;
            label3.Text = "Type of Car";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(238, 125);
            label4.Name = "label4";
            label4.Size = new Size(125, 25);
            label4.TabIndex = 6;
            label4.Text = "Date Returned";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 125);
            label5.Name = "label5";
            label5.Size = new Size(109, 25);
            label5.TabIndex = 8;
            label5.Text = "Date Rented";
            // 
            // dtRented
            // 
            dtRented.Location = new Point(15, 153);
            dtRented.Name = "dtRented";
            dtRented.Size = new Size(217, 31);
            dtRented.TabIndex = 10;
            // 
            // cmbxCar
            // 
            cmbxCar.AllowDrop = true;
            cmbxCar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbxCar.FormattingEnabled = true;
            cmbxCar.Items.AddRange(new object[] { "Honda", "Tayota", "BMW", "Mercedes" });
            cmbxCar.Location = new Point(15, 215);
            cmbxCar.Name = "cmbxCar";
            cmbxCar.Size = new Size(207, 33);
            cmbxCar.TabIndex = 11;
            cmbxCar.Tag = "Select Car...";
            // 
            // button1
            // 
            button1.Location = new Point(251, 215);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 12;
            button1.Text = "Submit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnSubmit;
            // 
            // dtReturned
            // 
            dtReturned.Location = new Point(238, 153);
            dtReturned.Name = "dtReturned";
            dtReturned.Size = new Size(217, 31);
            dtReturned.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 395);
            label6.Name = "label6";
            label6.Size = new Size(152, 25);
            label6.TabIndex = 14;
            label6.Text = "Delivery Location ";
            // 
            // tbxDeliveryAddress
            // 
            tbxDeliveryAddress.Location = new Point(12, 423);
            tbxDeliveryAddress.Name = "tbxDeliveryAddress";
            tbxDeliveryAddress.ReadOnly = true;
            tbxDeliveryAddress.Size = new Size(217, 31);
            tbxDeliveryAddress.TabIndex = 15;
            // 
            // btnPickLocation
            // 
            btnPickLocation.Location = new Point(12, 469);
            btnPickLocation.Name = "btnPickLocation";
            btnPickLocation.Size = new Size(165, 34);
            btnPickLocation.TabIndex = 16;
            btnPickLocation.Text = "Pick from Map";
            btnPickLocation.UseVisualStyleBackColor = true;
            // 
            // tbxCost
            // 
            tbxCost.Location = new Point(238, 90);
            tbxCost.Name = "tbxCost";
            tbxCost.Size = new Size(217, 31);
            tbxCost.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(238, 62);
            label7.Name = "label7";
            label7.Size = new Size(48, 25);
            label7.TabIndex = 18;
            label7.Text = "Cost";
            // 
            // Form1
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 520);
            Controls.Add(label7);
            Controls.Add(tbxCost);
            Controls.Add(btnPickLocation);
            Controls.Add(tbxDeliveryAddress);
            Controls.Add(label6);
            Controls.Add(dtReturned);
            Controls.Add(button1);
            Controls.Add(cmbxCar);
            Controls.Add(dtRented);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(tbxCustomerName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbxCustomerName;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dtRented;
        private ComboBox cmbxCar;
        private Button button1;
        private DateTimePicker dtReturned;
        private Label label6;
        private TextBox tbxDeliveryAddress;
        private Button btnPickLocation;
        private TextBox tbxCost;
        private Label label7;
    }
}
