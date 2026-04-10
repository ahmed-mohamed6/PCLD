using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PCL_1_Business;
using PCLD_1.Properties;

namespace PCLD_1
{
    public partial class frmAddUpdateGroup : Form
    {
        public delegate void DataBackEventHandler(object sender, int GroupID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        public enum enGendor { Male = 0, Female = 1 };

        private enMode _Mode;
        private int _GroupID = -1;
        clsGroup _Group;

        public frmAddUpdateGroup(int GroupID)
        {
            InitializeComponent();
            _GroupID = GroupID;
            _Mode = enMode.Update;
        }
        public frmAddUpdateGroup()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        private void _ResetDefualtValues()
        {

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "اضافة مجموعة جديدة";
                _Group = new clsGroup();
            }
            else
            {
                lblTitle.Text = "تعديل مجموعة";
            }

            lblGroupID.Text = "؟؟";
            txtGroupName.Text = "";
            txtSubjectName.Text = "";
            txtTeacherName.Text = "";
            txtFees.Text = "";

        }

        private void _LoadData()
        {

            _Group = clsGroup.Find(_GroupID);

            if (_Group == null)
            {
                MessageBox.Show("لا توجد مجموعة كودها " + _GroupID, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            //the following code will not be executed if the person was not found
            lblGroupID.Text = _GroupID.ToString();
            txtGroupName.Text = _Group.Name;
            txtSubjectName.Text = _Group.CourseID.ToString();
            txtTeacherName.Text = _Group.TeacherID.ToString();
            txtFees.Text = _Group.Fees.ToString();
        }

        private void frmAddUpdateGroup_Load(object sender, EventArgs e)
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


            _Group.Name = txtGroupName.Text;
            _Group.TeacherID = int.Parse(txtTeacherName.Text);
            _Group.CourseID = int.Parse(txtSubjectName.Text);
            _Group.Fees = float.Parse(txtFees.Text);

            if (_Group.Save())
            {
                lblGroupID.Text = _Group.GroupID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "تعديل المجموعة";

                MessageBox.Show("تم الحفظ بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Group.GroupID);
            }
            else
                MessageBox.Show("خطأ : لم يتم الحفظ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {

            // First: set AutoValidate property of your Form to EnableAllowFocusChange in designer 
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "هذا الحقل مطلوب ");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtGroupName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtGroupName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtGroupName, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtGroupName, null);
            }
        }

        private void txtSubjectName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSubjectName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSubjectName, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtSubjectName, null);
            }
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

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtFees, null);
            }
        }

        private void txtFees_TextChanged(object sender, EventArgs e)
        {
            // Get the current text in the TextBox
            string input = txtFees.Text;

            // Filter out any non-digit characters
            string filteredInput = new string(input.Where(char.IsDigit).ToArray());

            // If the filtered text is different from the current text, update the TextBox
            if (input != filteredInput)
            {
                int selectionStart = txtFees.SelectionStart; // Store the cursor position
                txtFees.Text = filteredInput;               // Set the filtered text
                txtFees.SelectionStart = Math.Min(selectionStart, txtFees.Text.Length); // Restore the cursor position
            }
        }


    }
}