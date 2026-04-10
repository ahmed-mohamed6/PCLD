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

namespace PCLD_1.Teachers
{
    public partial class frmAddUpdateTeacher : Form
    {

        public delegate void DataBackEventHandler(object sender, int TeacherID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        public enum enGendor { Male = 0, Female = 1 };

        private enMode _Mode;
        private int _TeacherID = -1;
        clsTeacher _Teacher;
        public frmAddUpdateTeacher(int TeacherID)
        {
            InitializeComponent();
            _TeacherID = TeacherID;

            _Mode = enMode.Update;
        }
        public frmAddUpdateTeacher()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        private void _ResetDefualtValues()
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "اضافة معلم جديد";
                _Teacher = new clsTeacher();
            }
            else
            {
                lblTitle.Text = "تعديل معلم";
            }

            txtAddress.Text = "";
            txtTeacherName.Text = "";
            txtPercentage.Text = "";
            txtPhone.Text = "";

        }

        private void _LoadData()
        {
            _Teacher = clsTeacher.Find(_TeacherID);
            if (_Teacher == null)
            {
                MessageBox.Show("لا يوجد معلم بهذا الكود" + _TeacherID ,"خطأ",
                    MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                this.Close();
            }
            else
            {
                lblStudentID.Text = _TeacherID.ToString();
                txtTeacherName.Text = _Teacher.Name;
                txtPercentage.Text = _Teacher.Percentage.ToString();
                txtPhone.Text = _Teacher.Phone;
                txtAddress.Text = _Teacher.Address;
                if(_Teacher.Gendor == 0)
                    rdMale.Checked= true;
                else rdFemale.Checked= true;

            }
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void frmAddUpdateTeacher_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void txtTeacherName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTeacherName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTeacherName, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtTeacherName, null);
            }
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPhone.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtPhone, null);
            }
        }

        private void txtPercentage_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPercentage.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPercentage, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtPercentage, null);
            }
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAddress.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAddress, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtAddress, null);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren() && (rdFemale.Checked == false || rdMale.Checked == false))
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("هناك بعض الحقول الغير صحيحة ضع الماوس علي الايقونة الحمراء لرؤية التفاصيل", "خطأ في الصلاحيات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _Teacher.Name = txtTeacherName.Text;
            _Teacher.Phone =txtPhone.Text;
            _Teacher.Address = txtAddress.Text;
            _Teacher.Percentage = int.Parse(txtPercentage.Text);
            if (rdMale.Checked == true)
                _Teacher.Gendor = 0;
            else _Teacher.Gendor = 1;

            if (_Teacher.Save())
            {
                lblStudentID.Text = _Teacher.TeacherID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "تعديل المعلم";

                MessageBox.Show("تم الحفظ بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Teacher.TeacherID);
            }
            else
                MessageBox.Show("خطأ : لم يتم الحفظ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
