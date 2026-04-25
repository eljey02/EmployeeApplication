using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtEmployeeID.Text);
                string fname = txtFirstName.Text;
                string lname = txtLastName.Text;
                string position = txtPosition.Text;

                Employee emp = new Employee(id, fname, lname, position);

                dgvEmployeeList.Rows.Add(emp.EmployeeID, emp.FirstName, emp.LastName, emp.Position);

                txtEmployeeID.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                txtPosition.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to clear all records?",
                                          "Confirm Clear",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                dgvEmployeeList.Rows.Clear();
            }
        }

    }
}
