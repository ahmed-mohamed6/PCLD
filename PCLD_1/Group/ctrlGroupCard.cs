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
    public partial class ctrlGroupCard : UserControl
    {
        private int _GroupID = -1;
        private clsGroup _Group;
        public ctrlGroupCard()
        {
            InitializeComponent();
               
        }

        private void _SetGroupInfo()
        {
            lblGroupID.Text = _Group.GroupID.ToString();
            lblGroupName.Text = _Group.Name;
            lblTeacher.Text = _Group.TeacherID.ToString();
            lblCourse.Text = _Group.CourseID.ToString();
            
        }

        public void LoadGroupInfo(int GroupID)
        {
            if (GroupID != -1)
            {
                _Group = clsGroup.Find(GroupID);
            }
            else
            {
                MessageBox.Show("لم نتمكن من ايجاد هذه المجموعة", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _SetGroupInfo();
        }

        private void ctrlGroupCard_Load(object sender, EventArgs e)
        {
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
