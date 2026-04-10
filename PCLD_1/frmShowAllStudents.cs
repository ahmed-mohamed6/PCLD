using PCL_1_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PCLD_1
{
    public partial class frmShowAllStudents : Form
    {
        private static DataTable _dtAllStudents = clsStudent.GetAllStudents();

        //only select the columns that you want to show in the grid
        private DataTable _dtStudents = _dtAllStudents.DefaultView.ToTable(false, "StudentID", "Name",
            "Phone", "Address","Gendor");
        private void _RefreshTeacherList()
        {
            _dtAllStudents = clsStudent.GetAllStudents();
            _dtStudents = _dtAllStudents.DefaultView.ToTable(false, "StudentID", "Name",
            "Phone", "Address", "Gendor");

            dgvStudents.DataSource = _dtStudents;
            lblRecordsCount.Text = dgvStudents.Rows.Count.ToString();
        }
        public frmShowAllStudents()
        {
            InitializeComponent();
        }

        private void frmShowAllStudents_Load(object sender, EventArgs e)
        {
            dgvStudents.DataSource = _dtStudents;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvStudents.Rows.Count.ToString();

            if (dgvStudents.Rows.Count > 0)
            {

                dgvStudents.Columns[0].HeaderText = "Student ID";
                dgvStudents.Columns[0].Width = 110;

                dgvStudents.Columns[1].HeaderText = "Student Name";
                dgvStudents.Columns[1].Width = 120;

                dgvStudents.Columns[2].HeaderText = "Phone";
                dgvStudents.Columns[2].Width = 120;

                dgvStudents.Columns[3].HeaderText = "Address";
                dgvStudents.Columns[3].Width = 120;

                dgvStudents.Columns[5].HeaderText = "Gendor";
                dgvStudents.Columns[5].Width = 90;

            }
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "Student ID":
                    FilterColumn = "StudentID";
                    break;

                case "Student Name":
                    FilterColumn = "Name";
                    break;

                case "Phone":
                    FilterColumn = "Phone";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }
            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterBy.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtStudents.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvStudents.Rows.Count.ToString();
                return;
            }


            if (FilterColumn != "Name")
                //in this case we deal with integer not string.

                _dtStudents.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterBy.Text.Trim());
            else
                _dtStudents.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterBy.Text.Trim());

            lblRecordsCount.Text = dgvStudents.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Visible = (cbFilterBy.Text != "None");

            if (txtFilterBy.Visible)
            {
                txtFilterBy.Text = "";
                txtFilterBy.Focus();
            }
        }

        private void اضافةطالبToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateStudent frm = new frmAddUpdateStudent();
            frm.ShowDialog();
        }
    }
}
