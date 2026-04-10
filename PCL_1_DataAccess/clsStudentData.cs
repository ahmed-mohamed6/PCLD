using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCL_1_DataAccess
{
    public class clsStudentData
    {
        public static bool GetStudentInfoByID(int StudentID, ref string Name ,ref string Phone ,
            ref string Address,ref string ParentPhone,ref short Gendor)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT * FROM Students WHERE StudentID = @StudentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentID", StudentID);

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
                    ParentPhone = (string)reader["ParentPhone"];
                    Address = (string)reader["Address"];
                    Gendor = (short)reader["Gendor"];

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

        public static int AddNewStudent(string Name ,string Address, string Phone,string ParentPhone
            ,int Gendor)
        {
            //this function will return the new person id if succeeded and -1 if not.
            int StudentID = -1;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"INSERT INTO [dbo].[Students] ([Name],[Phone],[Address],[ParentPhone],[Gendor])
            VALUES(@Name,@Phone,@Address,@ParentPhone,@Gendor);
            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name",Name);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@ParentPhone", ParentPhone);

            

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    StudentID = insertedID;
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

            return StudentID;
        }

        public static bool UpdateStudent(int StudentID, string Name,short Gendor,
            string Address, string Phone,string ParentPhone)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"UPDATE [dbo].[Students] SET [Name] = @Name,[Phone] = @Phone,
                [Address] = @Address,[ParentPhone] = @ParentPhone,[Gendor] = @Gendor 
                    WHERE StudentID = @StudentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@ParentPhone", ParentPhone);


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

        public static DataTable GetAllStudents()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query =
              @"SELECT Students.StudentID, Students.Name,
                Students.Gendor,  
				  CASE
                  WHEN Students.Gendor = 0 THEN 'Male'
                  ELSE 'Female'
                  END as GendorCaption ,
			   Students.Phone,Students.ParentPhone,Students.Address FROM Students ";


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

        public static bool DeleteStudent(int StudentID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = @"Delete Students 
                                where StudentID = @StudentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentID", StudentID);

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

        public static bool IsStudentExist(int StudentID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataSettings.ConnectionString);

            string query = "SELECT Found=1 FROM Students WHERE StudentID = @StudentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentID", StudentID);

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
