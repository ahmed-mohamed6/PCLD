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

namespace PCLD_1
{
    public partial class frmShowTeacherInfo : Form
    {

        private int _TeacherID = -1;
        private clsTeacher _Teacher;

        public frmShowTeacherInfo(int TeacherID)
        {
            InitializeComponent();
            _TeacherID = TeacherID;
        }

        private void _LoadTeachreData()
        {
            if (_TeacherID != -1)
            {
                _Teacher = clsTeacher.Find(_TeacherID);
            }
            else
            {
                MessageBox.Show("لم نتمكن من ايجاد هذا المعلم", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _SetTeacherInfo();
        }

        private void _SetTeacherInfo() { 
            lblGroupID.Text = _TeacherID.ToString();
            lblName.Text = _Teacher.Name;
            lblPhone.Text = _Teacher.Phone;
            lblAddress.Text = _Teacher.Address;
            lblPercentage.Text =_Teacher.Percentage.ToString();
            if(_Teacher.Gendor == 0)
            {
                rdMale.Checked = true;

            }else
                rdFemale.Checked = true ;
            rdFemale.Enabled = false;
            rdMale.Enabled = false;

        
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowTeacherInfo_Load(object sender, EventArgs e)
        {
            _LoadTeachreData();
        }
    }
}
