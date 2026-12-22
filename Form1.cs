namespace CarRentalSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit(object sender, EventArgs e)
        {

            string customerName = tbxCustomerName.Text;
            string dateRent = dtRented.Value.ToString();
            string dateReturn = dtReturned.Value.ToString();
            var carType = cmbxCar.SelectedItem.ToString();

            MessageBox.Show($"Customer Name: {customerName}\n\r" +
                $"Date Rented: {dateRent}\n\r" +
                $"Date Returned: {dateReturn}\n\r" +
                $"Car Type: {carType}\n\r" +
                $"THANK YOU FOR RENTING OUT!");

            

        }
    }
}
