using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ReservationForm : Form
    {
        // سيفنا القاطع: المسار الجديد مع تعويذة Initial Catalog لتخطي الخطأ
        string connectionString =
    @"Data Source=(LocalDB)\MSSQLLocalDB;" +
    @"AttachDbFilename=|DataDirectory|\NouraDB.mdf;" +
    @"Integrated Security=True";

        public ReservationForm()
        {
            InitializeComponent();
        }

        private void ReservationForm_Load(object sender, EventArgs e)
        {
            ForgeTableInFire(); // استدعاء دالة بناء الجدول السحرية أولاً
            LoadReservations(); // ثم جلب البيانات
        }

        private void ForgeTableInFire()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string autoCreateSql = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='tbReservations' and xtype='U')
                        BEGIN
                            CREATE TABLE [dbo].[tbReservations] (
                                [Id]           INT           IDENTITY (1, 1) NOT NULL,
                                [CustomerName] NVARCHAR (50) NOT NULL,
                                [TableNumber]  INT           NOT NULL,
                                [ResDate]      NVARCHAR (50) NOT NULL,
                                PRIMARY KEY CLUSTERED ([Id] ASC)
                            );
                        END";

                    using (SqlCommand cmd = new SqlCommand(autoCreateSql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("مشكلة في بناء الجدول التلقائي: \n" + ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

     
        private void LoadReservations()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbReservations", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvReservations.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("لا يمكن تحميل الحجوزات: " + ex.Message);
            }
        }

 
        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text == "" || txtTableNumber.Text == "" || txtResDate.Text == "")
            {
                MessageBox.Show("Please fill all fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = "INSERT INTO tbReservations (CustomerName, TableNumber, ResDate) VALUES (@name, @table, @date)";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
                        cmd.Parameters.AddWithValue("@table", Convert.ToInt32(txtTableNumber.Text));
                        cmd.Parameters.AddWithValue("@date", txtResDate.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Table Assigned Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadReservations();
            }
            catch (Exception ex) { MessageBox.Show("Error assigning table: " + ex.Message); }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text == "")
            {
                MessageBox.Show("Please select a reservation to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = "UPDATE tbReservations SET TableNumber = @table, ResDate = @date WHERE CustomerName = @name";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
                        cmd.Parameters.AddWithValue("@table", Convert.ToInt32(txtTableNumber.Text));
                        cmd.Parameters.AddWithValue("@date", txtResDate.Text);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0) MessageBox.Show("Reservation Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else MessageBox.Show("Customer not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                LoadReservations();
            }
            catch (Exception ex) { MessageBox.Show("Error updating: " + ex.Message); }
        }

      
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text == "")
            {
                MessageBox.Show("Please select a reservation to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to cancel this reservation?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string sql = "DELETE FROM tbReservations WHERE CustomerName = @name";
                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Reservation Cancelled!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadReservations();
                }
                catch (Exception ex) { MessageBox.Show("Error deleting: " + ex.Message); }
            }
        }

 
        private void dgvReservations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvReservations.Rows[e.RowIndex];
                txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
                txtTableNumber.Text = row.Cells["TableNumber"].Value.ToString();
                txtResDate.Text = row.Cells["ResDate"].Value.ToString();
            }
        }


        private void ClearFields()
        {
            txtCustomerName.Clear();
            txtTableNumber.Clear();
            txtResDate.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm main = new MainForm();
            main.Show();
            this.Hide();
        }
    }
}