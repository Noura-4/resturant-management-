using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class MenuForm : Form
    {
        // مسار قاعدة البيانات الخاص بكِ
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\noura\source\repos\WindowsFormsApp1\WindowsFormsApp1\RestaurantDB.mdf;Integrated Security=True";

        public MenuForm()
        {
            InitializeComponent();
        }

        // دالة جلب البيانات
        private void LoadMenu()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM tbMenu";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMenu.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading: " + ex.Message);
            }
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            LoadMenu();
        }

        // زر الإضافة (تم إكمال الكود الناقص)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = "INSERT INTO tbMenu (MealName, Price) VALUES (@name, @price)";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtMeal.Text); // تأكدي أن اسمه txtMealName
                        cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Meal Added!");
                LoadMenu();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // زر التعديل
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = "UPDATE tbMenu SET Price = @price WHERE MealName = @name";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtMeal.Text);
                        cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0) MessageBox.Show("Meal Updated!");
                        else MessageBox.Show("Meal not found!");
                    }
                }
                LoadMenu();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // ميزة الضغط على الجدول (تم تصحيح تداخل الدوال)
        private void DgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMenu.Rows[e.RowIndex];
                txtMeal.Text = row.Cells["MealName"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            // هنا تفتحين الـ Main Form إذا أردتِ
        }

        // بقية الدوال الفارغة لمنع أخطاء الـ Designer
        private void label2_Click(object sender, EventArgs e) { }
        private void txtCustomerName_TextChanged(object sender, EventArgs e) { }
        private void txtMealName_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // 1. التأكد أن مربع الاسم ليس فارغاً
            if (string.IsNullOrEmpty(txtMeal.Text))
            {
                MessageBox.Show("Please select a meal from the table first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. رسالة تأكيد (للحماية)
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this meal?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();

                        // 3. أمر الحذف البرمجي (SQL Delete)
                        string sql = "DELETE FROM tbMenu WHERE MealName = @name";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@name", txtMeal.Text);

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Meal Deleted Successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Meal not found in database!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }

                    // 4. تنظيف المربعات وتحديث الجدول
                    txtMeal.Clear();
                    txtPrice.Clear();
                    LoadMenu();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }
    }
}