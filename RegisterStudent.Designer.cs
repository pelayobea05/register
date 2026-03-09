namespace WinFormsApp14
{
    partial class RegisterStudent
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
            lblInformation = new Label();
            lblfisrtname = new Label();
            lblLastname = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            txtfirstname = new TextBox();
            txtLastname = new TextBox();
            txtAge = new TextBox();
            btnSave = new Button();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            SuspendLayout();
            // 
            // lblInformation
            // 
            lblInformation.AutoSize = true;
            lblInformation.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInformation.Location = new Point(208, 62);
            lblInformation.Name = "lblInformation";
            lblInformation.Size = new Size(258, 21);
            lblInformation.TabIndex = 0;
            lblInformation.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblfisrtname
            // 
            lblfisrtname.AutoSize = true;
            lblfisrtname.Location = new Point(187, 138);
            lblfisrtname.Name = "lblfisrtname";
            lblfisrtname.Size = new Size(76, 15);
            lblfisrtname.TabIndex = 1;
            lblfisrtname.Text = "FIRST NAME:";
            lblfisrtname.Click += label2_Click;
            // 
            // lblLastname
            // 
            lblLastname.AutoSize = true;
            lblLastname.Location = new Point(187, 169);
            lblLastname.Name = "lblLastname";
            lblLastname.Size = new Size(66, 15);
            lblLastname.TabIndex = 2;
            lblLastname.Text = "Last Name:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(187, 200);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(47, 15);
            lblCourse.TabIndex = 3;
            lblCourse.Text = "Course:";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Location = new Point(187, 227);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(49, 15);
            lblSection.TabIndex = 4;
            lblSection.Text = "Section:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(187, 260);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(31, 15);
            lblAge.TabIndex = 5;
            lblAge.Text = "Age:";
            // 
            // txtfirstname
            // 
            txtfirstname.Location = new Point(288, 135);
            txtfirstname.Name = "txtfirstname";
            txtfirstname.Size = new Size(226, 23);
            txtfirstname.TabIndex = 6;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(288, 164);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(226, 23);
            txtLastname.TabIndex = 7;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(288, 260);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(226, 23);
            txtAge.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(348, 299);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 31);
            btnSave.TabIndex = 11;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // cmbCourse
            // 
            cmbCourse.AutoCompleteCustomSource.AddRange(new string[] { "ACT ", "HM", "BSOA" });
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(288, 193);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(226, 23);
            cmbCourse.TabIndex = 12;
            // 
            // cmbSection
            // 
            cmbSection.AutoCompleteCustomSource.AddRange(new string[] { "ACT 1A", "ACT 1B", "ACT 1C", "ACT 1D", "ACT 1E" });
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(288, 227);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(226, 23);
            cmbSection.TabIndex = 13;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(btnSave);
            Controls.Add(txtAge);
            Controls.Add(txtLastname);
            Controls.Add(txtfirstname);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastname);
            Controls.Add(lblfisrtname);
            Controls.Add(lblInformation);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            Load += RegisterStudent_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInformation;
        private Label lblfisrtname;
        private Label lblLastname;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
        private TextBox txtfirstname;
        private TextBox txtLastname;
        private TextBox txtAge;
        private Button btnSave;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
    }
}