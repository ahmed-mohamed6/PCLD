using PCLD_1.Appointments;
using PCLD_1.Clases;
using PCLD_1.Halls;
using PCLD_1.Teachers;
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
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //This is the Students form

            frmStudents frm = new frmStudents();    
            frm.ShowDialog();
        }

        private void المجموعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGroups frm = new frmGroups();
            frm.ShowDialog();
        }

        private void الكورساتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAllCourses frm = new frmShowAllCourses();
            frm.ShowDialog();
        }

        private void القاعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAllHalls frm = new frmShowAllHalls();
            frm.ShowDialog();
        }

        private void الكورساتToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmShowAllCourses frm = new frmShowAllCourses();
            frm.ShowDialog();
        }

        private void المعلمينToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTeachers frm = new frmTeachers();
            frm.ShowDialog();
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            
        }

        private void المواعيدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAllAppointments frm = new frmShowAllAppointments();
            frm.ShowDialog();
        }
    }
}
