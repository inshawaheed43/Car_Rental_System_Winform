namespace CarRentalSystem
{
    partial class LocationPickerForm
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
            panelBottom = new Panel();
            lblAddress = new Label();
            btnConfirm = new Button();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(btnConfirm);
            panelBottom.Controls.Add(lblAddress);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 27);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(555, 238);
            panelBottom.TabIndex = 0;
            // 
            // lblAddress
            // 
            lblAddress.Location = new Point(15, 11);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(298, 23);
            lblAddress.TabIndex = 0;
            lblAddress.Text = "Click on the map to select  location";
            lblAddress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnConfirm
            // 
            btnConfirm.Dock = DockStyle.Bottom;
            btnConfirm.Location = new Point(0, 204);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(555, 34);
            btnConfirm.TabIndex = 17;
            btnConfirm.Text = "Confirm Location";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // LocationPickerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(555, 265);
            Controls.Add(panelBottom);
            Name = "LocationPickerForm";
            Text = "LocationPickerForm";
            panelBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelBottom;
        private Label lblAddress;
        private Button btnConfirm;
    }
}