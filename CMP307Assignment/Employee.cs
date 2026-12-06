//all libraries required for programme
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

namespace CMP307Assignment
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
        }

        private void Employee_Load(object sender, EventArgs e)
        {
            LoadDepartments();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EditEmployee_Click(object sender, EventArgs e)
        {
            ViewEmployee View_Employeeform = new ViewEmployee();
            View_Employeeform.ShowDialog();
        }

        //this allows for employee data to be inserted and saved in the database
        //Included is also the necessary statements for implementing a password hasher which ensures the password which is inputted by the user gets hashed before stored into the database.
        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server = tolmount.abertay.ac.uk; Database = mssql2403393; User Id = mssql2403393; Password = gKL5hCw3Gs; Encrypt = True; TrustServerCertificate = True;";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Connection to database has failed - " + ex.Message);
            }

            string password = employeepassword.Text;

            //Ensures the password text box has been filled and not left blank by the user.
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please ensure you have entered a password.");
                return;
            }

            //Ensures password is longer than 8 characters 
            if (password.Length < 8)
            {
                MessageBox.Show("Please ensure you have entered a password which is at least 8 characters long.");
                return;
            }

            //Ensures password is not too long
            if (System.Text.Encoding.UTF8.GetByteCount(password) > 72)
            {
                MessageBox.Show("Please ensure you have inputted a shorter password.");
                return;
            }

            string hashedpassword = BCrypt.Net.BCrypt.HashPassword(password, 12);

            //This is the insert string which ensures the appropriate values get inserted into the correct fields within the table.
            string query = @"INSERT INTO ATS.EMPLOYEES (EmployeeID, FirstName, LastName, Email, DepartmentID, HashedPassword) OUTPUT INSERTED.EmployeeID VALUES (@EmployeeID, @FirstName, @LastName, @Email, @DepartmentID, @PasswordHash)";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))

                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@EmployeeID", employeeID.Text);
                        command.Parameters.AddWithValue("@FirstName", firstname.Text);
                        command.Parameters.AddWithValue("@LastName", lastname.Text);
                        command.Parameters.AddWithValue("@Email", email.Text);
                        command.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = Convert.ToInt32(Departmentsbox.SelectedValue);
                        command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 255).Value = hashedpassword;

                        connection.Open();

                        command.ExecuteNonQuery();

                        MessageBox.Show("Employee has been saved.\n");

                        if (Departmentsbox.SelectedIndex == -1)
                        {
                            MessageBox.Show("Please select a department in the box.");
                            return;
                        }

                        employeepassword.Clear();

                    }
                }
            }

            catch (Exception ex)

            {
                MessageBox.Show("There was an error saving this employee - " + ex.Message);
            }
        }

        //this makes sure the departments which are available to select are displayed in the drop box which are also connected to the department identification number to ensure they can be linked with employees.
        private void LoadDepartments()
        {
            string query = @"SELECT DepartmentID, DepartmentName FROM ATS.DEPARTMENTS ORDER BY DepartmentName";
            string connectionString = @"Server = tolmount.abertay.ac.uk; Database = mssql2403393; User Id = mssql2403393; Password = gKL5hCw3Gs; Encrypt = True; TrustServerCertificate = True;";

            try

            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable departments = new DataTable();

                        adapter.Fill(departments);

                        Departmentsbox.DataSource = departments;

                        Departmentsbox.DisplayMember = "DepartmentName";

                        Departmentsbox.ValueMember = "DepartmentID";

                        Departmentsbox.SelectedIndex = -1;

                        Departmentsbox.DropDownStyle = ComboBoxStyle.DropDownList;
                    }
                }
            }

            catch (SqlException ex)

            {
                MessageBox.Show("There was an error loading this employee" + ex.Message);
            }
        }

        private void password_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
