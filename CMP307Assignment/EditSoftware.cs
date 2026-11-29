using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CMP307Assignment
{
    public partial class EditSoftware : Form
    {
        private int selectedSoftwareID;

        public EditSoftware()
        {
            InitializeComponent();
        }

        public EditSoftware(int softwarebeingupdated) : this()
        {
            selectedSoftwareID = softwarebeingupdated;
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
