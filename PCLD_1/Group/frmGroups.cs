using PCLD_1.Group;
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
    public partial class frmGroups : Form
    {
        public frmGroups()
        {
            InitializeComponent();
        }

        private void btnShowGroups_Click(object sender, EventArgs e)
        {
            frmShowAllGroups frm = new frmShowAllGroups();
            frm.ShowDialog();
        }

        private void btnAddGroup_Click(object sender, EventArgs e)
        {
            frmAddUpdateGroup frm = new frmAddUpdateGroup();
            frm.ShowDialog();
        }
    }
}
