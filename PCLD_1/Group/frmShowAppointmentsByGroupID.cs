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

namespace PCLD_1.Group
{
    public partial class frmShowAppointmentsByGroupID : Form
    {
        private static int _GroupID = -1;
        private static DataTable _dtAllAppointments;
        private DataTable _dtAppointments;
        public frmShowAppointmentsByGroupID(int GroupID)
        {
            InitializeComponent();

            _GroupID = GroupID;
            _dtAllAppointments = clsAppointment.GetAppointmentsByGroupID(_GroupID);
            _dtAppointments = _dtAllAppointments.DefaultView.ToTable(false, "AppointmentID", "Day",
                "StartTime", "EndTime", "HallName");
        }

        private void _RefreshGroupList()
        {
            _dtAllAppointments = clsAppointment.GetAllAppointments();
            _dtAppointments = _dtAllAppointments.DefaultView.ToTable(false, "AppointmentID",
            "Day", "StartTime", "EndTime", "GroupName");

            dgvAllAppointments.DataSource = _dtAppointments;
            lblRecordsCount.Text = (dgvAllAppointments.Rows.Count - 1).ToString();
        }

        private void frmShowAppointmentsByGroupID_Load(object sender, EventArgs e)
        {
            dgvAllAppointments.DataSource = _dtAppointments;
            lblRecordsCount.Text = (dgvAllAppointments.Rows.Count - 1).ToString();

            if (dgvAllAppointments.Rows.Count > 0)
            {

                dgvAllAppointments.Columns[0].HeaderText = "ID";
                dgvAllAppointments.Columns[0].Width = 50;

                dgvAllAppointments.Columns[1].HeaderText = "Day";
                dgvAllAppointments.Columns[1].Width = 90;


                dgvAllAppointments.Columns[2].HeaderText = "Start Time";
                dgvAllAppointments.Columns[2].Width = 100;

                dgvAllAppointments.Columns[3].HeaderText = "End Time";
                dgvAllAppointments.Columns[3].Width = 100;


                dgvAllAppointments.Columns[4].HeaderText = "Hall Name";
                dgvAllAppointments.Columns[4].Width = 90;

            }
        }
    }
}
