using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class LocationPickerForm : Form
    {
        public LocationPickerForm()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
