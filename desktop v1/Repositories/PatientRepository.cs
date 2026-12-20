using System.Collections.Generic;
using System.Data.SqlClient;
using HospitalManagement.Model;

namespace HospitalManagement.Repositories
{
    public class PatientRepository
    {
        // Same idea as the file path in file handling:
        // it tells which database to connect to.
        // Change the server name to the one shown in your SSMS.
        public static string DbConnection = "Server=localhost\\SQLEXPRESS;Database=HospitalDB;Trusted_Connection=True;";

        // Create (save)
        public static bool Create(Patient p)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Patient (Id, Name, Age, Disease)" +
                               " VALUES (@Id, @Name, @Age, @Disease)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", p.id);
                cmd.Parameters.AddWithValue("@Name", p.name);
                cmd.Parameters.AddWithValue("@Age", p.age);
                cmd.Parameters.AddWithValue("@Disease", p.disease);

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

        // Update
        public static bool Update(Patient p)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Patient SET Name=@Name, Age=@Age, Disease=@Disease WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", p.id);
                cmd.Parameters.AddWithValue("@Name", p.name);
                cmd.Parameters.AddWithValue("@Age", p.age);
                cmd.Parameters.AddWithValue("@Disease", p.disease);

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

        // Delete
        public static bool Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Patient WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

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

        // GetAll
        public static List<Patient> GetAll()
        {
            List<Patient> patients = new List<Patient>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Id, Name, Age, Disease FROM Patient";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = System.Convert.ToInt32(reader["Id"]);
                    string name = reader["Name"].ToString();
                    int age = System.Convert.ToInt32(reader["Age"]);
                    string disease = reader["Disease"].ToString();
                    Patient p = new Patient(id, name, age, disease);
                    patients.Add(p);
                }
                reader.Close();
            }
            return patients;
        }

        // Search by ID (returns null if not found)
        public static Patient GetById(int id)
        {
            Patient p = null;
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Id, Name, Age, Disease FROM Patient WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read()) // If a record is found
                {
                    string name = reader["Name"].ToString();
                    int age = System.Convert.ToInt32(reader["Age"]);
                    string disease = reader["Disease"].ToString();
                    p = new Patient(id, name, age, disease);
                }
                reader.Close();
            }
            return p;
        }

        // Search by name (several patients can have the same name)
        public static List<Patient> GetByName(string name)
        {
            List<Patient> patients = new List<Patient>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Id, Name, Age, Disease FROM Patient WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = System.Convert.ToInt32(reader["Id"]);
                    string patientName = reader["Name"].ToString();
                    int age = System.Convert.ToInt32(reader["Age"]);
                    string disease = reader["Disease"].ToString();
                    patients.Add(new Patient(id, patientName, age, disease));
                }
                reader.Close();
            }
            return patients;
        }

        // History: save one added patient in the History table
        public static bool CreateHistory(Patient p)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO History (Id, Name, Age, Disease)" +
                               " VALUES (@Id, @Name, @Age, @Disease)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", p.id);
                cmd.Parameters.AddWithValue("@Name", p.name);
                cmd.Parameters.AddWithValue("@Age", p.age);
                cmd.Parameters.AddWithValue("@Disease", p.disease);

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

        // History: last 10 added records, newest first
        public static List<Patient> GetHistory()
        {
            List<Patient> records = new List<Patient>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT TOP 10 Id, Name, Age, Disease FROM History ORDER BY HistoryId DESC";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = System.Convert.ToInt32(reader["Id"]);
                    string name = reader["Name"].ToString();
                    int age = System.Convert.ToInt32(reader["Age"]);
                    string disease = reader["Disease"].ToString();
                    records.Add(new Patient(id, name, age, disease));
                }
                reader.Close();
            }
            return records;
        }
    }
}
