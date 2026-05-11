using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class OrderForm : Form
    {
        public OrderForm()
        {
            InitializeComponent();
        }

        
        private void btnSave_Click(object sender, EventArgs e)
        {
            // التحقق من الحقول
            if (txtCustomerName.Text == "" ||
                txtMealName.Text == "" ||
                txtQuantity.Text == "" ||
                txtPrice.Text == "")
            {
                MessageBox.Show("Please fill in all fields!");
                return;
            }

            try
            {
                int quantity = Convert.ToInt32(txtQuantity.Text);
                decimal price = Convert.ToDecimal(txtPrice.Text);
                decimal totalPrice = quantity * price;

                string connectionString =
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\noura\source\repos\WindowsFormsApp1\WindowsFormsApp1\RestaurantDB.mdf;Integrated Security=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "INSERT INTO tbOrders (CustomerName, MealName, Quantity, Price, TotalPrice) " +
                        "VALUES (@customer, @meal, @qty, @price, @total)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@customer", txtCustomerName.Text);
                        cmd.Parameters.AddWithValue("@meal", txtMealName.Text);
                        cmd.Parameters.AddWithValue("@qty", quantity);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@total", totalPrice);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Order Saved Successfully!");

                // تنظيف الحقول
                txtCustomerName.Clear();
                txtMealName.Clear();
                txtQuantity.Clear();
                txtPrice.Clear();

                // تحديث القريد
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        private void LoadOrders()
        {
            try
            {
                string connectionString =
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\noura\source\repos\WindowsFormsApp1\WindowsFormsApp1\RestaurantDB.mdf;Integrated Security=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT * FROM tbOrders";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // الربط الصحيح مع القريد
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        
        private void OrderForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void txtCustomerName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            
            MainForm main = new MainForm();

           
            main.Show();

            
            this.Hide();
        }
    }
}