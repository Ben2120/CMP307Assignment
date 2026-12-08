//all libraries required for programme
using Microsoft.VisualBasic;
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
using System.Xml.Linq;

namespace CMP307Assignment
{
    public partial class EditSoftware : Form
    {
        //Ensures that there is communication with the database
        string connectionString = @"Server = tolmount.abertay.ac.uk; Database = mssql2403393; User Id = mssql2403393; Password = gKL5hCw3Gs; Encrypt = True; TrustServerCertificate = True;";

        private int selectedSoftwareID;

        public EditSoftware()
        {
            InitializeComponent();
        }

        public EditSoftware(int softwarebeingupdated) : this()
        {
            selectedSoftwareID = softwarebeingupdated;
            loadsoftwaredetails();
        }

        //This ensures that the software data which was searched for in the view software interface is displayed correctly in this form.
        private void loadsoftwaredetails()
        {
            string query = @"SELECT * FROM ATS.SOFTWARE WHERE SoftwareID = @SoftwareID";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@SoftwareID", SqlDbType.Int).Value = selectedSoftwareID;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            
                            //This ensures that the data from the database gets inserted into the correct text boxes for the user to see. 
                            if (reader.Read())
                            {
                                softwareID.Text = reader["SoftwareID"].ToString();

                                OperatingSystemName.Text = reader["OSName"].ToString();

                                OperatingSystemVersion.Text = reader["OSVersion"].ToString();

                                OperatingSystemManufacturer.Text = reader["OSManufacturer"].ToString();

                                if (reader["DateAdded"] != DBNull.Value)
                                {
                                    dateadded.Value = Convert.ToDateTime(reader["DateAdded"]);
                                }

                                softwareID.ReadOnly = true;
                            }

                            //If the data cannot be accessed, an error message is displayed.
                            else
                            {
                                MessageBox.Show("The software data which was searched for could not be found.");

                                savebutton.Enabled = false;
                            }
                        }
                    }
                }
            }

            catch (SqlException ex)
            {
                MessageBox.Show("There was a database error - " + ex.Message);

                savebutton.Enabled = false;
            }
        }

        //This is for the exit button
        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //Updates the software data which was previously in the database with the new data which has been altered by the user.
        private void savebutton_Click(object sender, EventArgs e)
        {
            //Ensures that there will be no blank fields in the database table.
            if (string.IsNullOrWhiteSpace(OperatingSystemName.Text) || string.IsNullOrWhiteSpace(OperatingSystemVersion.Text) || string.IsNullOrWhiteSpace(OperatingSystemManufacturer.Text))
            {
                MessageBox.Show("Please ensure all software asset data has been entered correctly.");
                return;
            }

            DialogResult result = MessageBox.Show("Please confirm if you would like these changes to be saved.", "Confirm the software asset data update.", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            string query = @"UPDATE ATS.SOFTWARE SET OSName = @OSName, OSVersion = @OSVersion, OSManufacturer = @OSManufacturer, DateAdded = @DateAdded WHERE SoftwareID = @SoftwareID";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    connection.Open();

                    //This is the part where data is added to the correct fields in the database from the text boxes in the interface.
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@SoftwareID", SqlDbType.Int).Value = selectedSoftwareID;
                        command.Parameters.Add("@OSName", SqlDbType.NVarChar, 200).Value = OperatingSystemName.Text.Trim();
                        command.Parameters.Add("@OSVersion", SqlDbType.NVarChar, 200).Value = OperatingSystemVersion.Text.Trim();
                        command.Parameters.Add("@OSManufacturer", SqlDbType.NVarChar, 200).Value = OperatingSystemManufacturer.Text.Trim();
                        command.Parameters.Add("@DateAdded", SqlDbType.Date).Value = dateadded.Value.Date;

                        //This sets up a variable to calculate if any changes have been made.
                        int rowsaffected = command.ExecuteNonQuery();

                        //If any changes have been made then a message box ensures the user is aware of the changes being saved.
                        if (rowsaffected > 0)
                        {
                            MessageBox.Show("The software asset data has been updated correctly.");

                            this.Close();
                        }

                        //If no data is updated then a message displays.
                        else
                        {
                            MessageBox.Show("The software asset data was not updated.");
                        }
                    }
                }
            }

            //If there is a database or a connection error this message will display.
            catch (SqlException ex)
            {
                MessageBox.Show("There was a database error - " + ex.Message);
            }
        }
    }
}
