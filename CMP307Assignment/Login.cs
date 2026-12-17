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
    public partial class Login : Form
    {

        //Ensuring the connection between the software and the database is secure.
        string connectionString = @"Server = tolmount.abertay.ac.uk; Database = mssql2403393; User Id = mssql2403393; Password = gKL5hCw3Gs; Encrypt = True; TrustServerCertificate = True;";

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }


        //exit button
        private void homebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //This is the function where the user enters their email address and password.
        //It ensures that error handling is at a high standard and does not allow access to the system unless the user is correctly authenticated. 
        private void loginbutton_Click(object sender, EventArgs e)
        {
          
            string email = emailaddress.Text.Trim();
            string password = userpassword.Text;

            //Makes sure that all the fields have been entered.
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please ensure you have entered an email address and password.");
                return;
            }

            if (email.Length > 255 || System.Text.Encoding.UTF8.GetByteCount(password) > 72)
            {
                MessageBox.Show("The email address or password is incorrect.");
                userpassword.Clear();
                return;
            }

            //This gets the employee details which correspond with the inputted email.
            string query = @"SELECT e.EmployeeID, e.HashedPassword, d.DepartmentName FROM ATS.EMPLOYEES e INNER JOIN ATS.DEPARTMENTS d ON e.DepartmentID = d.DepartmentID WHERE e.Email = @Email";

            //This makes sure the application has access to the employee's details, ready for authentication.
            int employeeID;
            string department;
            string hashedpassword;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Email", SqlDbType.NVarChar, 255).Value = email;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            //Ensures that the employee details are located in the database.
                            if (!reader.Read() || reader["HashedPassword"] == DBNull.Value || reader["DepartmentName"] == DBNull.Value)

                            {
                                MessageBox.Show("The email address or password is incorrect.");
                                userpassword.Clear();
                                return;
                            }

                            //This reads the information which is in the database.
                            employeeID = Convert.ToInt32(reader["EmployeeID"]);

                            department = reader["DepartmentName"].ToString().Trim();

                            hashedpassword = reader["HashedPassword"].ToString();

                            //This makes sure that the login does not commence if accounts share the same email.
                            if (reader.Read())
                            {
                                MessageBox.Show("Unable to authenticate this account.");
                                userpassword.Clear();
                                return;
                            }
                        }
                    }
                }

                //Ensures that the password which has been entered matches the hashed version on the database.
                bool correctpassword = BCrypt.Net.BCrypt.Verify(password, hashedpassword);

                if (!correctpassword)
                {
                    MessageBox.Show("The email address or password is not correct.");
                    userpassword.Clear();
                    return;
                }

                //Makes sure the employee's details are stored after the correct login.
                Currentusersession.Login(employeeID, department);

                MessageBox.Show("You are now logged in.");

                userpassword.Clear();

                this.Hide();

                try
                {
                    using (HomePage mainMenu = new HomePage())
                    {
                        mainMenu.ShowDialog();
                    }
                }

                finally
                {
                    //After the homepage is closed, the permissions get cleared to ensure no other user can access an IT employee's functionality.
                    Currentusersession.Logout();
                    this.Close();
                }
            }

                catch (SqlException)
                {
                    MessageBox.Show("There has been an error within the database, please try again.");
                }

        }
    }
}
