namespace CMP307Assignment
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            //Running commands to ensure buttons work correctly and are only functional for users with the correct authorisation.
            InitializeComponent();
            Ensuringuserpermissions();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Employee employeeform = new Employee();
            employeeform.ShowDialog();
        }

        private void addasset_Click(object sender, EventArgs e)
        {
            AddingAsset assetsform = new AddingAsset();
            assetsform.ShowDialog();
        }

        private void SystemInfo_Click(object sender, EventArgs e)
        {
            View_Asset view_assetform = new View_Asset();
            view_assetform.ShowDialog();
        }

        private void addingSoftwarebutton_Click(object sender, EventArgs e)
        {
            AddingSoftware addingsoftwareform = new AddingSoftware();
            addingsoftwareform.ShowDialog();
        }

        private void editsoftwarebutton_Click(object sender, EventArgs e)
        {
            ViewSoftware viewSoftwareform = new ViewSoftware();
            viewSoftwareform.ShowDialog();
        }

        private void login_Click(object sender, EventArgs e)
        {
            Login loginform = new Login();
            loginform.ShowDialog();
        }

        private void Ensuringuserpermissions()
        {
            //This ensures that only admins can access employee, hardware and software management permissions
            Employee.Enabled = Currentusersession.Checkforadmin;
            addasset.Enabled = Currentusersession.Checkforadmin;
            addingSoftwarebutton.Enabled = Currentusersession.Checkforadmin;

            //This ensures that all authenticated employees can search for assets
            editassetsbutton.Enabled = Currentusersession.IsLoggedIn;
            editsoftwarebutton.Enabled = Currentusersession.IsLoggedIn;
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void logout_Click(object sender, EventArgs e)
        {
            //Correctly functional logout button
            Currentusersession.Logout();

            MessageBox.Show("You have been successfully logged out.");

            Login login = new Login();
            login.Show();
        }
    }
}
