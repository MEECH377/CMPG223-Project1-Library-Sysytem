using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CMPG223_Project1
{
    public partial class frmEvents : Form
    {
        string connStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=\\143.160.81.140\CTX_Redirected_Data$\43252532\Documents\GitHub\CMPG223-Project1\CMPG223-Project1\CMPG223-Project1\EventDatabase.mdf;Integrated Security=True";
        SqlConnection conn;
        public frmEvents()
        {
            InitializeComponent();
            LoadEvents();
        }

        private void dgvEvents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEvents.Rows[e.RowIndex].Cells["Date"].Value != null)
            {
                txtDate.Text = dgvEvents.Rows[e.RowIndex].Cells["Date"].Value.ToString();
                txtBook.Text = dgvEvents.Rows[e.RowIndex].Cells["Book"].Value.ToString();
                txtAttendees.Text = dgvEvents.Rows[e.RowIndex].Cells["Attendees"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            conn = new SqlConnection(connStr);
            try
            {
                conn.Open();
                string query = "INSERT INTO Events (Date, Book, Attendees) VALUES (@Date, @Book, @Attendees)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Date", DateTime.Parse(txtDate.Text));
                cmd.Parameters.AddWithValue("@Book", txtBook.Text);
                cmd.Parameters.AddWithValue("@Attendees", int.Parse(txtAttendees.Text));

                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Event inserted successfully!");
                LoadEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert failed: " + ex.Message);
                conn.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            conn = new SqlConnection(connStr);
            try
            {
                conn.Open();
                string query = "UPDATE Events SET Date=@Date, Attendees=@Attendees WHERE Book=@Book";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Date", DateTime.Parse(txtDate.Text));
                cmd.Parameters.AddWithValue("@Book", txtBook.Text);
                cmd.Parameters.AddWithValue("@Attendees", int.Parse(txtAttendees.Text));

                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Event updated successfully!");
                LoadEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
                conn.Close();
            }
        }
        private void LoadEvents()
        {
            conn = new SqlConnection(connStr);
            try
            {

                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Events", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEvents.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading events: " + ex.Message);
                conn.Close();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            conn = new SqlConnection(connStr);
            try
            {
                conn.Open();
                string query = "DELETE FROM Events WHERE Book=@Book";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Book", txtBook.Text);

                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Event deleted successfully!");
                LoadEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
                conn.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 adminForm = new Form1();
            adminForm.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
