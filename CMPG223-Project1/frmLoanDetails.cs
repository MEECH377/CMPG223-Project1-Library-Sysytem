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
    public partial class frmLoanDetails : Form
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=\\143.160.81.140\CTX_Redirected_Data$\43252532\Documents\GitHub\CMPG223-Project1\CMPG223-Project1\CMPG223-Project1\LoanDatabase.mdf;Integrated Security=True";
        public frmLoanDetails()
        {
            InitializeComponent();
            ValidateLoanForm();
            LoadLoanGrid();
        }

        private void LoadLoanGrid()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    DataSet ds = new DataSet();

                    string sql = @"SELECT * FROM Loan_Details";
                    SqlCommand command = new SqlCommand(sql, conn);

                    //Filling the dataset
                    adapter.SelectCommand = command;
                    adapter.Fill(ds, "Loan_Details");

                    //Adding the data into the data grid
                    dgvLoan.DataSource = ds;
                    dgvLoan.DataMember = "Loan_Details";

                    //Closing the connection to the database
                    //conn.Close();

                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private bool ValidateLoanForm()
        {
            if (string.IsNullOrWhiteSpace(txtDateLoaned.Text) ||
                string.IsNullOrWhiteSpace(txtDueDate.Text) ||
                string.IsNullOrWhiteSpace(txtStatus.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }
            return true;
        }
        private void ClearForm()
        {
            txtDateLoaned.Clear();
            txtDueDate.Clear();
            txtStatus.Clear();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateLoanForm())
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Loan_Details (Date_Loaned, Due_Date, Status) " +
                                   "VALUES (@Date_Loaned, @Due_Date, @Status)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Date_Loaned", txtDateLoaned.Text);
                    cmd.Parameters.AddWithValue("@Due_Date", txtDueDate.Text);
                    cmd.Parameters.AddWithValue("@Status", txtStatus.Text);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Loan added successfully!");
                        LoadLoanGrid();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
                //LoadMemberGrid();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDateLoaned.Text))
            {
                MessageBox.Show("Please enter the First Name of the Author to update.");
                return;
            }

            // Get updated values from form
            string dateLoaned = txtDateLoaned.Text;
            string dueDate = txtDueDate.Text;
            string status = txtStatus.Text; ;


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Update the first member with this FirstName
                string sql = @"
                UPDATE TOP(1) Loan_Details
                SET Due_Date = @Due_Date,
                    Status = @Status
                WHERE Date_Loaned = @Date_Loaned";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Date_Loaned", dateLoaned);
                cmd.Parameters.AddWithValue("@Due_Date", dueDate);
                cmd.Parameters.AddWithValue("@Status", status);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Loan update successfully.");
                    LoadLoanGrid(); // Refresh DataGridView
                }
                else
                {
                    MessageBox.Show("No Loan was made on this date.");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDateLoaned.Text))
            {
                MessageBox.Show("Please enter a Date Loaned to delete.");
                return;
            }

            string dateLoanedToDelete = txtDateLoaned.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Delete the first member matching the first name
                string sql = @"DELETE TOP(1) FROM Loan_Details WHERE Date_Loaned = @Date_Loaned";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Date_Loaned", dateLoanedToDelete);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Loan deleted successfully.");
                    LoadLoanGrid(); // Refresh DataGridView
                }
                else
                {
                    MessageBox.Show("No Loan was made on this date.");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 adminForm = new Form1();
            adminForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dgvLoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header clicks

            DataGridViewRow row = dgvLoan.Rows[e.RowIndex];

            // Populate text boxes
            txtDateLoaned.Text = row.Cells["Date_Loaned"].Value.ToString();
            txtDueDate.Text = row.Cells["Due_Date"].Value.ToString();
            txtStatus.Text = row.Cells["Status"].Value.ToString();
        }
    }
}
