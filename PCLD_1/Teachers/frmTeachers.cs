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
    public partial class frmTeachers : Form
    {
        public frmTeachers()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddUpdateTeacher frm = new frmAddUpdateTeacher();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            frmShowAllTeachers frm = new frmShowAllTeachers();
            frm.ShowDialog();
        }

        private void btnFindTeacher_Click(object sender, EventArgs e)
        {

        }
    }
}
