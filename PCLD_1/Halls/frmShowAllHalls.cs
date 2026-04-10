using PCL_1_Business;
using PCLD_1.Clases;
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
    public partial class frmShowAllHalls : Form
    {

        private static DataTable _dtAllHalls = clsHall.GetAllHalls();
        private DataTable _dtHalls = _dtAllHalls.DefaultView.ToTable(false, "HallID", "Name");

        private void _RefreshHallsList()
        {
            _dtAllHalls = clsHall.GetAllHalls();
            _dtHalls = _dtAllHalls.DefaultView.ToTable(false, "HallID", "Name");

            dgvHalls.DataSource = _dtHalls;
            lblRecordsCount.Text = (dgvHalls.Rows.Count - 1).ToString();
        }

        public frmShowAllHalls()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowAllHalls_Load(object sender, EventArgs e)
        {
            dgvHalls.DataSource = _dtHalls;
            lblRecordsCount.Text = (dgvHalls.Rows.Count - 1).ToString();

            if (dgvHalls.Rows.Count > 0)
            {
                dgvHalls.Columns[0].HeaderText = "Hall ID";
                dgvHalls.Columns[0].Width = 110;
                dgvHalls.Columns[1].HeaderText = "Hall Name";
                dgvHalls.Columns[1].Width = 110;

            }
        }

        private void تعديلالمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateHall frm = new frmAddUpdateHall((int)dgvHalls.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshHallsList();
        }

        private void اضافةمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateHall frm = new frmAddUpdateHall();
            frm.ShowDialog();
            _RefreshHallsList();
        }

        private void عرضمواعيدالمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAppointmentsByHallID frm = 
                new frmShowAppointmentsByHallID((int)dgvHalls.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
