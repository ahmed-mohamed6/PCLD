using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PCL_1_DataAccess;

namespace PCL_1_Business
{
    public class clsTeacher
    {
        private enum enMode { AddNew = 1, Update = 2 };
        private enMode _Mode = enMode.Update;

        public int TeacherID { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public byte Gendor { get; set; }
        public int Percentage { get; set; }
        public clsTeacher()
        {
            TeacherID = -1;
            Name = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
            Gendor = 0;
            Percentage = 0;

            _Mode = enMode.AddNew;
        }
        private clsTeacher(int TeacherID, string Name, string Phone, string Address,int Percentage, byte Gendor)
        {
            this.TeacherID = TeacherID;
            this.Name = Name;
            this.Phone = Phone;
            this.Address = Address;
            this.Percentage = Percentage;
            this.Gendor = Gendor;

            _Mode = enMode.Update;
        }

        private bool _AddNewTeacher()
        {
            this.TeacherID = PCL_1_DataAccess.clsTeacherData.AddNewTeacher(this.Name,this.Address,this.Phone
                ,this.Percentage,this.Gendor);

            return this.TeacherID != -1;
        }

        private bool _UpdateTeacher()
        {
            return PCL_1_DataAccess.clsTeacherData.UpdateTeacher(this.TeacherID,this.Name,this.Gendor,
                this.Address,this.Phone,this.Percentage);
        }

        static public DataTable GetAllTeachers()
        {
            return clsTeacherData.GetAllTeachers();
        }

        static public bool DeleteTeacher(int TeacherID)
        {
            return clsTeacherData.DeleteTeacher(TeacherID);
        }

        static public clsTeacher Find(int TeacherID)
        {
            string Name = "";
            string Phone = "";
            string Address = "";
            byte Gendor = 0;
            int Percentage = 0;

            if (PCL_1_DataAccess.clsTeacherData.GetTeacherInfoByID(TeacherID,ref Name,
                ref Phone,ref Address,ref Percentage,ref Gendor))
            {
                return new clsTeacher(TeacherID, Name, Phone, Address, Percentage, Gendor);
            }
            else
                return null;

        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTeacher())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;
                    break;
                case enMode.Update:
                    return _UpdateTeacher();
                    break;

            }
            return false;
        }


    }
}
