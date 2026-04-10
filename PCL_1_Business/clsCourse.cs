using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PCL_1_DataAccess;

namespace PCL_1_Business
{
    public class clsCourse
    {
        private enum enMode { AddNew = 1, Update = 2 };
        private enMode _Mode = enMode.Update;

        public int CourseID {  get; set; }
        public string Name { get; set; }

        public clsCourse()
        {
            this.CourseID = -1;
            this.Name = string.Empty;

            _Mode = enMode.AddNew;  
        }

        private clsCourse(int CourseID,string Name)
        {
            this.CourseID = CourseID;
            this.Name = Name;

            _Mode= enMode.Update;
        }

        public bool _AddNewCourse()
        {
            this.CourseID = PCL_1_DataAccess.clsCourseData.AddNewCourse(this.Name);

            return this.CourseID != -1;
        }

        private bool _UpdateCourse()
        {
            return PCL_1_DataAccess.clsCourseData.UpdateCourse(this.CourseID, this.Name);
        }

        public static clsCourse Find(int CourseID)
        {
            string Name = "";
            

            if (PCL_1_DataAccess.clsCourseData.GetCourseInfoByID(CourseID, ref Name))
            {
                return new clsCourse(CourseID, Name);
            }
            else
                return null;

        }

        public static DataTable GetAllCourses()
        {
            return clsCourseData.GetAllCourses();
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCourse())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;
                    break;
                case enMode.Update:
                    return _UpdateCourse();
                    break;

            }
            return false;
        }

    }
}
