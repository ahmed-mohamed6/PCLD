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
    public partial class frmGroupInfo : Form
    {
        private int _GroupID = -1;
        public frmGroupInfo(int GroupID)
        {
            InitializeComponent();
            _GroupID = GroupID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmGroupInfo_Load(object sender, EventArgs e)
        {
            ctrlGroupCard1.LoadGroupInfo(_GroupID);
        }

    }
}
