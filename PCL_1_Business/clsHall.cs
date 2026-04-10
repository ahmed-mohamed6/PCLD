using PCL_1_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCL_1_Business
{
    public class clsHall
    {
        private enum enMode { AddNew = 1, Update = 2 };
        private enMode _Mode = enMode.Update;

        public int HallID { get; set; }
        public string Name { get; set; }

        public clsHall()
        {
            this.HallID = -1;
            this.Name = string.Empty;

            _Mode = enMode.AddNew;
        }

        private clsHall(int HallID, string Name)
        {
            this.HallID = HallID;
            this.Name = Name;

            _Mode = enMode.Update;
        }

        public bool _AddNewHall()
        {
            this.HallID = PCL_1_DataAccess.clsHallData.AddNewHall(this.Name);

            return this.HallID != -1;
        }

        private bool _UpdateHall()
        {
            return PCL_1_DataAccess.clsHallData.UpdateHall(this.HallID, this.Name);
        }

        public static clsHall Find(int HallID)
        {
            string Name = "";


            if (PCL_1_DataAccess.clsHallData.GetHallInfoByID(HallID, ref Name))
            {
                return new clsHall(HallID, Name);
            }
            else
                return null;

        }

        public static DataTable GetAllHalls()
        {
            return clsHallData.GetAllHalls();
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewHall())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;
                    break;
                case enMode.Update:
                    return _UpdateHall();
                    break;

            }
            return false;
        }
    }
}
