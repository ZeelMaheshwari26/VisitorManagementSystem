using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace VisitorManagementSystem
{
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=LAPTOP-QHPLUJJL\\SQLEXPRESS;Initial Catalog=visitorDB;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO visitor_info (Name, Phone, Purpose, VisitorTime) VALUES (@Name, @Phone, @Purpose, @Time)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Purpose", txtPurpose.Text);
                    cmd.Parameters.AddWithValue("@Time", DateTime.Now);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Visitor Added Successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM visitor_info";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvVisitors.DataSource = dt;
            }
        }

        private void btnAdd_Click1(object sender, EventArgs e)
        {
            try
            {

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO visitor_info (Name, Phone, Purpose, VisitorTime) VALUES (@Name, @Phone, @Purpose, @Time)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Purpose", txtPurpose.Text);
                    cmd.Parameters.AddWithValue("@Time", DateTime.Now);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Visitor Added Successfully!");

                    // clear fields
                    txtName.Text = "";
                    txtPhone.Text = "";
                    txtPurpose.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvVisitors.SelectedRows.Count > 0)
                {
                    
                    DialogResult result = MessageBox.Show("Are you sure you want to delete this visitor?", "Confirm", MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                    {
                        int id = Convert.ToInt32(dgvVisitors.SelectedRows[0].Cells["Id"].Value);

                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            string query = "DELETE FROM visitor_info WHERE Id = @Id";

                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@Id", id);

                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();

                            MessageBox.Show("Visitor Deleted Successfully!");

                            
                            btnView_Click(null, null);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a row to delete!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
