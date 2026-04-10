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

namespace PCLD_1.Appointments
{
    public partial class frmShowAllAppointments : Form
    {
        private static DataTable _dtAllAppointments = clsAppointment.GetAllAppointments();

        //only select the columns that you want to show in the grid
        private DataTable _dtAppointments = _dtAllAppointments.DefaultView.ToTable(false, "AppointmentID",
            "Day", "StartTime", "EndTime", "GroupID", "HallID");
        private void _RefreshGroupList()
        {
            _dtAllAppointments = clsAppointment.GetAllAppointments();
            _dtAppointments = _dtAllAppointments.DefaultView.ToTable(false, "AppointmentID",
            "Day", "StartTime", "EndTime", "GroupID", "HallID");

            dgvAllAppointments.DataSource = _dtAppointments;
            lblRecordsCount.Text = (dgvAllAppointments.Rows.Count - 1).ToString();
        }

        public frmShowAllAppointments()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmShowAllAppointments_Load(object sender, EventArgs e)
        {
            dgvAllAppointments.DataSource = _dtAppointments;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = (dgvAllAppointments.Rows.Count - 1).ToString();

            if (dgvAllAppointments.Rows.Count > 0)
            {

                dgvAllAppointments.Columns[0].HeaderText = "ID";
                dgvAllAppointments.Columns[0].Width = 90;

                dgvAllAppointments.Columns[1].HeaderText = "Day";
                dgvAllAppointments.Columns[1].Width = 90;


                dgvAllAppointments.Columns[2].HeaderText = "Start Time";
                dgvAllAppointments.Columns[2].Width = 120;

                dgvAllAppointments.Columns[3].HeaderText = "End Time";
                dgvAllAppointments.Columns[3].Width = 120;


                dgvAllAppointments.Columns[4].HeaderText = "Group ID";
                dgvAllAppointments.Columns[4].Width = 90;

                dgvAllAppointments.Columns[5].HeaderText = "Hall ID";
                dgvAllAppointments.Columns[5].Width = 90;

            }
        }

        private void cbFilterBy_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "Appointment ID":
                    FilterColumn = "AppointmentID";
                    break;

                case "Day":
                    FilterColumn = "Day";
                    break;

                case "Start Time":
                    FilterColumn = "StartTime";
                    break;

                case "End Time":
                    FilterColumn = "EndTime";
                    break;

                case "Group ID":
                    FilterColumn = "GroupID";
                    break;

                case "Hall ID":
                    FilterColumn = "HallID";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }


            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAppointments.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvAllAppointments.Rows.Count.ToString();
                return;
            }


            if (FilterColumn != "Day")
                //in this case we deal with integer not string.

                _dtAppointments.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAppointments.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvAllAppointments.Rows.Count.ToString();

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
            if (cbFilterBy.Text == "Appointment ID" ||
                cbFilterBy.Text == "Group ID" || cbFilterBy.Text == "Hall ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void حذفالموعدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد انك تريد حذف الموعد " + dgvAllAppointments.CurrentRow.Cells[1].Value, "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (clsAppointment.DeleteAppointment((int)dgvAllAppointments.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("تم الحذف بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshGroupList();
                }

                else
                    MessageBox.Show("لم يتم الحذف.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void اضافةموعدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddNewAppointment frm = new frmAddNewAppointment();
            frm.ShowDialog();
            _RefreshGroupList();
        }
    }
}
