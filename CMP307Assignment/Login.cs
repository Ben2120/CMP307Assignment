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
            String password = userpassword.Text;
            
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please ensure you have entered an email address and password.");
                return;
            }

            if (System.Text.Encoding.UTF8.GetByteCount(password) > 72)
            {
                MessageBox.Show("There has been an incorrect email or password inputted.");
                return;
            }

            //This gets the hashed password which has been stored in the database.
            string query = @"SELECT HashedPassword FROM ATS.EMPLOYEES WHERE Email = @Email";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))

                    {
                        command.Parameters.Add("@Email", SqlDbType.NVarChar, 255).Value = email;

                        object userresult = command.ExecuteScalar();

                        //This is where the check happens to ensure the employee account actually exists.
                        if (userresult == null || userresult == DBNull.Value)
                        {
                            MessageBox.Show("The email address or password which you inputted is incorrect. Please try again.");

                            userpassword.Clear();
                            return;
                        }

                        string hashedpassword = userresult.ToString();

                        //Ensures the password matches the hash.
                        bool correctpassword = BCrypt.Net.BCrypt.Verify(password, hashedpassword);

                        if (!correctpassword)
                        {
                            MessageBox.Show("There has been an incorrect email or password inputted.");

                            userpassword.Clear();
                            return;
                        }
                    }
                }

                //This ensures that access is only allowed after email and password authentication is complete.
                MessageBox.Show("You are now logged in.");

                userpassword.Clear();

                this.Hide();

                using (HomePage mainMenu = new HomePage())
                {
                    mainMenu.ShowDialog();
                }

                this.Close();
            }

            catch (SqlException)
            {
                MessageBox.Show(
                    "There has been an error within the database, please try again.");
            }
        }
    }
}
