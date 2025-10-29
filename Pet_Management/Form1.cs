using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pet_Management
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;database=petmanagement;userid=root;password=RABI;";

        public Form1()
        {
            InitializeComponent();
            LoadData(); 
        }

        // ✅ READ (Load data to DataGridView)
        private void LoadData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("server=localhost;database=petmanagement;userid=root;password= RABI;"))
                {
                    conn.Open();
                    string sql = "SELECT * FROM pets";
                    using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Database Error: " + ex.Message);
            }
        }
        //Create
        private void btnCreate_Click_1(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO pets (name, type, age) VALUES (@n, @t, @a)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@t", txtType.Text);
                    cmd.Parameters.AddWithValue("@a", txtAge.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("✅ Pet added successfully!");
            ClearFields();
            LoadData();
        }
        //Read
        private void btnRead_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }

        //Update
        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show(" Enter Pet ID to update.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE pets SET name=@n, type=@t, age=@a WHERE id=@id";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@t", txtType.Text);
                    cmd.Parameters.AddWithValue("@a", txtAge.Text);
                    cmd.Parameters.AddWithValue("@id", txtID.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Pet updated successfully!");
            ClearFields();
            LoadData();
        }

        //Delete
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show(" Enter Pet ID to delete.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM pets WHERE id=@id";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtID.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show(" Pet deleted successfully!");
            ClearFields();
            LoadData();
        }


        // ✅ Clear all textboxes
        private void ClearFields()
        {
            txtID.Text = "";
            txtName.Text = "";
            txtType.Text = "";
            txtAge.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtID.Text = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString();
            txtName.Text = dataGridView1.Rows[e.RowIndex].Cells["Name"].Value.ToString();
            txtType.Text = dataGridView1.Rows[e.RowIndex].Cells["Type"].Value.ToString();
            txtAge.Text = dataGridView1.Rows[e.RowIndex].Cells["Age"].Value.ToString();
        }
    }
}
