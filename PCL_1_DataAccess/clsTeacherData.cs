using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCL_1_DataAccess
{
    public class clsTeacherData
    {
        public static bool GetTeacherInfoByID(int TeacherID, ref string Name, ref string Phone,
            ref string Address, ref int Percentage, ref byte Gendor)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT * FROM Teachers WHERE TeacherID = @TeacherID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherID", TeacherID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;

                    Name = (string)reader["Name"];
                    Phone = (string)reader["Phone"];
                    Percentage = (int)reader["Percentage"];
                    Address = (string)reader["Address"];
                    Gendor = (byte)reader["Gendor"];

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

        public static int AddNewTeacher(string Name, string Address, string Phone, int Percentage
            , byte Gendor)
        {
            //this function will return the new person id if succeeded and -1 if not.
            int TeacherID = -1;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"INSERT INTO [dbo].[Teachers] ([Name],[Phone],[Address],[Percentage],[Gendor])
                VALUES(@Name,@Phone,@Address,@Percentage,@Gendor);
            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("Percentage", Percentage);



            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    TeacherID = insertedID;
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

            return TeacherID;
        }

        public static bool UpdateTeacher(int TeacherID, string Name, byte Gendor,
            string Address, string Phone, int Percentage)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"UPDATE [dbo].[Teachers] SET [Name] = @Name,[Phone] = @Phone,[Address] = @Address,[Percentage] = @Percentage 
                    ,[Gendor] = @Gendor  WHERE TeacherID = @TeacherID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherID", TeacherID);
            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Percentage", Percentage);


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

        public static DataTable GetAllTeachers()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query =
              @"SELECT TeacherID ,Name,Phone,Address,Percentage,
                CASE Gendor
                WHEN 0 THEN 'معلم'
                WHEN 1 THEN 'معلمة'
               
       END AS Gendor 
			    FROM Teachers;";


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

        public static bool DeleteTeacher(int TeacherID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"Delete Teachers 
                                where TeacherID = @TeacherID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherID", TeacherID);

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

        public static bool IsTeacherExist(int TeacherID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT Found=1 FROM Teachers WHERE TeacherID = @TeacherID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherID", TeacherID);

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
