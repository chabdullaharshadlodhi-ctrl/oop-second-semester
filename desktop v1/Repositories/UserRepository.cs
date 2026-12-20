using System.Data.SqlClient;
using HospitalManagement.Model;

namespace HospitalManagement.Repositories
{
    public class UserRepository
    {
        // Create (save)
        public static bool Create(MUser user)
        {
            using (SqlConnection conn = new SqlConnection(PatientRepository.DbConnection))
            {
                string query = "INSERT INTO Users (Name, Password, Role, PatientId)" +
                               " VALUES (@Name, @Password, @Role, @PatientId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", user.name);
                cmd.Parameters.AddWithValue("@Password", user.password);
                cmd.Parameters.AddWithValue("@Role", user.role);
                cmd.Parameters.AddWithValue("@PatientId", user.patientId);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        // Delete the login account linked to a patient
        public static bool DeleteByPatientId(int patientId)
        {
            using (SqlConnection conn = new SqlConnection(PatientRepository.DbConnection))
            {
                string query = "DELETE FROM Users WHERE Role = 'Patient' AND PatientId = @PatientId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PatientId", patientId);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        // Search by username (returns null if not found)
        public static MUser GetByName(string name)
        {
            MUser user = null;
            using (SqlConnection conn = new SqlConnection(PatientRepository.DbConnection))
            {
                string query = "SELECT Name, Password, Role, PatientId FROM Users WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read()) // If a record is found
                {
                    string userName = reader["Name"].ToString();
                    string password = reader["Password"].ToString();
                    string role = reader["Role"].ToString();
                    int patientId = System.Convert.ToInt32(reader["PatientId"]);
                    user = new MUser(userName, password, role, patientId);
                }
                reader.Close();
            }
            return user;
        }

        // Search by linked patient ID (returns null if not found)
        public static MUser GetByPatientId(int patientId)
        {
            MUser user = null;
            using (SqlConnection conn = new SqlConnection(PatientRepository.DbConnection))
            {
                string query = "SELECT Name, Password, Role, PatientId FROM Users WHERE PatientId = @PatientId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PatientId", patientId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read()) // If a record is found
                {
                    string userName = reader["Name"].ToString();
                    string password = reader["Password"].ToString();
                    string role = reader["Role"].ToString();
                    int id = System.Convert.ToInt32(reader["PatientId"]);
                    user = new MUser(userName, password, role, id);
                }
                reader.Close();
            }
            return user;
        }
    }
}
