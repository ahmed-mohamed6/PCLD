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
    public partial class frmAddUpdateCourse : Form
    {


        public delegate void DataBackEventHandler(object sender, int CourseID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        public enum enGendor { Male = 0, Female = 1 };

        private enMode _Mode;
        private int _CourseID = -1;
        clsCourse _Course;

        public frmAddUpdateCourse()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdateCourse(int CourseID)
        {
            InitializeComponent();
            _CourseID = CourseID;
            _Mode = enMode.Update;

        }

        private void _ResetDefualtValues()
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "اضافة كورس جديد";
                _Course = new clsCourse();
            }
            else
            {
                lblTitle.Text = "تعديل كورس";
            }

            
            txtHallName.Text = "";

        }

        private void _LoadData()
        {
            _Course = clsCourse.Find(_CourseID);
            if (_Course == null)
            {
                MessageBox.Show("لا يوجد كورس بهذا الكود" + _CourseID, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
            }
            else
            {
               lblCourseID.Text = _CourseID.ToString();
               txtHallName.Text = _Course.Name;

            }
        }

        private void frmAddUpdateCourse_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("هناك بعض الحقول الغير صحيحة ضع الماوس علي الايقونة الحمراء لرؤية التفاصيل", "خطأ في الصلاحيات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _Course.Name = txtHallName.Text;
            

            if (_Course.Save())
            {
                lblCourseID.Text = _Course.CourseID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "تعديل الكورس";

                MessageBox.Show("تم الحفظ بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Course.CourseID);
            }
            else
                MessageBox.Show("خطأ : لم يتم الحفظ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void txtCourseName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtHallName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtHallName, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtHallName, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
