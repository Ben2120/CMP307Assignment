namespace CMP307Assignment
{
    partial class SoftwareLinking
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SoftwareLinking));
            ats = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            OperatingSystemManufacturer = new TextBox();
            label4 = new Label();
            OperatingSystemVersion = new TextBox();
            label3 = new Label();
            OperatingSystemName = new TextBox();
            label1 = new Label();
            softwareID = new TextBox();
            label2 = new Label();
            label5 = new Label();
            comboBox1 = new ComboBox();
            dateadded = new DateTimePicker();
            label6 = new Label();
            label7 = new Label();
            listBox1 = new ListBox();
            Savelink = new Button();
            deletinglink = new Button();
            homebutton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // ats
            // 
            ats.AutoSize = true;
            ats.Font = new Font("Times New Roman", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ats.ForeColor = SystemColors.ButtonFace;
            ats.Location = new Point(840, 42);
            ats.Name = "ats";
            ats.Size = new Size(287, 42);
            ats.TabIndex = 4;
            ats.Text = "Linking of Assets";
            ats.Click += ats_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.Control;
            pictureBox1.ErrorImage = (Image)resources.GetObject("pictureBox1.ErrorImage");
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(339, 130);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(ats);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1180, 130);
            panel1.TabIndex = 5;
            // 
            // OperatingSystemManufacturer
            // 
            OperatingSystemManufacturer.Location = new Point(12, 443);
            OperatingSystemManufacturer.Name = "OperatingSystemManufacturer";
            OperatingSystemManufacturer.Size = new Size(258, 23);
            OperatingSystemManufacturer.TabIndex = 77;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 410);
            label4.Name = "label4";
            label4.Size = new Size(301, 30);
            label4.TabIndex = 76;
            label4.Text = "Operating System Manufacturer";
            // 
            // OperatingSystemVersion
            // 
            OperatingSystemVersion.Location = new Point(12, 356);
            OperatingSystemVersion.Name = "OperatingSystemVersion";
            OperatingSystemVersion.Size = new Size(258, 23);
            OperatingSystemVersion.TabIndex = 75;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 323);
            label3.Name = "label3";
            label3.Size = new Size(246, 30);
            label3.TabIndex = 74;
            label3.Text = "Operating System Version";
            // 
            // OperatingSystemName
            // 
            OperatingSystemName.Location = new Point(12, 267);
            OperatingSystemName.Name = "OperatingSystemName";
            OperatingSystemName.Size = new Size(258, 23);
            OperatingSystemName.TabIndex = 73;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 234);
            label1.Name = "label1";
            label1.Size = new Size(228, 30);
            label1.TabIndex = 72;
            label1.Text = "Operating System Name";
            // 
            // softwareID
            // 
            softwareID.Location = new Point(12, 189);
            softwareID.Name = "softwareID";
            softwareID.ReadOnly = true;
            softwareID.Size = new Size(258, 23);
            softwareID.TabIndex = 71;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 156);
            label2.Name = "label2";
            label2.Size = new Size(292, 30);
            label2.TabIndex = 70;
            label2.Text = "Software Identifcation Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(358, 156);
            label5.Name = "label5";
            label5.Size = new Size(213, 30);
            label5.TabIndex = 78;
            label5.Text = "Select Hardware Asset";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(358, 189);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(526, 23);
            comboBox1.TabIndex = 79;
            // 
            // dateadded
            // 
            dateadded.Location = new Point(358, 267);
            dateadded.Name = "dateadded";
            dateadded.Size = new Size(193, 23);
            dateadded.TabIndex = 81;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(358, 234);
            label6.Name = "label6";
            label6.Size = new Size(122, 30);
            label6.TabIndex = 80;
            label6.Text = "Date of Link";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(358, 311);
            label7.Name = "label7";
            label7.Size = new Size(227, 30);
            label7.TabIndex = 82;
            label7.Text = "Currently Linked Assets";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(358, 344);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(740, 184);
            listBox1.TabIndex = 83;
            // 
            // Savelink
            // 
            Savelink.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold);
            Savelink.Location = new Point(55, 592);
            Savelink.Name = "Savelink";
            Savelink.Padding = new Padding(10);
            Savelink.Size = new Size(284, 99);
            Savelink.TabIndex = 84;
            Savelink.Text = "Save Current Link";
            Savelink.UseVisualStyleBackColor = true;
            // 
            // deletinglink
            // 
            deletinglink.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold);
            deletinglink.Location = new Point(450, 592);
            deletinglink.Name = "deletinglink";
            deletinglink.Padding = new Padding(10);
            deletinglink.Size = new Size(284, 99);
            deletinglink.TabIndex = 85;
            deletinglink.Text = "Deleting Selected Link";
            deletinglink.UseVisualStyleBackColor = true;
            // 
            // homebutton
            // 
            homebutton.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold);
            homebutton.Location = new Point(814, 592);
            homebutton.Name = "homebutton";
            homebutton.Padding = new Padding(10);
            homebutton.Size = new Size(284, 99);
            homebutton.TabIndex = 86;
            homebutton.Text = "Exit";
            homebutton.UseVisualStyleBackColor = true;
            homebutton.Click += homebutton_Click;
            // 
            // SoftwareLinking
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 730);
            Controls.Add(homebutton);
            Controls.Add(deletinglink);
            Controls.Add(Savelink);
            Controls.Add(listBox1);
            Controls.Add(label7);
            Controls.Add(dateadded);
            Controls.Add(label6);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(OperatingSystemManufacturer);
            Controls.Add(label4);
            Controls.Add(OperatingSystemVersion);
            Controls.Add(label3);
            Controls.Add(OperatingSystemName);
            Controls.Add(label1);
            Controls.Add(softwareID);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "SoftwareLinking";
            Text = "SoftwareLinking";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ats;
        private PictureBox pictureBox1;
        private Panel panel1;
        private TextBox OperatingSystemManufacturer;
        private Label label4;
        private TextBox OperatingSystemVersion;
        private Label label3;
        private TextBox OperatingSystemName;
        private Label label1;
        private TextBox softwareID;
        private Label label2;
        private Label label5;
        private ComboBox comboBox1;
        private DateTimePicker dateadded;
        private Label label6;
        private Label label7;
        private ListBox listBox1;
        private Button Savelink;
        private Button deletinglink;
        private Button homebutton;
    }
}