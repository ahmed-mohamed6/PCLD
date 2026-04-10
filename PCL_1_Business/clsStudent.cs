using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PCL_1_DataAccess;

namespace PCL_1_Business
{
    public class clsStudent 
    {
        private enum enMode { AddNew = 1, Update = 2 };
        private enMode _Mode = enMode.Update;

        public int StudentID { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string ParentPhone { get; set; }
        public short Gendor { get; set; }
        public clsStudent() {
            StudentID = -1;
            Name = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
            ParentPhone = string.Empty;
            Gendor = 0;

            _Mode = enMode.AddNew;
        }
        private clsStudent(int StudentID,string Name,string Phone,string Address,string ParentPhone,short Gendor)
        {
            this.StudentID = StudentID;
            this.Name = Name;
            this.Phone = Phone;
            this.Address = Address;
            this.ParentPhone = ParentPhone;
            this.Gendor = Gendor;

            _Mode = enMode.Update;
        }

        private bool _AddNewStudent()
        {
            this.StudentID = PCL_1_DataAccess.clsStudentData.AddNewStudent(this.Name,this.Address,
                this.Phone,this.ParentPhone,this.Gendor);

            return this.StudentID != -1;
        }

        private bool _UpdateStudent()
        {
            return PCL_1_DataAccess.clsStudentData.UpdateStudent(this.StudentID,this.Name,this.Gendor
                ,this.Address,this.Phone,this.ParentPhone);
        }

        static public clsStudent Find(int StudentID)
        {
            string Name = "";
            string Phone = "";
            string ParentPhone = "", Address = "";
            short Gendor = 0;

            if (PCL_1_DataAccess.clsStudentData.GetStudentInfoByID(StudentID, ref Name,
                ref Phone, ref Address, ref ParentPhone, ref Gendor))
            {
                return new clsStudent(StudentID, Name, Phone, Address, ParentPhone, Gendor);
            }
            else
                return null;

        }

        static public System.Data.DataTable GetAllStudents()
        {
            return PCL_1_DataAccess.clsStudentData.GetAllStudents();
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewStudent())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;
                    break;
                case enMode.Update:
                    return _UpdateStudent();
                    break;

            }
            return false;
        }
    }
}
