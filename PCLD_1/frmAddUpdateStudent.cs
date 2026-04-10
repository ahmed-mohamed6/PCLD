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
    public partial class frmAddUpdateStudent : Form
    {
        public delegate void DataBackEventHandler(object sender, int StudentID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        public enum enGendor { Male = 0, Female = 1 };

        private enMode _Mode;
        private int _StudentID = -1;
        clsStudent _Student;
        public frmAddUpdateStudent(int StudentID)
        {
            _StudentID = StudentID;
            _Mode = enMode.Update;
            InitializeComponent();
        }
        public frmAddUpdateStudent()
        {
            _Mode = enMode.AddNew;
            InitializeComponent();
        }
        private void _ResetDefualtValues()
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "اضافة طالب جديد";
                _Student = new clsStudent();
            }
            else
            {
                lblTitle.Text = "تعديل طالب";
            }

            txtAddress.Text = "";
            txtStudentName.Text = "";
            txtGroup.Text = "";
            txtPhone.Text = "";

        }
        private void _LoadData()
        {
            _Student = clsStudent.Find(_StudentID);
            if (_Student == null) 
            {
                MessageBox.Show("لا يوجد طالب بهذا الكود" + _StudentID, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
            }
            else
            {
                lblGroupID.Text = _StudentID.ToString();
                txtStudentName.Text = _Student.Name;
                txtGroup.Text = "Waiting for implementation";
                txtPhone.Text = _Student.Phone;
                txtAddress.Text = _Student.Address;
                if (_Student.Gendor == 0)
                    rdMale.Checked = true;
                else rdFemale.Checked = true;

            }
        }



        private void frmAddUpdateStudent_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            if (_Mode == enMode.Update)
                _LoadData();

        }

        private void txtStudentName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtStudentName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtStudentName, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtStudentName, null);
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren() && (rdFemale.Checked == false || rdMale.Checked == false))
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("هناك بعض الحقول الغير صحيحة ضع الماوس علي الايقونة الحمراء لرؤية التفاصيل", "خطأ في الصلاحيات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            
            _Student.Name = txtStudentName.Text;
            _Student.Phone = txtPhone.Text;
            _Student.Address = txtAddress.Text;
            
            if (rdMale.Checked == true)
                _Student.Gendor = 0;
            else _Student.Gendor = 1;

            if (_Student.Save())
            {
                lblGroupID.Text = _Student.StudentID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "تعديل الطالب";

                MessageBox.Show("تم الحفظ بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Student.StudentID);
            }
            else
                MessageBox.Show("خطأ : لم يتم الحفظ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
