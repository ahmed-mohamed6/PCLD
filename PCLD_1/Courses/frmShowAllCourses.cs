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

namespace PCLD_1.Clases
{
    public partial class frmShowAllCourses : Form
    {

        private static  DataTable _dtAllCourses = clsCourse.GetAllCourses();
        private DataTable _dtCourses = _dtAllCourses.DefaultView.ToTable(false,"CourseID","Name");

        private void _RefreshCoursesList()
        {
              _dtAllCourses = clsCourse.GetAllCourses();
              _dtCourses = _dtAllCourses.DefaultView.ToTable(false, "CourseID", "Name");

            dgvCourses.DataSource = _dtCourses;
            lblRecordsCount.Text = (dgvCourses.Rows.Count - 1).ToString();
        }

    public frmShowAllCourses()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowAllClases_Load(object sender, EventArgs e)
        {
            dgvCourses.DataSource = _dtCourses;
            lblRecordsCount.Text = (dgvCourses.Rows.Count - 1).ToString();

            if (dgvCourses.Rows.Count > 0)
            {
                dgvCourses.Columns[0].HeaderText = "Course ID";
                dgvCourses.Columns[0].Width = 110;
                dgvCourses.Columns[1].HeaderText = "Course Name";
                dgvCourses.Columns[1].Width = 110;

            }
        }

        private void اضافةمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateCourse frm = new frmAddUpdateCourse();  
            frm.ShowDialog();
            _RefreshCoursesList();
        }

        private void تعديلالمجموعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateCourse frm =new frmAddUpdateCourse((int)dgvCourses.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshCoursesList();
        }
    }
}
