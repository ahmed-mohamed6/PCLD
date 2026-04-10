using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCL_1_DataAccess
{
    public class clsGroupData
    {
        public static bool GetGroupInfoByID(int GroupID, ref string Name, ref float Fees,
            ref int TeacherID, ref int CourseID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT * FROM Groups WHERE GroupID = @GroupID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@GroupID", GroupID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;

                    Name = (string)reader["Name"];
                    Fees = Convert.ToSingle(reader["Fees"]);
                    CourseID = (int)reader["CourseID"];
                    TeacherID = (int)reader["TeacherID"];
                   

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
        
        public static bool GetGroupInfoByName(ref int GroupID, string Name, ref double Fees,
            ref int TeacherID, ref int CourseID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT * FROM Groups WHERE Name = @Name";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", Name);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;

                    GroupID = (int)reader["GroupID"];
                    Fees = (double)reader["Fees"];
                    CourseID = (int)reader["CourseID"];
                    TeacherID = (int)reader["TeacherID"];
                   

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

        public static int AddNewGroup(string Name,double Fees,int TeacherID,int CourseID)
        {
            //this function will return the new person id if succeeded and -1 if not.
            int GroupID = -1;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"
                            INSERT INTO [dbo].[Groups]
                            ([Name],[Fees],[TeacherID],[CourseID]) 
                            VALUES(@Name,@Fees,@TeacherID,@CourseID);
            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Fees", Fees);
            command.Parameters.AddWithValue("@TeacherID", TeacherID);
            command.Parameters.AddWithValue("@CourseID", CourseID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    GroupID = insertedID;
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

            return GroupID;
        }

        public static bool UpdateGroup(int GroupID, string Name , double Fees ,int CourseID, int TeacherID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"UPDATE [dbo].[Groups]SET [Name] = @Name,[Fees] = @Fees,
                [TeacherID] = @TeacherID,[CourseID] =@CourseID
                    WHERE GroupID = @GroupID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@GroupID", GroupID);
            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Fees", Fees);
            command.Parameters.AddWithValue("@TeacherID", TeacherID);
            command.Parameters.AddWithValue("@CourseID", CourseID);
            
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

        public static DataTable GetAllGroups()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query =
              @"SELECT *from Groups";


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

        public static bool DeleteGroup(int GroupID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"Delete Groups 
                                where GroupID = @GroupID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@GroupID", GroupID);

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

        public static bool IsGroupExist(int GroupID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT Found=1 FROM Groups WHERE GroupID = @GroupID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@GroupID", GroupID);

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
