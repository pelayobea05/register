using Mysqlx.Prepare;
using MySqlX.XDevAPI;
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
    public partial class studentlist : Form
    {
        public studentlist()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void studentlist_Load(object sender, EventArgs e)
        {
            cmbCourse.Items.AddRange(new string[] { " ACT", "BSOA", "HM" });
            cmbSection.Items.AddRange(new string[] { " 1A", "1B", "1C", "1D" });

            // optional: no selection by dedault
            cmbCourse.SelectedIndex = -1;
            cmbSection.SelectedIndex = -1;
        }
        private void LoadStudents()
        {
            string search = txtSeacrh.Text.Trim();
        }



    }
}
