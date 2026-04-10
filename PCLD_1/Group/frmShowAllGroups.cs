using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PCL_1_Business;

namespace PCLD_1.Group
{
    public partial class frmShowAllGroups : Form
    {

        private static DataTable _dtAllGroups = clsGroup.GetAllGroups();

        //only select the columns that you want to show in the grid
        private DataTable _dtGroups = _dtAllGroups.DefaultView.ToTable(false, "GroupID", "Name",
                                                         "TeacherID","CourseID","Fees");
        private void _RefreshGroupList()
        {
            _dtAllGroups = clsGroup.GetAllGroups();
            _dtGroups = _dtAllGroups.DefaultView.ToTable(false, "GroupID", "Name",
                                                         "TeacherID", "CourseID", "Fees");

            dgvAllGroups.DataSource = _dtGroups;
            lblRecordsCount.Text = dgvAllGroups.Rows.Count.ToString();
        }

        public frmShowAllGroups()
        {
            InitializeComponent();
        }

        private void frmShowAllGroups_Load(object sender, EventArgs e)
        {
            dgvAllGroups.DataSource = _dtGroups;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvAllGroups.Rows.Count.ToString();
            
            if (dgvAllGroups.Rows.Count > 0)
            {

                dgvAllGroups.Columns[0].HeaderText = "Group ID";
                dgvAllGroups.Columns[0].Width = 110;

                dgvAllGroups.Columns[1].HeaderText = "Name";
                dgvAllGroups.Columns[1].Width = 120;


                dgvAllGroups.Columns[2].HeaderText = "Teacher ID";
                dgvAllGroups.Columns[2].Width = 120;

                dgvAllGroups.Columns[3].HeaderText = "Course ID";
                dgvAllGroups.Columns[3].Width = 120;


                dgvAllGroups.Columns[4].HeaderText = "Fees";
                dgvAllGroups.Columns[4].Width = 90;


            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "Group ID":
                    FilterColumn = "GroupID";
                    break;

                case "Group Name":
                    FilterColumn = "Name";
                    break;

                case "Teacher ID":
                    FilterColumn = "TeacherID";
                    break;

                case "Course ID":
                    FilterColumn = "CourseID";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtGroups.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvAllGroups.Rows.Count.ToString();
                return;
            }


            if (FilterColumn != "Name")
                //in this case we deal with integer not string.

                _dtGroups.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtGroups.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvAllGroups.Rows.Count.ToString();

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number incase person id is selected.
            if (cbFilterBy.Text == "Group ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void عرضمعلوماتالمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int x = (int)dgvAllGroups.CurrentRow.Cells[0].Value;
            frmGroupInfo frm = new frmGroupInfo(x);
            frm.ShowDialog();
        }

        private void اضافةمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateGroup frm = new frmAddUpdateGroup();
            frm.ShowDialog();
            _RefreshGroupList();
            
        }

        private void تعديلالمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateGroup frm = new frmAddUpdateGroup((int)dgvAllGroups.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshGroupList();
        }

        private void حذفالمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد انك تريد حذف مجموعة " + dgvAllGroups.CurrentRow.Cells[1].Value , "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (clsGroup.DeleteGroup((int)dgvAllGroups.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("تم الحذف بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshGroupList();
                }

                else
                    MessageBox.Show("لم يتم الحذف.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void dgvAllGroups_DoubleClick(object sender, EventArgs e)
        {
            frmGroupInfo frm = new frmGroupInfo((int)dgvAllGroups.SelectedCells[0].Value);
            frm.ShowDialog();

        }

        private void عرضالمواعيدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAppointmentsByGroupID frm = 
                new frmShowAppointmentsByGroupID((int)dgvAllGroups.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
