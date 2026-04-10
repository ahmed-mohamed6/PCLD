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

namespace PCLD_1.Teachers
{
    public partial class frmShowAllTeachers : Form
    {
        private static DataTable _dtAllTeachers = clsTeacher.GetAllTeachers();

        //only select the columns that you want to show in the grid
        private DataTable _dtTeachers = _dtAllTeachers.DefaultView.ToTable(false, "TeacherID", "Name",
            "Phone", "Address", "Percentage", "Gendor");
        private void _RefreshTeacherList()
        {
            _dtAllTeachers = clsTeacher.GetAllTeachers();
            _dtTeachers = _dtAllTeachers.DefaultView.ToTable(false, "TeacherID", "Name",
            "Phone", "Address", "Percentage", "Gendor");

            dgvTeachers.DataSource = _dtTeachers;
            lblRecordsCount.Text = dgvTeachers.Rows.Count.ToString();
        }
        public frmShowAllTeachers()
        {
            InitializeComponent();
        }

        private void frmShowAllTeachers_Load(object sender, EventArgs e)
        {

            dgvTeachers.DataSource = _dtTeachers;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvTeachers.Rows.Count.ToString();

            if (dgvTeachers.Rows.Count > 0)
            {
                
                dgvTeachers.Columns[0].HeaderText = "Teacher ID";
                dgvTeachers.Columns[0].Width = 110;

                dgvTeachers.Columns[1].HeaderText = "Teacher Name";
                dgvTeachers.Columns[1].Width = 120;


                dgvTeachers.Columns[2].HeaderText = "Phone";
                dgvTeachers.Columns[2].Width = 120;

                dgvTeachers.Columns[3].HeaderText = "Address";
                dgvTeachers.Columns[3].Width = 120;

                dgvTeachers.Columns[4].HeaderText = "Percentage";
                dgvTeachers.Columns[4].Width = 120;


                dgvTeachers.Columns[5].HeaderText = "Gendor";
                dgvTeachers.Columns[5].Width = 90;


            }
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "Teacher ID":
                    FilterColumn = "TeacherID";
                    break;

                case "Teacher Name":
                    FilterColumn = "Name";
                    break;

                case "Phone":
                    FilterColumn = "Phone";
                    break;

                case "Percentage":
                    FilterColumn = "Percentage";
                    break;

                case "Gendor":
                    FilterColumn = "Gendor";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterBy.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtTeachers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvTeachers.Rows.Count.ToString();
                return;
            }


            if (FilterColumn != "Name" && FilterColumn != "Gendor")
                //in this case we deal with integer not string.

                _dtTeachers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterBy.Text.Trim());
            else
                _dtTeachers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterBy.Text.Trim());

            lblRecordsCount.Text = dgvTeachers.Rows.Count.ToString();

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

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number incase person id is selected.
            if (cbFilterBy.Text == "Group ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void عرضمعلوماتالمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowTeacherInfo frm = new frmShowTeacherInfo((int)dgvTeachers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            
        }

        private void تعديلالمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateTeacher frm = new frmAddUpdateTeacher((int)dgvTeachers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshTeacherList();
        }

        private void اضافةمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateTeacher frm = new frmAddUpdateTeacher();
            frm.ShowDialog();
            _RefreshTeacherList();
        }

        private void حذفالمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد انك تريد حذف المعلم " + dgvTeachers.CurrentRow.Cells[1].Value, "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (clsTeacher.DeleteTeacher((int)dgvTeachers.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("تم الحذف بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshTeacherList();
                }

                else
                    MessageBox.Show("لم يتم الحذف.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
