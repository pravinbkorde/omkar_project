using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace WpfLoginApp
{
    public class DatabaseHelper
    {
        private static string dbFileName = "HospitalManagement.db";
        private static string connectionString = $"Data Source={dbFileName};Version=3;";

        // Initialize Database
        public static void InitializeDatabase()
        {
            try
            {
                // Create database file if it doesn't exist
                if (!File.Exists(dbFileName))
                {
                    SQLiteConnection.CreateFile(dbFileName);
                    Console.WriteLine("✓ Database file created successfully!");
                }

                // Create tables
                CreateTables();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing database: {ex.Message}");
                throw;
            }
        }

        // Create Tables
        private static void CreateTables()
        {
            string createPatientsTable = @"
                CREATE TABLE IF NOT EXISTS Patients (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    DateOfBirth TEXT NOT NULL,
                    Gender TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    Email TEXT,
                    Address TEXT,
                    GuardianName TEXT,
                    GuardianPhone TEXT,
                    BloodGroup TEXT,
                    EmergencyContact TEXT,
                    MedicalHistory TEXT,
                    CreatedDate TEXT NOT NULL
                )";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(createPatientsTable, connection))
                    {
                        command.ExecuteNonQuery();
                        Console.WriteLine("✓ Patients table created/verified successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating tables: {ex.Message}");
                throw;
            }
        }

        // Add Patient
        public static bool AddPatient(Patient patient)
        {
            string query = @"
                INSERT INTO Patients (
                    FirstName, LastName, DateOfBirth, Gender, Phone, 
                    Email, Address, GuardianName, GuardianPhone, 
                    BloodGroup, EmergencyContact, MedicalHistory, CreatedDate
                ) VALUES (
                    @FirstName, @LastName, @DateOfBirth, @Gender, @Phone,
                    @Email, @Address, @GuardianName, @GuardianPhone,
                    @BloodGroup, @EmergencyContact, @MedicalHistory, @CreatedDate
                )";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        // Add parameters
                        command.Parameters.AddWithValue("@FirstName", patient.FirstName);
                        command.Parameters.AddWithValue("@LastName", patient.LastName);
                        command.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Gender", patient.Gender);
                        command.Parameters.AddWithValue("@Phone", patient.Phone);
                        command.Parameters.AddWithValue("@Email", patient.Email ?? "");
                        command.Parameters.AddWithValue("@Address", patient.Address ?? "");
                        command.Parameters.AddWithValue("@GuardianName", patient.GuardianName ?? "");
                        command.Parameters.AddWithValue("@GuardianPhone", patient.GuardianPhone ?? "");
                        command.Parameters.AddWithValue("@BloodGroup", patient.BloodGroup ?? "");
                        command.Parameters.AddWithValue("@EmergencyContact", patient.EmergencyContact ?? "");
                        command.Parameters.AddWithValue("@MedicalHistory", patient.MedicalHistory ?? "");
                        command.Parameters.AddWithValue("@CreatedDate", patient.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"));

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Get the last inserted ID
                            command.CommandText = "SELECT last_insert_rowid()";
                            patient.Id = Convert.ToInt32(command.ExecuteScalar());

                            Console.WriteLine($"✓ Patient saved to database with ID: {patient.Id}");
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding patient: {ex.Message}");
                throw;
            }
        }

        // Get All Patients
        public static List<Patient> GetAllPatients()
        {
            List<Patient> patients = new List<Patient>();
            string query = "SELECT * FROM Patients ORDER BY CreatedDate DESC";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Patient patient = new Patient
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    FirstName = reader["FirstName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    DateOfBirth = DateTime.Parse(reader["DateOfBirth"].ToString()),
                                    Gender = reader["Gender"].ToString(),
                                    Phone = reader["Phone"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Address = reader["Address"].ToString(),
                                    GuardianName = reader["GuardianName"].ToString(),
                                    GuardianPhone = reader["GuardianPhone"].ToString(),
                                    BloodGroup = reader["BloodGroup"].ToString(),
                                    EmergencyContact = reader["EmergencyContact"].ToString(),
                                    MedicalHistory = reader["MedicalHistory"].ToString(),
                                    CreatedDate = DateTime.Parse(reader["CreatedDate"].ToString())
                                };
                                patients.Add(patient);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting patients: {ex.Message}");
                throw;
            }

            return patients;
        }

        // Get Patient by ID
        public static Patient GetPatientById(int id)
        {
            string query = "SELECT * FROM Patients WHERE Id = @Id";
            Patient patient = null;

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                patient = new Patient
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    FirstName = reader["FirstName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    DateOfBirth = DateTime.Parse(reader["DateOfBirth"].ToString()),
                                    Gender = reader["Gender"].ToString(),
                                    Phone = reader["Phone"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Address = reader["Address"].ToString(),
                                    GuardianName = reader["GuardianName"].ToString(),
                                    GuardianPhone = reader["GuardianPhone"].ToString(),
                                    BloodGroup = reader["BloodGroup"].ToString(),
                                    EmergencyContact = reader["EmergencyContact"].ToString(),
                                    MedicalHistory = reader["MedicalHistory"].ToString(),
                                    CreatedDate = DateTime.Parse(reader["CreatedDate"].ToString())
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting patient: {ex.Message}");
                throw;
            }

            return patient;
        }

        // Update Patient
        public static bool UpdatePatient(Patient patient)
        {
            string query = @"
                UPDATE Patients SET 
                    FirstName = @FirstName,
                    LastName = @LastName,
                    DateOfBirth = @DateOfBirth,
                    Gender = @Gender,
                    Phone = @Phone,
                    Email = @Email,
                    Address = @Address,
                    GuardianName = @GuardianName,
                    GuardianPhone = @GuardianPhone,
                    BloodGroup = @BloodGroup,
                    EmergencyContact = @EmergencyContact,
                    MedicalHistory = @MedicalHistory
                WHERE Id = @Id";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", patient.Id);
                        command.Parameters.AddWithValue("@FirstName", patient.FirstName);
                        command.Parameters.AddWithValue("@LastName", patient.LastName);
                        command.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Gender", patient.Gender);
                        command.Parameters.AddWithValue("@Phone", patient.Phone);
                        command.Parameters.AddWithValue("@Email", patient.Email ?? "");
                        command.Parameters.AddWithValue("@Address", patient.Address ?? "");
                        command.Parameters.AddWithValue("@GuardianName", patient.GuardianName ?? "");
                        command.Parameters.AddWithValue("@GuardianPhone", patient.GuardianPhone ?? "");
                        command.Parameters.AddWithValue("@BloodGroup", patient.BloodGroup ?? "");
                        command.Parameters.AddWithValue("@EmergencyContact", patient.EmergencyContact ?? "");
                        command.Parameters.AddWithValue("@MedicalHistory", patient.MedicalHistory ?? "");

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating patient: {ex.Message}");
                throw;
            }
        }

        // Delete Patient
        public static bool DeletePatient(int id)
        {
            string query = "DELETE FROM Patients WHERE Id = @Id";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting patient: {ex.Message}");
                throw;
            }
        }

        // Search Patients
        public static List<Patient> SearchPatients(string searchTerm)
        {
            List<Patient> patients = new List<Patient>();
            string query = @"
                SELECT * FROM Patients 
                WHERE FirstName LIKE @SearchTerm 
                   OR LastName LIKE @SearchTerm 
                   OR Phone LIKE @SearchTerm
                   OR Email LIKE @SearchTerm
                ORDER BY CreatedDate DESC";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Patient patient = new Patient
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    FirstName = reader["FirstName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    DateOfBirth = DateTime.Parse(reader["DateOfBirth"].ToString()),
                                    Gender = reader["Gender"].ToString(),
                                    Phone = reader["Phone"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Address = reader["Address"].ToString(),
                                    GuardianName = reader["GuardianName"].ToString(),
                                    GuardianPhone = reader["GuardianPhone"].ToString(),
                                    BloodGroup = reader["BloodGroup"].ToString(),
                                    EmergencyContact = reader["EmergencyContact"].ToString(),
                                    MedicalHistory = reader["MedicalHistory"].ToString(),
                                    CreatedDate = DateTime.Parse(reader["CreatedDate"].ToString())
                                };
                                patients.Add(patient);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching patients: {ex.Message}");
                throw;
            }

            return patients;
        }

        // Get Total Patient Count
        public static int GetTotalPatientCount()
        {
            string query = "SELECT COUNT(*) FROM Patients";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting patient count: {ex.Message}");
                return 0;
            }
        }
    }
}