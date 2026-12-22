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
            try
            {
                string customerName = tbxCustomerName.Text;
                var dateRent = dtRented.Value;
                var dateReturn = dtReturned.Value;
                var carType = cmbxCar.SelectedItem.ToString();
                double cost = Convert.ToDouble(tbxCost.Text);
                var isValid = true;
                var errMessage = "";


                if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(carType))
                {
                    isValid = false;

                    errMessage += "Please enter the missing data\n\r";
                }

                if (dateRent > dateReturn)
                {
                    isValid = false;
                    errMessage += "Illegal date selection!\n\r";
                }

                if (isValid)
                {
                    MessageBox.Show($"Customer Name: {customerName}\n\r" +
                  $"Date Rented: {dateRent}\n\r" +
                  $"Date Returned: {dateReturn}\n\r" +
                  $"Car Type: {carType}\n\r" +
                  $"Car Cost: {cost}\n\r" +
                  $"THANK YOU FOR RENTING OUT!");
                }
                else
                {
                    MessageBox.Show(errMessage);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                //throw; 
            }
           



          

            

        }
    }
}
