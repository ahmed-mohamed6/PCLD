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

namespace PCLD_1.Appointments
{
    public partial class frmAddNewAppointment : Form
    {
        private clsAppointment _Appointment;
        public frmAddNewAppointment()
        {
            InitializeComponent();
        }
        private void _ResetDefualtValues()
        {

          
            lblTitle.Text = "حجز موعد";
            _Appointment = new clsAppointment();
            
            cbDay.SelectedIndex = 0;
            txtStartTime.Text = "";
            txtEndTime.Text = "";
            txtGroupID.Text = "";
            txtHallID.Text = "";

        }

        private void frmAddNewAppointment_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("هناك بعض الحقول الغير صحيحة ضع الماوس علي الايقونة الحمراء لرؤية التفاصيل", "خطأ في الصلاحيات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _Appointment.Day = (string)cbDay.SelectedItem;
            if (TimeSpan.TryParse(txtStartTime.Text, out TimeSpan startTime))
            {
                _Appointment.StartTime = startTime;
            }
            else
            {
                MessageBox.Show("خطأ, لقد استخدمت تنسيقا خاطئا للزمن (e.g., HH:mm:ss).");
            }
            
            if (TimeSpan.TryParse(txtEndTime.Text, out TimeSpan endTime))
            {
                _Appointment.EndTime = endTime;
            }
            else
            {
                MessageBox.Show("خطأ, لقد استخدمت تنسيقا خاطئا للزمن (e.g., HH:mm:ss).");
            }
            _Appointment.GroupID = int.Parse(txtGroupID.Text);
            _Appointment.HallID = int.Parse(txtHallID.Text);

            if (!_CheckTimes())
            {
                MessageBox.Show("خطأ : هذا الموعد غير متاح", "خطأ", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;

            }

            if (_Appointment.AddNewAppointment())
            {
                _ResetDefualtValues();
                MessageBox.Show("تم الحفظ بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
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

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtStartTime_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtStartTime.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtStartTime, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtStartTime, null);
            }
        }

        private void txtEndTime_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtEndTime.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEndTime, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtEndTime, null);
            }
        }

        private void txtGroupID_TextChanged(object sender, EventArgs e)
        {
            // Get the current text in the TextBox
            string input = txtGroupID.Text;

            // Filter out any non-digit characters
            string filteredInput = new string(input.Where(char.IsDigit).ToArray());

            // If the filtered text is different from the current text, update the TextBox
            if (input != filteredInput)
            {
                int selectionStart = txtGroupID.SelectionStart; // Store the cursor position
                txtGroupID.Text = filteredInput;               // Set the filtered text
                txtGroupID.SelectionStart = Math.Min(selectionStart, txtGroupID.Text.Length); // Restore the cursor position
            }
        }

        private void txtHallID_TextChanged(object sender, EventArgs e)
        {
            // Get the current text in the TextBox
            string input = txtHallID.Text;

            // Filter out any non-digit characters
            string filteredInput = new string(input.Where(char.IsDigit).ToArray());

            // If the filtered text is different from the current text, update the TextBox
            if (input != filteredInput)
            {
                int selectionStart = txtHallID.SelectionStart; // Store the cursor position
                txtHallID.Text = filteredInput;               // Set the filtered text
                txtHallID.SelectionStart = Math.Min(selectionStart, txtHallID.Text.Length); // Restore the cursor position
            }
        }

        private void txtGroupID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtGroupID.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtGroupID, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtGroupID, null);
            }

        }

        private void txtHallID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtHallID.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtHallID, "هذا الحقل مطلوب");
                return;
            }
            else
            {
                errorProvider1.SetError(txtHallID, null);
            }
        }

        private bool _CheckTimes()
        {
            return clsAppointment.IsSettingsValid(_Appointment.StartTime,
                _Appointment.EndTime,_Appointment.Day, _Appointment.HallID);
        }
    }
}
