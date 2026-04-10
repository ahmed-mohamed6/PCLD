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

namespace PCLD_1.Halls
{
    public partial class frmAddUpdateHall : Form
    {

        public delegate void DataBackEventHandler(object sender, int HallID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        public enum enGendor { Male = 0, Female = 1 };

        private enMode _Mode;
        private int _HallID = -1;
        clsHall _Hall;


        public frmAddUpdateHall()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdateHall(int HallID)
        {
            InitializeComponent();
            _HallID = HallID;   
            _Mode = enMode.Update;
        }

        private void _ResetDefualtValues()
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "اضافة قاعة جديد";
                _Hall = new clsHall();
            }
            else
            {
                lblTitle.Text = "تعديل قاعة";
            }


            txtHallName.Text = "";

        }

        private void _LoadData()
        {
            _Hall = clsHall.Find(_HallID);
            if (_Hall == null)
            {
                MessageBox.Show("لا يوجد قاعة بهذا الكود" + _HallID, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
            }
            else
            {
                lblHallID.Text = _HallID.ToString();
                txtHallName.Text = _Hall.Name;

            }
        }



        private void frmAddUpdateHall_Load(object sender, EventArgs e)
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

            _Hall.Name = txtHallName.Text;


            if (_Hall.Save())
            {
                lblHallID.Text = _Hall.HallID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "تعديل القاعة";

                MessageBox.Show("تم الحفظ بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Hall.HallID);
            }
            else
                MessageBox.Show("خطأ : لم يتم الحفظ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void txtHallName_Validating(object sender, CancelEventArgs e)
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
