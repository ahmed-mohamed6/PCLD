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

namespace PCLD_1.Halls
{
    public partial class frmShowAppointmentsByHallID : Form
    {
        private static int _HallID = -1;
        private static DataTable _dtAllAppointments;
        //only select the columns that you want to show in the grid
        private DataTable _dtAppointments;
        private void _RefreshGroupList()
        {
            _dtAllAppointments = clsAppointment.GetAllAppointments();
            _dtAppointments = _dtAllAppointments.DefaultView.ToTable(false, "AppointmentID",
            "Day", "StartTime", "EndTime", "GroupName");

            dgvAllAppointments.DataSource = _dtAppointments;
            lblRecordsCount.Text = (dgvAllAppointments.Rows.Count - 1).ToString();
        }
        public frmShowAppointmentsByHallID(int HallID)
        {
            InitializeComponent();

            _HallID = HallID;
            _dtAllAppointments = clsAppointment.GetAppointmentsByHallID(_HallID);
            _dtAppointments = _dtAllAppointments.DefaultView.ToTable(false, "AppointmentID",
            "Day", "StartTime", "EndTime", "GroupName");


        }

        private void frmShowAppointmentsByHallID_Load(object sender, EventArgs e)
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


                dgvAllAppointments.Columns[4].HeaderText = "Group Name";
                dgvAllAppointments.Columns[4].Width = 90;


            }
        }
    }
}
