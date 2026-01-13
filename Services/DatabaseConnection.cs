using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HostelManagementSystem.Models;

namespace HostelManagementSystem.Services
{
    public class DatabaseConnection
    {
        private static string _connectionString;

        static DatabaseConnection()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["HostelManagementDB"]?.ConnectionString ?? string.Empty;
            
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new ConfigurationErrorsException("Connection string 'HostelManagementDB' not found in App.config");
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Database Connection Error: {ex.Message}", "Connection Failed", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// Validates login credentials against the database
        /// </summary>
        /// <param name="username">Username to validate</param>
        /// <param name="password">Password to validate</param>
        /// <returns>User ID if credentials are valid, 0 if invalid</returns>
        public static (bool isValid, int userId, string message) ValidateLogin(string username, string password)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_ValidateLogin", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        // Add parameters
                        command.Parameters.AddWithValue("@Username", username ?? string.Empty);
                        command.Parameters.AddWithValue("@Password", password ?? string.Empty);
                        
                        connection.Open();
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Credentials are valid
                                int userId = reader.GetInt32(0); // Id
                                string returnedUsername = reader.GetString(1); // Username
                                string message = reader.GetString(2); // Message
                                
                                return (true, userId, message);
                            }
                            else
                            {
                                // No matching credentials
                                return (false, 0, "Invalid username or password");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, 0, $"Database Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets all students from database
        /// </summary>
        public static List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAllStudents", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                students.Add(new Student
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    DateOfBirth = reader.GetDateTime(2),
                                    Gender = reader.GetString(3),
                                    Contact = reader.GetString(4),
                                    Address = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                    AdmissionDate = reader.GetDateTime(6),
                                    AssignedRoom = reader.GetString(7)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading students: {ex.Message}", "Database Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            
            return students;
        }

        /// <summary>
        /// Adds a new student to the database
        /// </summary>
        public static (bool success, string message) AddStudent(Student student)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_AddStudent", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        command.Parameters.AddWithValue("@Name", student.Name);
                        command.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth);
                        command.Parameters.AddWithValue("@Gender", student.Gender);
                        command.Parameters.AddWithValue("@Contact", student.Contact);
                        command.Parameters.AddWithValue("@Address", student.Address ?? "");
                        command.Parameters.AddWithValue("@AdmissionDate", student.AdmissionDate);
                        command.Parameters.AddWithValue("@AssignedRoom", student.AssignedRoom);
                        
                        SqlParameter newIdParam = new SqlParameter("@NewStudentId", SqlDbType.Int);
                        newIdParam.Direction = ParameterDirection.Output;
                        command.Parameters.Add(newIdParam);
                        
                        connection.Open();
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool success = reader.GetInt32(2) == 1;
                                string message = reader.GetString(1);
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
            
            return (false, "Failed to add student.");
        }

        /// <summary>
        /// Updates an existing student in the database
        /// </summary>
        public static (bool success, string message) UpdateStudent(Student student)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_UpdateStudent", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        command.Parameters.AddWithValue("@StudentId", student.Id);
                        command.Parameters.AddWithValue("@Name", student.Name);
                        command.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth);
                        command.Parameters.AddWithValue("@Gender", student.Gender);
                        command.Parameters.AddWithValue("@Contact", student.Contact);
                        command.Parameters.AddWithValue("@Address", student.Address ?? "");
                        command.Parameters.AddWithValue("@AdmissionDate", student.AdmissionDate);
                        command.Parameters.AddWithValue("@AssignedRoom", student.AssignedRoom);
                        
                        connection.Open();
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool success = reader.GetInt32(2) == 1;
                                string message = reader.GetString(1);
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
            
            return (false, "Failed to update student.");
        }

        /// <summary>
        /// Deletes a student from the database
        /// </summary>
        public static (bool success, string message) DeleteStudent(int studentId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_DeleteStudent", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@StudentId", studentId);
                        
                        connection.Open();
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool success = reader.GetInt32(2) == 1;
                                string message = reader.GetString(1);
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
            
            return (false, "Failed to delete student.");
        }

        // =====================================================
        // ROOM MANAGEMENT METHODS
        // =====================================================

        /// <summary>
        /// Gets all rooms from database
        /// </summary>
        public static List<Room> GetAllRooms()
        {
            List<Room> rooms = new List<Room>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAllRooms", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                rooms.Add(new Room
                                {
                                    Id = reader.GetInt32(0),
                                    RoomNo = reader.GetString(1),
                                    Capacity = reader.GetInt32(2),
                                    Status = reader.GetString(3)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading rooms: {ex.Message}", "Database Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            return rooms;
        }

        /// <summary>
        /// Gets only available rooms from database
        /// </summary>
        public static List<Room> GetAvailableRooms()
        {
            List<Room> rooms = new List<Room>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("SELECT Id, RoomNo, Capacity, Status FROM Rooms WHERE Status = 'Available' ORDER BY RoomNo", connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                rooms.Add(new Room
                                {
                                    Id = reader.GetInt32(0),
                                    RoomNo = reader.GetString(1),
                                    Capacity = reader.GetInt32(2),
                                    Status = reader.GetString(3)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading available rooms: {ex.Message}", "Database Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            return rooms;
        }

        /// <summary>
        /// Adds a new room to the database
        /// </summary>
        public static (bool success, string message) AddRoom(Room room)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_AddRoom", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@RoomNo", room.RoomNo);
                        command.Parameters.AddWithValue("@Capacity", room.Capacity);
                        command.Parameters.AddWithValue("@Status", room.Status);
                        
                        SqlParameter outputParam = new SqlParameter("@NewRoomId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outputParam);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to add room.");
        }

        /// <summary>
        /// Updates an existing room in the database
        /// </summary>
        public static (bool success, string message) UpdateRoom(Room room)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_UpdateRoom", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Id", room.Id);
                        command.Parameters.AddWithValue("@RoomNo", room.RoomNo);
                        command.Parameters.AddWithValue("@Capacity", room.Capacity);
                        command.Parameters.AddWithValue("@Status", room.Status);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to update room.");
        }

        /// <summary>
        /// Deletes a room from the database
        /// </summary>
        public static (bool success, string message) DeleteRoom(int roomId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_DeleteRoom", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", roomId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to delete room.");
        }

        // =====================================================
        // STAFF MANAGEMENT METHODS
        // =====================================================

        /// <summary>
        /// Gets all staff from database
        /// </summary>
        public static List<Staff> GetAllStaff()
        {
            List<Staff> staffList = new List<Staff>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAllStaff", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                staffList.Add(new Staff
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Role = reader.GetString(2),
                                    Contact = reader.GetString(3)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading staff: {ex.Message}", "Database Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            return staffList;
        }

        /// <summary>
        /// Adds a new staff member to the database
        /// </summary>
        public static (bool success, string message) AddStaff(Staff staff)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_AddStaff", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Name", staff.Name);
                        command.Parameters.AddWithValue("@Role", staff.Role);
                        command.Parameters.AddWithValue("@Contact", staff.Contact);
                        
                        SqlParameter outputParam = new SqlParameter("@NewStaffId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outputParam);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to add staff.");
        }

        /// <summary>
        /// Updates an existing staff member in the database
        /// </summary>
        public static (bool success, string message) UpdateStaff(Staff staff)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_UpdateStaff", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Id", staff.Id);
                        command.Parameters.AddWithValue("@Name", staff.Name);
                        command.Parameters.AddWithValue("@Role", staff.Role);
                        command.Parameters.AddWithValue("@Contact", staff.Contact);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to update staff.");
        }

        /// <summary>
        /// Deletes a staff member from the database
        /// </summary>
        public static (bool success, string message) DeleteStaff(int staffId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_DeleteStaff", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", staffId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to delete staff.");
        }

        // =====================================================
        // FEE MANAGEMENT METHODS
        // =====================================================

        public static List<Fee> GetAllFees()
        {
            List<Fee> fees = new List<Fee>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_GetAllFees", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                fees.Add(new Fee
                                {
                                    Id = reader.GetInt32(0),
                                    StudentId = reader.GetInt32(1),
                                    StudentName = reader.GetString(2),
                                    Amount = reader.GetDecimal(3),
                                    DueDate = reader.GetDateTime(4),
                                    IsPaid = reader.GetBoolean(5),
                                    PaidDate = reader.IsDBNull(6) ? null : reader.GetDateTime(6)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading fees: {ex.Message}", "Database Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            return fees;
        }

        public static (bool success, string message) AddFee(Fee fee)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_AddFee", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@StudentId", fee.StudentId);
                        command.Parameters.AddWithValue("@StudentName", fee.StudentName);
                        command.Parameters.AddWithValue("@Amount", fee.Amount);
                        command.Parameters.AddWithValue("@DueDate", fee.DueDate);
                        command.Parameters.AddWithValue("@IsPaid", fee.IsPaid);

                        SqlParameter newFeeIdParam = new SqlParameter("@NewFeeId", SqlDbType.Int);
                        newFeeIdParam.Direction = ParameterDirection.Output;
                        command.Parameters.Add(newFeeIdParam);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to add fee record.");
        }

        public static (bool success, string message) UpdateFee(Fee fee)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_UpdateFee", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", fee.Id);
                        command.Parameters.AddWithValue("@StudentId", fee.StudentId);
                        command.Parameters.AddWithValue("@StudentName", fee.StudentName);
                        command.Parameters.AddWithValue("@Amount", fee.Amount);
                        command.Parameters.AddWithValue("@DueDate", fee.DueDate);
                        command.Parameters.AddWithValue("@IsPaid", fee.IsPaid);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to update fee record.");
        }

        public static (bool success, string message) DeleteFee(int feeId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_DeleteFee", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", feeId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to delete fee record.");
        }

        public static (bool success, string message) RecordPayment(int feeId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_RecordPayment", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", feeId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to record payment.");
        }

        // =====================================================
        // VISITOR MANAGEMENT METHODS
        // =====================================================

        public static List<Visitor> GetAllVisitors()
        {
            List<Visitor> visitors = new List<Visitor>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_GetAllVisitors", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                visitors.Add(new Visitor
                                {
                                    Id = reader.GetInt32(0),
                                    StudentId = reader.GetInt32(1),
                                    StudentName = reader.GetString(2),
                                    VisitorName = reader.GetString(3),
                                    Relation = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                                    VisitDate = reader.GetDateTime(5),
                                    CheckInTime = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                                    CheckOutTime = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                                    Contact = reader.IsDBNull(8) ? string.Empty : reader.GetString(8)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading visitors: {ex.Message}", "Database Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            return visitors;
        }

        public static (bool success, string message) AddVisitor(Visitor visitor)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_AddVisitor", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@StudentId", visitor.StudentId);
                        command.Parameters.AddWithValue("@StudentName", visitor.StudentName);
                        command.Parameters.AddWithValue("@VisitorName", visitor.VisitorName);
                        command.Parameters.AddWithValue("@Relation", visitor.Relation ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@VisitDate", visitor.VisitDate);
                        command.Parameters.AddWithValue("@CheckInTime", visitor.CheckInTime ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CheckOutTime", visitor.CheckOutTime ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Contact", visitor.Contact ?? (object)DBNull.Value);

                        SqlParameter newVisitorIdParam = new SqlParameter("@NewVisitorId", SqlDbType.Int);
                        newVisitorIdParam.Direction = ParameterDirection.Output;
                        command.Parameters.Add(newVisitorIdParam);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to add visitor record.");
        }

        public static (bool success, string message) UpdateVisitor(Visitor visitor)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_UpdateVisitor", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", visitor.Id);
                        command.Parameters.AddWithValue("@StudentId", visitor.StudentId);
                        command.Parameters.AddWithValue("@StudentName", visitor.StudentName);
                        command.Parameters.AddWithValue("@VisitorName", visitor.VisitorName);
                        command.Parameters.AddWithValue("@Relation", visitor.Relation ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@VisitDate", visitor.VisitDate);
                        command.Parameters.AddWithValue("@CheckInTime", visitor.CheckInTime ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CheckOutTime", visitor.CheckOutTime ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Contact", visitor.Contact ?? (object)DBNull.Value);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to update visitor record.");
        }

        public static (bool success, string message) DeleteVisitor(int visitorId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_DeleteVisitor", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", visitorId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to delete visitor record.");
        }

        public static (bool success, string message) CheckOutVisitor(int visitorId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_CheckOutVisitor", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", visitorId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to check out visitor.");
        }

        // =====================================================
        // COMPLAINT MANAGEMENT METHODS
        // =====================================================

        /// <summary>
        /// Gets all complaints from database
        /// </summary>
        public static List<Complaint> GetAllComplaints()
        {
            List<Complaint> complaints = new List<Complaint>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAllComplaints", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                complaints.Add(new Complaint
                                {
                                    Id = reader.GetInt32(0),
                                    StudentId = reader.GetInt32(1),
                                    StudentName = reader.GetString(2),
                                    Description = reader.GetString(3),
                                    Status = reader.GetString(4),
                                    DateSubmitted = reader.GetDateTime(5),
                                    ResolvedDate = reader.IsDBNull(6) ? null : reader.GetDateTime(6)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading complaints: {ex.Message}",
                    "Database Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            return complaints;
        }

        /// <summary>
        /// Adds a new complaint to database
        /// </summary>
        public static (bool success, string message) AddComplaint(Complaint complaint)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_AddComplaint", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@StudentId", complaint.StudentId);
                        command.Parameters.AddWithValue("@Description", complaint.Description);
                        command.Parameters.AddWithValue("@Status", complaint.Status);
                        command.Parameters.AddWithValue("@DateSubmitted", complaint.DateSubmitted);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to add complaint.");
        }

        /// <summary>
        /// Updates an existing complaint in database
        /// </summary>
        public static (bool success, string message) UpdateComplaint(Complaint complaint)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_UpdateComplaint", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", complaint.Id);
                        command.Parameters.AddWithValue("@StudentId", complaint.StudentId);
                        command.Parameters.AddWithValue("@Description", complaint.Description);
                        command.Parameters.AddWithValue("@Status", complaint.Status);
                        command.Parameters.AddWithValue("@DateSubmitted", complaint.DateSubmitted);
                        command.Parameters.AddWithValue("@ResolvedDate", complaint.ResolvedDate.HasValue ? (object)complaint.ResolvedDate.Value : DBNull.Value);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to update complaint.");
        }

        /// <summary>
        /// Deletes a complaint from database
        /// </summary>
        public static (bool success, string message) DeleteComplaint(int complaintId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_DeleteComplaint", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", complaintId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to delete complaint.");
        }
    
        // =====================================================
        // ATTENDANCE MANAGEMENT METHODS
        // =====================================================

        /// <summary>
        /// Gets all attendance records from database
        /// </summary>
        public static List<Attendance> GetAllAttendance()
        {
            List<Attendance> attendanceList = new List<Attendance>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAllAttendance", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                attendanceList.Add(new Attendance
                                {
                                    Id = reader.GetInt32(0),
                                    StudentId = reader.GetInt32(1),
                                    StudentName = reader.GetString(2),
                                    RoomNumber = reader.GetString(3),
                                    Date = reader.GetDateTime(4),
                                    Status = reader.GetString(5)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading attendance: {ex.Message}",
                    "Database Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            return attendanceList;
        }

        /// <summary>
        /// Marks attendance for a student
        /// </summary>
        public static (bool success, string message) MarkAttendance(int studentId, DateTime date, string status)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_MarkAttendance", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@StudentId", studentId);
                        command.Parameters.AddWithValue("@Date", date.Date);
                        command.Parameters.AddWithValue("@Status", status);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to mark attendance.");
        }

        /// <summary>
        /// Updates an existing attendance record
        /// </summary>
        public static (bool success, string message) UpdateAttendance(Attendance attendance)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_UpdateAttendance", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", attendance.Id);
                        command.Parameters.AddWithValue("@StudentId", attendance.StudentId);
                        command.Parameters.AddWithValue("@Date", attendance.Date.Date);
                        command.Parameters.AddWithValue("@Status", attendance.Status);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to update attendance.");
        }

        /// <summary>
        /// Deletes an attendance record
        /// </summary>
        public static (bool success, string message) DeleteAttendance(int attendanceId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_DeleteAttendance", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Id", attendanceId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to delete attendance.");
        }

        /// <summary>
        /// Marks all students as present for today
        /// </summary>
        public static (bool success, string message) MarkAllPresentToday()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("sp_MarkAllPresentToday", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to mark all present.");
        }

        // =====================================================
        // HOSTEL MANAGEMENT METHODS
        // =====================================================

        /// <summary>
        /// Gets all hostels from the database
        /// </summary>
        public static List<Hostel> GetAllHostels()
        {
            List<Hostel> hostels = new List<Hostel>();

            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_GetAllHostels", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                hostels.Add(new Hostel
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Location = reader.GetString(2),
                                    Warden = reader.GetString(3)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading hostels: {ex.Message}", "Database Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }

            return hostels;
        }

        /// <summary>
        /// Adds a new hostel to the database
        /// </summary>
        public static (bool success, string message) AddHostel(Hostel hostel)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_AddHostel", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Name", hostel.Name);
                        command.Parameters.AddWithValue("@Location", hostel.Location);
                        command.Parameters.AddWithValue("@Warden", hostel.Warden);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to add hostel.");
        }

        /// <summary>
        /// Updates an existing hostel in the database
        /// </summary>
        public static (bool success, string message) UpdateHostel(Hostel hostel)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_UpdateHostel", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Id", hostel.Id);
                        command.Parameters.AddWithValue("@Name", hostel.Name);
                        command.Parameters.AddWithValue("@Location", hostel.Location);
                        command.Parameters.AddWithValue("@Warden", hostel.Warden);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to update hostel.");
        }

        /// <summary>
        /// Deletes a hostel from the database
        /// </summary>
        public static (bool success, string message) DeleteHostel(int hostelId)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("sp_DeleteHostel", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Id", hostelId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string message = reader.GetString(0);
                                bool success = reader.GetInt32(1) == 1;
                                return (success, message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }

            return (false, "Failed to delete hostel.");
        }

        // =====================================================
        // DASHBOARD STATISTICS METHODS
        // =====================================================

        /// <summary>
        /// Gets dashboard statistics from database
        /// </summary>
        public static (int totalStudents, int totalRooms, int totalStaff, int pendingComplaints, 
                       int availableRooms, decimal feesDue, int visitorsToday, double attendanceRate) GetDashboardStatistics()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();

                    // Get total students
                    int totalStudents = 0;
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Students", connection))
                    {
                        totalStudents = (int)cmd.ExecuteScalar();
                    }

                    // Get total rooms
                    int totalRooms = 0;
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms", connection))
                    {
                        totalRooms = (int)cmd.ExecuteScalar();
                    }

                    // Get total staff
                    int totalStaff = 0;
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Staff", connection))
                    {
                        totalStaff = (int)cmd.ExecuteScalar();
                    }

                    // Get pending complaints
                    int pendingComplaints = 0;
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Complaints WHERE Status = 'Pending'", connection))
                    {
                        pendingComplaints = (int)cmd.ExecuteScalar();
                    }

                    // Get available rooms
                    int availableRooms = 0;
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Available'", connection))
                    {
                        availableRooms = (int)cmd.ExecuteScalar();
                    }

                    // Get total fees due (unpaid)
                    decimal feesDue = 0;
                    using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM Fees WHERE IsPaid = 0", connection))
                    {
                        feesDue = (decimal)cmd.ExecuteScalar();
                    }

                    // Get visitors today
                    int visitorsToday = 0;
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Visitors WHERE CAST(VisitDate AS DATE) = CAST(GETDATE() AS DATE)", connection))
                    {
                        visitorsToday = (int)cmd.ExecuteScalar();
                    }

                    // Get attendance rate for today
                    double attendanceRate = 0;
                    using (SqlCommand cmd = new SqlCommand(@"
                        DECLARE @TotalStudents INT = (SELECT COUNT(*) FROM Students);
                        DECLARE @PresentToday INT = (SELECT COUNT(*) FROM Attendance 
                                                     WHERE CAST(Date AS DATE) = CAST(GETDATE() AS DATE) 
                                                     AND Status = 'Present');
                        
                        SELECT CASE 
                            WHEN @TotalStudents > 0 THEN CAST(@PresentToday AS FLOAT) / @TotalStudents * 100
                            ELSE 0 
                        END", connection))
                    {
                        var result = cmd.ExecuteScalar();
                        attendanceRate = result != DBNull.Value ? Convert.ToDouble(result) : 0;
                    }

                    return (totalStudents, totalRooms, totalStaff, pendingComplaints, 
                            availableRooms, feesDue, visitorsToday, attendanceRate);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading dashboard statistics: {ex.Message}", 
                    "Database Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                return (0, 0, 0, 0, 0, 0, 0, 0);
            }
        }
    }
}