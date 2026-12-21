//all libraries required for programme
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

namespace CMP307Assignment
{
    public partial class SoftwareLinking : Form
    {
        string connectionString = @"Server = tolmount.abertay.ac.uk; Database = mssql2403393; User Id = mssql2403393; Password = gKL5hCw3Gs; Encrypt = True; TrustServerCertificate = True;";

        private int selectedSoftwareID;

        public SoftwareLinking()

        {
            InitializeComponent();
        }

        public SoftwareLinking(int softwarebeinglinked) : this()

        {
            selectedSoftwareID = softwarebeinglinked;

            LoadSoftwareDetails();
            loadhardwareassets();
            loadinglinkedassets();
        }

        private void ats_Click(object sender, EventArgs e)
        {

        }

        private void homebutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //This ensures the software data which was searched for is displayed in this interface
        private void LoadSoftwareDetails()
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

                                dateadded.Value = DateTime.Today;

                                softwareID.ReadOnly = true;
                            }

                            //If the data cannot be accessed, an error message is displayed.
                            else
                            {
                                MessageBox.Show("The software data which was searched for could not be found.");

                            }
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Database error - " + ex.Message);
            }
        }

        //This ensures that all the hardware assets are displayed and can be chosen from within the database.
        private void loadhardwareassets()
        {
            string query = @"SELECT AssetID, SystemName FROM ATS.ASSETS ORDER BY SystemName";

            try

            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable hardwareassets = new DataTable();

                        adapter.Fill(hardwareassets);

                        hardwareassetsbox.DisplayMember = "SystemName";

                        hardwareassetsbox.ValueMember = "AssetID";

                        hardwareassetsbox.DataSource = hardwareassets;

                        hardwareassetsbox.SelectedIndex = -1;
                    }
                }
            }

            catch (SqlException ex)
            {
                MessageBox.Show("There was a database error " + ex.Message);
            }
        }

        //This loads the established links which have already been created and are stored in the database.
        private void loadinglinkedassets()
        {
            string query = @"SELECT A.AssetID, A.SystemName, L.DateLinked FROM ATS.ASSETSOFTWARE L INNER JOIN ATS.ASSETS A ON L.AssetID = A.AssetID WHERE L.SoftwareID = @SoftwareID";

            try
            {

                using (SqlConnection connection = new SqlConnection(connectionString))

                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@SoftwareID", SqlDbType.Int).Value = selectedSoftwareID;

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable linkedassets = new DataTable();

                            adapter.Fill(linkedassets);

                            linkedassets.Columns.Add("AssetDetails", typeof(string));

                            foreach (DataRow row in linkedassets.Rows)
                            {
                                row["AssetDetails"] = "Asset ID: " + row["AssetID"] + " | System Name: " + row["SystemName"] + " | Date Linked: " + Convert.ToDateTime(row["DateLinked"]).ToShortDateString();
                            }

                            linkedassetsbox.DisplayMember = "AssetDetails";
                            linkedassetsbox.ValueMember = "AssetID";
                            linkedassetsbox.DataSource = linkedassets;
                            linkedassetsbox.SelectedIndex = -1;
                        }
                    }
                }
            }

            catch (SqlException ex)
            {
                MessageBox.Show("There was a database error - " + ex.Message);
            }
        }

        //This is the save link button function which connects the selected hardware asset to the searched software asset.
        private void Savelink_Click(object sender, EventArgs e)
        {
            if (hardwareassetsbox.SelectedValue == null || hardwareassetsbox.SelectedValue is DataRowView || selectedSoftwareID <= 0)

            {
                MessageBox.Show("Please select a hardware and software asset.");
                return;
            }

            string query = @"INSERT INTO ATS.ASSETSOFTWARE (AssetID, SoftwareID, DateLinked) VALUES (@AssetID, @SoftwareID, @DateLinked)";

            //This ensures that the 2 asset ID can be added to the ASSETSOFTWARE table along with a date for the link creation for the links to be functional and display the correct information needed by the client. 
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@AssetID", SqlDbType.Int).Value = Convert.ToInt32(hardwareassetsbox.SelectedValue);

                        command.Parameters.Add("@SoftwareID", SqlDbType.Int).Value = selectedSoftwareID;

                        command.Parameters.Add("@DateLinked", SqlDbType.Date).Value = dateadded.Value.Date;

                        command.ExecuteNonQuery();

                        MessageBox.Show("The link between the selected software and hardware assets has been created.");

                        loadinglinkedassets();

                    }
                }
            }

            catch (SqlException ex)
            {

                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("The selected assets are already linked together.");
                }

                else
                {
                    MessageBox.Show("There was a database error - " + ex.Message);
                }
            }
        }

        //This ensures that the opportunity for deleting a link between hardware and software assets is available and can opperate flawlessly. 
        private void deletelink_Click(object sender, EventArgs e)
        {
            if (linkedassetsbox.SelectedValue == null || linkedassetsbox.SelectedValue is DataRowView)
            
            {
                MessageBox.Show("Please ensure you have selected a link you want to be deleted.");
                return;
            }

            DialogResult result = MessageBox.Show("Please ensure you want to delete this link", "Confirm Deletion of link.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            string query = @"DELETE FROM ATS.ASSETSOFTWARE WHERE AssetID = @AssetID AND SoftwareID = @SoftwareID";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))

                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))

                    {
                        command.Parameters.Add("@AssetID", SqlDbType.Int).Value = Convert.ToInt32(linkedassetsbox.SelectedValue);

                        command.Parameters.Add("@SoftwareID", SqlDbType.Int).Value = selectedSoftwareID;

                        int rowsaffected = command.ExecuteNonQuery();

                        if (rowsaffected > 0)

                        {
                            MessageBox.Show("The link which you have chosen has been deleted.");
                        }

                        else
                        {
                            MessageBox.Show("The link that you have chosen could not be found.");
                        }

                        loadinglinkedassets();
                    }
                }
            }

            catch (SqlException ex)
            {
                MessageBox.Show("There was a database error - " + ex.Message);
            }
        }
    }
}
