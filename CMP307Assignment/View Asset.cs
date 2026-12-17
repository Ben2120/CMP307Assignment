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

using System.Drawing.Text;

namespace CMP307Assignment
{
    public partial class View_Asset : Form
    {
        string connectionString = @"Server = tolmount.abertay.ac.uk; Database = mssql2403393; User Id = mssql2403393; Password = gKL5hCw3Gs; Encrypt = True; TrustServerCertificate = True;";
        private int? selectedAssetID = null;

        public View_Asset()
        {
            InitializeComponent();

            editasset.Enabled = Currentusersession.Checkforadmin;
            DeleteAsset.Enabled = Currentusersession.Checkforadmin;
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        //this ensures an asset has been searched for and commences the search for the asset.
        private void searchassetbutton(object sender, EventArgs e)
        {
            AssetInfo.Items.Clear();
            selectedAssetID = null;

            if (!Currentusersession.IsLoggedIn)
            {
                MessageBox.Show("Please ensure you have logged in before searching for an asset.");
                return;
            }

            string searchingasset = assetName.Text.Trim();

            if (string.IsNullOrEmpty(searchingasset))
            {
                MessageBox.Show("Please make sure you have searched for an asset/system name.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                //This is imperative as it checks whether the user is an admin or not and sets out the permissions from there.
                string query = @"SELECT * FROM ATS.ASSETS WHERE LTRIM(RTRIM(SystemName)) LIKE '%' + @SystemName + '%' AND (@Checkedforadmin = 1 OR EmployeeID = @EmployeeID)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@SystemName", SqlDbType.NVarChar).Value = searchingasset;

                    command.Parameters.Add("@Checkedforadmin", SqlDbType.Bit).Value = Currentusersession.Checkforadmin;

                    command.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = Currentusersession.EmployeeID.Value;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            selectedAssetID = Convert.ToInt32(reader["AssetID"]);

                            for (int i = 0; i < reader.FieldCount; i++)
                            {

                                AssetInfo.Items.Add(reader.GetName(i) + ": " + reader.GetValue(i).ToString());

                            }
                        }
                        else
                        {
                            MessageBox.Show("The asset you have searched for cannot be found.");
                        }
                    }
                }
            }
        }

        //if the user intends to edit the asset this will show the edit asset form.
        private void editasset_Click(object sender, EventArgs e)
        {
            //This means that only the authorised users can edit the assets. 
            if (!Currentusersession.Checkforadmin)
            {
                MessageBox.Show("You do not have the correct permissions to edit any assets", "Permission has been denied.",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (selectedAssetID == null)
                
            {
                MessageBox.Show("Please make sure you have searched for an asset in the search bar.");
                return; 
            }

            EditAsset editassetform = new EditAsset(selectedAssetID.Value);
            editassetform.ShowDialog();
        }

        //this ensures an asset has been searched for and then commences the deletion if it is a valid asset in the database
        private void DeleteAsset_Click(object sender, EventArgs e)
        {
            //This ensures that only authorised employees can delete assets.
            if (!Currentusersession.Checkforadmin)
            {
                MessageBox.Show("You do not have the correct permission to delete assets.", "Permissions have been Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (selectedAssetID == null)
            {
                MessageBox.Show("Please make sure you have selected an asset you would want deleted.");
                return;
            }

            DialogResult result = MessageBox.Show("Please confirm that you want to delete this asset from the database.", "Confirm Deletion of asset.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM ATS.ASSETS WHERE AssetID = @AssetID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@AssetID", SqlDbType.Int).Value = selectedAssetID.Value;

                        connection.Open();

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("The asset has been deleted.");

                            AssetInfo.Items.Clear();
                            assetName.Clear();
                            selectedAssetID = null;
                        }

                        else
                        {
                            MessageBox.Show("The asset which was searched for cannot be found.");
                        }
                    }
                }
            }
        }
    }
}
