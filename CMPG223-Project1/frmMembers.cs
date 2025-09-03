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
    public partial class frmMembers : Form
    {

        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=\\143.160.81.140\CTX_Redirected_Data$\43252532\Documents\GitHub\CMPG223-Project1\CMPG223-Project1\CMPG223-Project1\MemebersDatabase.mdf;Integrated Security=True";

        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataAdapter adapt;
        DataSet st;
        //private readonly string connectionString = "Data Source=.;Initial Catalog=LibraryDB;Integrated Security=True";
        public frmMembers()
        {
            InitializeComponent();
            LoadMemberGrid();
            LoadComboBoxes();
        }
        

        
        private bool ValidateMemberForm()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhoneNo.Text) ||
                cbxLoaBook.SelectedItem == null ||
                cbxRSVP.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }
            return true;
        }
        private void LoadMemberGrid()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    DataSet ds = new DataSet();

                    string sql = @"SELECT * FROM Members";
                    SqlCommand command = new SqlCommand(sql, conn);

                    //Filling the dataset
                    adapter.SelectCommand = command;
                    adapter.Fill(ds, "Members");

                    //Adding the data into the data grid
                    dgvMembers.DataSource = ds;
                    dgvMembers.DataMember = "Members";

                    //Closing the connection to the database
                    //conn.Close();

                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnAddMember_Click(object sender, EventArgs e)
        {
            
            if (ValidateMemberForm())
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    bool loanBookValue = cbxLoaBook.SelectedItem != null && cbxLoaBook.SelectedItem.ToString() == "Yes";
                    bool rsvpValue = cbxRSVP.SelectedItem != null && cbxRSVP.SelectedItem.ToString() == "Yes";

                    string query = "INSERT INTO Members (FirstName, LastName, Email, Phone_No, Loan_Book, RSVP) " +
                                   "VALUES (@FirstName, @LastName, @Email, @Phone_No, @Loan_Book, @RSVP)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Phone_No", txtPhoneNo.Text);
                    cmd.Parameters.AddWithValue("@Loan_Book", loanBookValue);
                    cmd.Parameters.AddWithValue("@RSVP", rsvpValue);


                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Member added successfully!");
                        LoadMemberGrid();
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
        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhoneNo.Clear();
            cbxLoaBook.SelectedIndex = -1;
            cbxRSVP.SelectedIndex = -1;
        }
        private void LoadComboBoxes()
        {
            cbxLoaBook.Items.Clear();
            cbxLoaBook.Items.AddRange(new string[] { "Yes", "No" });

            cbxRSVP.Items.Clear();
            cbxRSVP.Items.AddRange(new string[] { "Yes", "No" });
        }
          
        
        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 adminForm = new Form1();
            adminForm.Show();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter the First Name of the member to update.");
                return;
            }

            // Get updated values from form
            string firstName = txtFirstName.Text;
            string lastName = txtLastName.Text;
            string email = txtEmail.Text;
            string phoneNo = txtPhoneNo.Text;

            // Convert ComboBox selections to boolean
            bool loanBookValue = cbxLoaBook.SelectedItem != null && cbxLoaBook.SelectedItem.ToString() == "Yes";
            bool rsvpValue = cbxRSVP.SelectedItem != null && cbxRSVP.SelectedItem.ToString() == "Yes";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Update the first member with this FirstName
                string sql = @"
                UPDATE TOP(1) Members
                SET LastName = @LastName,
                    Email = @Email,
                    Phone_No = @Phone_No,
                    Loan_Book = @Loan_Book,
                    RSVP = @RSVP
                WHERE FirstName = @FirstName";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@FirstName", firstName);
                cmd.Parameters.AddWithValue("@LastName", lastName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone_No", phoneNo);
                cmd.Parameters.AddWithValue("@Loan_Book", loanBookValue);
                cmd.Parameters.AddWithValue("@RSVP", rsvpValue);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Member updated successfully.");
                    LoadMemberGrid(); // Refresh DataGridView
                }
                else
                {
                    MessageBox.Show("No member found with that First Name.");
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
                string sql = @"DELETE TOP(1) FROM Members WHERE FirstName = @FirstName";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@FirstName", firstNameToDelete);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Member deleted successfully.");
                    LoadMemberGrid(); // Refresh DataGridView
                }
                else
                {
                    MessageBox.Show("No member found with that First Name.");
                }
            }
        }

        private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore header clicks

            DataGridViewRow row = dgvMembers.Rows[e.RowIndex];

            // Populate text boxes
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtLastName.Text = row.Cells["LastName"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtPhoneNo.Text = row.Cells["Phone_No"].Value.ToString();

            // Populate ComboBoxes (Yes/No)
            cbxLoaBook.Text = Convert.ToBoolean(row.Cells["Loan_Book"].Value) ? "Yes" : "No";
            cbxRSVP.Text = Convert.ToBoolean(row.Cells["RSVP"].Value) ? "Yes" : "No";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cnn = new SqlConnection(connectionString);
                SqlDataAdapter adapter = new SqlDataAdapter();
                DataSet ds = new DataSet();

                string sql = @"SELECT * FROM Members WHERE FirstName LIKE '%" + txtSearch.Text + "%'";

                SqlCommand command = new SqlCommand(sql, cnn);
                //Filling the dataset
                adapter.SelectCommand = command;
                adapter.Fill(ds, "Members");

                //Adding the data into the data grid
                dgvMembers.DataSource = ds;
                dgvMembers.DataMember = "Members";
            }
            catch (SqlException error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void btnLoan_Click(object sender, EventArgs e)
        {
            frmLoanDetails loanForm = new frmLoanDetails();
            loanForm.Show();
        }

        private void cbxLoaBook_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Check LoanBook selection
            if (cbxLoaBook.SelectedItem == null)
            {
                MessageBox.Show("Please select Yes or No for Loan Book.");
                return; // stop further execution
            }

            // Safe conversion to string and boolean
            string loanBookStatus = cbxLoaBook.SelectedItem?.ToString();
            bool loanBookValue = loanBookStatus == "Yes";

            // Message and optionally enable/disable related controls (not the ComboBox itself)
            if (loanBookValue)
            {
                MessageBox.Show("You have chosen to loan a book.");
                // Example: enable a dependent ComboBox with available books
                // cbxAvailableBooks.Enabled = true;
            }
            else
            {
                MessageBox.Show("You have chosen not to loan a book.");
                // Example: disable dependent ComboBox
                // cbxAvailableBooks.Enabled = false;
            }

            // Check RSVP selection
            if (cbxRSVP.SelectedItem == null)
            {
                MessageBox.Show("Please select Yes or No for RSVP.");
                return;
            }

            // Convert RSVP ComboBox to boolean safely
            bool rsvpValue = cbxRSVP.SelectedItem?.ToString() == "Yes";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmMembers_Load(object sender, EventArgs e)
        {

        }
    }
}
