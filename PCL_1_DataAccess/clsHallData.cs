using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCL_1_DataAccess
{
    public class clsHallData
    {

        public static bool GetHallInfoByID(int HallID, ref string Name)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT * FROM Halls WHERE HallID = @HallID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@HallID", HallID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;

                    Name = (string)reader["Name"];


                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddNewHall(string Name)
        {
            //this function will return the new person id if succeeded and -1 if not.
            int HallID = -1;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"INSERT INTO [dbo].[Halls] ([Name])
            VALUES(@Name);
            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", Name);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    HallID = insertedID;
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

            return HallID;
        }

        public static bool UpdateHall(int HallID, string Name)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"UPDATE [dbo].[Halls] SET [Name] = @Name
                WHERE HallID = @HallID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@HallID", HallID);
            command.Parameters.AddWithValue("@Name", Name);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static DataTable GetAllHalls()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query =
              @"SELECT *  
				   FROM Halls ;";


            SqlCommand command = new SqlCommand(query, connection);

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
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static bool DeleteHall(int HallID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"Delete Halls 
                                where HallID = @HallID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@HallID", HallID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public static bool IsHallExist(int HallID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT Found=1 FROM Halls WHERE HallID = @HallID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@HallID", HallID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


    }
}
