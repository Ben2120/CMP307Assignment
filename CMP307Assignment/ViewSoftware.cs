//all libraries required for programme
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CMP307Assignment
{
    public partial class ViewSoftware : Form
    {
        string connectionString = @"Server = tolmount.abertay.ac.uk; Database = mssql2403393; User Id = mssql2403393; Password = gKL5hCw3Gs; Encrypt = True; TrustServerCertificate = True;";

        private int? selectedSoftwareID = null;

        private DataTable softwareresults = new DataTable();

        public ViewSoftware()
        {
            InitializeComponent();
            Softwarepermissions();
        }

        //This ensures that only IT employees can manage selected software assets
        private void Softwarepermissions()
        {
            bool authorised = Currentusersession.IsLoggedIn && Currentusersession.Checkforadmin && selectedSoftwareID.HasValue;

            editsoftware.Enabled = authorised;
            DeleteSoftware.Enabled = authorised;
            Vulnerabilitychecker.Enabled = authorised;
            linkingtosoftware.Enabled = authorised;
        }

        //this is for the home page
        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //this is for searching for the software to ensure the correct software is being displayed in the information box. 
        //The choice to display the data in the information box was to ensure if multiple software assets have the same operating name, the user can choose which asset they want to delete or edit. 
        private void searchsoftware_Click(object sender, EventArgs e)
        {
            SoftwareInfo.Items.Clear();
            selectedSoftwareID = null;
            Softwarepermissions();

            //Creation of a variable to search for the correct OS name from the interface text box. 
            string searchingOS = OSname.Text.Trim();

            if (string.IsNullOrEmpty(searchingOS))
            {
                MessageBox.Show("Please make sure you have searched for an operating system name.");
                return;
            }

            if (!Currentusersession.IsLoggedIn)
            {
                MessageBox.Show("Please ensure you have logged in to the system.");
                return;
            }

            string query = @"SELECT s.SoftwareID, s.OSName, s.OSManufacturer, s.OSVersion, s.DateAdded FROM ATS.SOFTWARE s WHERE s.OSName LIKE @OSName AND (@Checkforadmin = 1 OR EXISTS (SELECT 1 FROM ATS.ASSETSOFTWARE sh INNER JOIN ATS.ASSETS a ON sh.AssetID = a.AssetID WHERE sh.SoftwareID = s.SoftwareID AND a.EmployeeID = @EmployeeID))";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))

                {
                    connection.Open();

                    //This lets the user search by operating system name. 
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@OSName", SqlDbType.NVarChar, 200).Value = "%" + searchingOS + "%";

                        command.Parameters.Add("@Checkforadmin", SqlDbType.Bit).Value = Currentusersession.Checkforadmin;

                        command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = Currentusersession.EmployeeID.Value;

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))

                        {
                            softwareresults = new DataTable();

                            adapter.Fill(softwareresults);
                        }
                    }
                }

                if (softwareresults.Rows.Count == 0)
                {
                    MessageBox.Show("Please try and search for a valid operating system.");
                    return;
                }

                foreach (DataRow row in softwareresults.Rows)
                {
                    SoftwareInfo.Items.Add("Software ID: " + row["SoftwareID"] + ", OS: " + row["OSName"] + ", OS Version: " + row["OSVersion"] + ", OS Manufacturer:" + row["OSManufacturer"] + ", Date Added:" + row["DateAdded"]);
                }
            }

            catch (SqlException ex)
            {
                MessageBox.Show("There was a database error - " + ex.Message);
            }
        }

        //This ensures that the software data which is searched for is displayed accordingly. 
        private void SoftwareInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = SoftwareInfo.SelectedIndex;

            if (index < 0 || index >= softwareresults.Rows.Count)
            {
                selectedSoftwareID = null;
                Softwarepermissions();
                return;
            }

            DataRow row = softwareresults.Rows[index];

            selectedSoftwareID = Convert.ToInt32(row["SoftwareID"]);

            Softwarepermissions();

            string details = "";

            foreach (DataColumn column in softwareresults.Columns)
            {
                string value = row.IsNull(column) ? "Not provided" : row[column].ToString();

                details += column.ColumnName + ": " + value + Environment.NewLine;
            }

            MessageBox.Show(details, "Software Information");
        }

        //This ensures that the page for editing software loads the correct data which has just been searched for. 
        private void Edit_Click(object sender, EventArgs e)
        {
            if (selectedSoftwareID == null)
            {
                MessageBox.Show("Please ensure you have selected software data first.");
                return;
            }

            //This is where the form is created and the data relating to the searched software identification number is passed.
            EditSoftware editingSoftware = new EditSoftware(selectedSoftwareID.Value);

            editingSoftware.ShowDialog();

            SoftwareInfo.Items.Clear();
            OSname.Clear();

            softwareresults.Clear();
            selectedSoftwareID = null;
            Softwarepermissions();
        }

        //This ensures that the edit button functions correctly and sends the data from the search interface - information box and then displays it in the edit software interface.
        private void editsoftware_Click(object sender, EventArgs e)
        {
            if (selectedSoftwareID == null)
            {
                MessageBox.Show("Please ensure you have selected the software asset which you want to delete.");
                return;
            }

            EditSoftware editingSoftware = new EditSoftware(selectedSoftwareID.Value);

            editingSoftware.ShowDialog();

            SoftwareInfo.Items.Clear();
            OSname.Clear();

            softwareresults.Clear();
            selectedSoftwareID = null;
            Softwarepermissions();
        }

        //This ensures that after the software data has been searched for, the delete button works correctly. 
        private void DeleteSoftware_Click_1(object sender, EventArgs e)
        {

            //This prevents unauthorised users from deleting software assets.
            if (!Currentusersession.Checkforadmin)
            {
                MessageBox.Show("You do not have permission to delete software.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedSoftwareID == null)
            {
                MessageBox.Show("Please ensure that you have selected software data which you would like to delete first.");
                return;
            }

            //Ensures the user has to confirm the deletion to prevent a mistake. 
            DialogResult result = MessageBox.Show("Please confirm that you are sure you want to delete this record.", "Confirm Software Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            string query = @"DELETE FROM ATS.SOFTWARE WHERE SoftwareID = @SoftwareID";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@SoftwareID", SqlDbType.Int).Value = selectedSoftwareID.Value;

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("This software has been deleted.");

                            SoftwareInfo.Items.Clear();
                            OSname.Clear();

                            softwareresults.Clear();
                            selectedSoftwareID = null;
                            Softwarepermissions();
                        }

                        else
                        {
                            MessageBox.Show("The software data that you searched for could not be found.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "There was a database error - " + ex.Message);
            }
        }

        private void Vulnerabilitychecker_Click(object sender, EventArgs e)
        {
            if (!Currentusersession.IsLoggedIn || !Currentusersession.Checkforadmin)
            {
                MessageBox.Show("You need to be an IT employee to check for vulnerabilities.", "Permission has been denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (selectedSoftwareID.HasValue)
            {
                VulnerabilityChecker vulnerabilitycheckerform = new VulnerabilityChecker(selectedSoftwareID.Value);
                vulnerabilitycheckerform.ShowDialog();
            }

            else

            {
                MessageBox.Show("To view the vulnerability checker you must select a software asset you would like to check.");
            }

        }

        //This ensures the user can link the searched asset to any hardware asset.
        private void linkingtosoftware_Click(object sender, EventArgs e)
        {

            // Prevents unauthorised employees deleting software
            if (!Currentusersession.Checkforadmin)
            {
                MessageBox.Show("You do not have permission to delete software.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            if (selectedSoftwareID.HasValue)
            {
                SoftwareLinking linking = new SoftwareLinking(selectedSoftwareID.Value);

                linking.ShowDialog();
            }

            else
            
            {
                MessageBox.Show("To create or delete links between assets, you must first select an asset.");
            }
        }
    }
}

