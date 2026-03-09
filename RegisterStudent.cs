using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp14
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void RegisterStudent_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // declare inputs
            string firstname = txtfirstname.Text;
            string lastname = txtLastname.Text;
            string course = cmbCourse.SelectedItem.ToString();
            string section = cmbSection.SelectedItem.ToString();
            int age;

            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section)) ;
            {
                MessageBox.Show("please fill all fields.");
                return;
            }
            // validate inputs age
            if (int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("please eneter a vaid age.");
            }
            // call connectuon string 
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                // create query to insert record to the database
                string query = "INSERT INTO students (firstname, lastname, course, section, age)" +
                    "VALUES (@firstname, @lastname, @course, @section, @age)";
                // create MYSQL command 
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                // ADD PARAMETERS TO PREVENT SQL INJECTION
                cmd.Parameters.AddWithValue("@firstname", firstname);
                cmd.Parameters.AddWithValue("@lastname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);

                // execute the command 
                cmd.ExecuteNonQuery();

                MessageBox.Show("student registered successfully");
                // clear fields after save
                txtfirstname.Clear();
                txtLastname.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;
                txtAge.Clear();
            }
            catch (Exception ex)
            {

            }
        }
    } 
}