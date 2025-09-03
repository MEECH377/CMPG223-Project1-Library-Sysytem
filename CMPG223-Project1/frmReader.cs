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
    public partial class frmReader : Form
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=\\143.160.81.140\CTX_Redirected_Data$\43252532\Documents\GitHub\CMPG223-Project1\CMPG223-Project1\CMPG223-Project1\ReaderDatabase.mdf;Integrated Security=True";
        public frmReader()
        {
            InitializeComponent();
            LoadComboBox();
            ValidateReaderForm();
            LoadReaderGrid();
        }
        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhoneNo.Clear();
            cbxAvilable.SelectedIndex = -1;
        }
        private void LoadComboBox()
        {
            cbxAvilable.Items.Clear();
            cbxAvilable.Items.AddRange(new string[] { "Yes", "No" });
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateReaderForm())
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    bool bookAvilable = cbxAvilable.SelectedItem != null && cbxAvilable.SelectedItem.ToString() == "Yes";


                    string query = "INSERT INTO Readers (FirstName, LastName, Phone_No, Email, Available) " +
                                   "VALUES (@FirstName, @LastName, @Phone_No, @Email, @Available)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@Phone_No", txtPhoneNo.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Available", bookAvilable);


                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Member added successfully!");
                        LoadReaderGrid();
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
        private bool ValidateReaderForm()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtPhoneNo.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                cbxAvilable.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }
            return true;
        }
        private void LoadReaderGrid()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    DataSet ds = new DataSet();

                    string sql = @"SELECT * FROM Readers";
                    SqlCommand command = new SqlCommand(sql, conn);

                    //Filling the dataset
                    adapter.SelectCommand = command;
                    adapter.Fill(ds, "Readers");

                    //Adding the data into the data grid
                    dgvReader.DataSource = ds;
                    dgvReader.DataMember = "Readers";

                    //Closing the connection to the database
                    //conn.Close();

                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter the First Name of the Reader to update.");
                return;
            }

            // Get updated values from form
            string firstName = txtFirstName.Text;
            string lastName = txtLastName.Text;
            string phoneNo = txtPhoneNo.Text;
            string email = txtEmail.Text;
            // Convert ComboBox selections to boolean
            bool available = cbxAvilable.SelectedItem != null && cbxAvilable.SelectedItem.ToString() == "Yes";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // Update the first member with this FirstName
                string sql = @"
                UPDATE TOP(1) Readers
                SET LastName = @LastName,
                    Phone_No = @Phone_No,
                    Email = @Email,
                    Available = @Available
                WHERE FirstName = @FirstName";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@FirstName", firstName);
                cmd.Parameters.AddWithValue("@LastName", lastName);
                cmd.Parameters.AddWithValue("@Phone_No", phoneNo);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Available", available);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Reader updated successfully.");
                    LoadReaderGrid(); // Refresh DataGridView
                }
                else
                {
                    MessageBox.Show("No reader found with that First Name.");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter a First Name to delete.");
                return;
            }

            string firstNameToDelete = txtFirstName.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Delete the first member matching the first name
                string sql = @"DELETE TOP(1) FROM Readers WHERE FirstName = @FirstName";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@FirstName", firstNameToDelete);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Reader deleted successfully.");
                    LoadReaderGrid(); // Refresh DataGridView
                }
                else
                {
                    MessageBox.Show("No reader found with that First Name.");
                }
            }
        }

        private void dgvReader_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header clicks

            DataGridViewRow row = dgvReader.Rows[e.RowIndex];

            // Populate text boxes
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtLastName.Text = row.Cells["LastName"].Value.ToString();
            txtPhoneNo.Text = row.Cells["Phone_No"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            // Populate ComboBoxes (Yes/No)
            cbxAvilable.Text = Convert.ToBoolean(row.Cells["Available"].Value) ? "Yes" : "No";
        }

        private void cbxAvilable_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Check LoanBook selection
            if (cbxAvilable.SelectedItem == null)
            {
                MessageBox.Show("Please select Yes or No for Loan Book.");
                return; // stop further execution
            }

            // Safe conversion to string and boolean
            string availBookStatus = cbxAvilable.SelectedItem?.ToString();
            bool availBookValue = availBookStatus == "Yes";

            // Message and optionally enable/disable related controls (not the ComboBox itself)
            if (availBookValue)
            {
                MessageBox.Show("Your book is available.");
            }
            else
            {
                MessageBox.Show("Your book is not avialable");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            try
            {
                SqlConnection cnn = new SqlConnection(connectionString);
                SqlDataAdapter adapter = new SqlDataAdapter();
                DataSet ds = new DataSet();

                string sql = @"SELECT * FROM Readers WHERE FirstName LIKE '%" + txtSearch.Text + "%'";

                SqlCommand command = new SqlCommand(sql, cnn);
                //Filling the dataset
                adapter.SelectCommand = command;
                adapter.Fill(ds, "Readers");

                //Adding the data into the data grid
                dgvReader.DataSource = ds;
                dgvReader.DataMember = "Readers";
            }
            catch (SqlException error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            frmEvents eventsForm = new frmEvents();
            eventsForm.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 adminForm = new Form1();
            adminForm.Show();
        }

        private void frmReader_Load(object sender, EventArgs e)
        {
            
        }
    }
}
