using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PCL_1_DataAccess
{
    public class clsAppointmentData
    {
        public static bool GetAppointmentInfoByID(int AppointmentID, ref string Day, ref TimeSpan StartTime
            , ref TimeSpan EndTime, ref int HallID, ref int GroupID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT * FROM Appointments WHERE AppointmentID = @AppointmentID";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AppointmentID", AppointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    Day = (string)reader["Day"];
                    StartTime = (TimeSpan)reader["StartTime"];
                    EndTime = (TimeSpan)reader["EndTime"];
                    GroupID = (int)reader["GroupID"];
                    HallID = (int)reader["HallID"];

                }
                else
                {
                    // The record was not found
                    IsFound = false;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }


        public static int AddNewAppointment(string Day, TimeSpan StartTime , TimeSpan EndTime , int GroupID , int HallID)
        {
            //this function will return the new person id if succeeded and -1 if not.
            int AppointmentID = -1;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"
                           INSERT INTO [dbo].[Appointments]
                           ([Day],[StartTime],[EndTime],[GroupID],[HallID])
                           VALUES(@Day , @StartTime, @EndTime , @GroupID , @HallID);
                        SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Day", Day);
            command.Parameters.AddWithValue("@StartTime", StartTime);
            command.Parameters.AddWithValue("@EndTime", EndTime);
            command.Parameters.AddWithValue("@GroupID", GroupID);
            command.Parameters.AddWithValue("@HallID", HallID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    AppointmentID = insertedID;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }

            finally
            {
                connection.Close();
            }

            return AppointmentID;
        }

        public static bool DeleteAppointment(int AppointmentID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string Query = "DELETE FROM [dbo].[Appointments] WHERE AppointmentID = @AppointmentID;";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@AppointmentID",AppointmentID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static DataTable GetAllAppointments()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection( DataSettings.ConnectionString );
            string Query = "Select *from Appointments;";
            SqlCommand command = new SqlCommand(Query,connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAllPeriods()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);
            string Query = "Select StartTime,EndTime,Day,HallID From Appointments;";
            SqlCommand command = new SqlCommand(Query, connection);

            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static DataTable GetAppointmentsByHallID(int HallID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);
            string Query = "SELECT Appointments.AppointmentID, Appointments.Day," +
                " Appointments.StartTime, Appointments.EndTime, Groups.Name as GroupName" +
                " FROM     Appointments INNER JOIN" +
                " Groups ON Appointments.GroupID = Groups.GroupID INNER JOIN" +
                " Halls ON Appointments.HallID = Halls.HallID" +
                " where Halls.HallID = @HallID;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@HallID",HallID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
        
        public static DataTable GetAppointmentsByGroupID(int GroupID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);
            string Query = "SELECT Appointments.AppointmentID, Appointments.Day," +
                " Appointments.StartTime, Appointments.EndTime, Halls.Name as HallName" +
                " FROM     Appointments INNER JOIN" +
                " Groups ON Appointments.GroupID = Groups.GroupID INNER JOIN" +
                " Halls ON Appointments.HallID = Halls.HallID" +
                " where Groups.GroupID = @GroupID;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@GroupID",GroupID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();

            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }



    }
}
