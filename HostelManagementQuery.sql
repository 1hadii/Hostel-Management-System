-- =====================================================
-- HOSTEL MANAGEMENT SYSTEM - SQL SERVER DATABASE SCRIPT
-- =====================================================
-- This script creates all necessary tables for the Hostel Management System
-- Database: HostelManagementSystemDB
-- Created: November 27, 2025
-- =====================================================

-- Create Database
CREATE DATABASE HostelManagementSystemDB;
GO

USE HostelManagementSystemDB;
GO

-- =====================================================
-- 1. STUDENTS TABLE
-- =====================================================
CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    Name VARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender VARCHAR(20) NOT NULL CHECK (Gender IN ('Male', 'Female', 'Other')),
    Contact VARCHAR(20) NOT NULL UNIQUE,
    Address VARCHAR(255) NULL,
    AdmissionDate DATE NOT NULL,
    AssignedRoom VARCHAR(10) NOT NULL
);

-- Create indexes for Students table
CREATE INDEX IDX_Student_Name ON Students(Name);
CREATE INDEX IDX_Student_AssignedRoom ON Students(AssignedRoom);
CREATE INDEX IDX_Student_AdmissionDate ON Students(AdmissionDate);

GO

-- =====================================================
-- 2. ROOMS TABLE
-- =====================================================
CREATE TABLE Rooms (
    Id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    RoomNo VARCHAR(10) NOT NULL UNIQUE,
    Capacity INT NOT NULL,
    Status VARCHAR(20) NOT NULL CHECK (Status IN ('Available', 'Occupied'))
);

-- Create indexes for Rooms table
CREATE INDEX IDX_Room_RoomNo ON Rooms(RoomNo);
CREATE INDEX IDX_Room_Status ON Rooms(Status);

GO

-- =====================================================
-- 3. HOSTELS TABLE
-- =====================================================
CREATE TABLE Hostels (
    Id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    Name VARCHAR(100) NOT NULL,
    Location VARCHAR(255) NULL,
    Warden VARCHAR(100) NULL
);

-- Create indexes for Hostels table
CREATE INDEX IDX_Hostel_Name ON Hostels(Name);

GO

-- =====================================================
-- 4. STAFF TABLE
-- =====================================================
CREATE TABLE Staff (
    Id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    Name VARCHAR(100) NOT NULL,
    Role VARCHAR(50) NOT NULL,
    Contact VARCHAR(20) NOT NULL UNIQUE
);

-- Create indexes for Staff table
CREATE INDEX IDX_Staff_Name ON Staff(Name);
CREATE INDEX IDX_Staff_Role ON Staff(Role);

GO

-- =====================================================
-- 5. FEES TABLE
-- =====================================================
CREATE TABLE Fees (
    Id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    StudentId INT NOT NULL,
    StudentName VARCHAR(100) NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    DueDate DATE NOT NULL,
    IsPaid BIT NOT NULL DEFAULT 0,
    PaidDate DATE NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(Id)
);

-- Create indexes for Fees table
CREATE INDEX IDX_Fee_StudentId ON Fees(StudentId);
CREATE INDEX IDX_Fee_StudentName ON Fees(StudentName);
CREATE INDEX IDX_Fee_IsPaid ON Fees(IsPaid);
CREATE INDEX IDX_Fee_DueDate ON Fees(DueDate);
CREATE INDEX IDX_Fee_Amount ON Fees(Amount);

GO

-- =====================================================
-- 6. VISITORS TABLE
-- =====================================================
CREATE TABLE Visitors (
    Id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    StudentId INT NOT NULL,
    StudentName VARCHAR(100) NOT NULL,
    VisitorName VARCHAR(100) NOT NULL,
    Relation VARCHAR(50) NULL,
    VisitDate DATE NOT NULL,
    CheckInTime DATETIME NULL,
    CheckOutTime DATETIME NULL,
    Contact VARCHAR(20) NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(Id),
    CONSTRAINT CHK_Visitor_Times CHECK (CheckOutTime IS NULL OR CheckInTime IS NULL OR CheckOutTime > CheckInTime)
);

-- Create indexes for Visitors table
CREATE INDEX IDX_Visitor_StudentId ON Visitors(StudentId);
CREATE INDEX IDX_Visitor_StudentName ON Visitors(StudentName);
CREATE INDEX IDX_Visitor_VisitDate ON Visitors(VisitDate);
CREATE INDEX IDX_Visitor_CheckInTime ON Visitors(CheckInTime);

GO

-- =====================================================
-- 7. COMPLAINTS TABLE
-- =====================================================
CREATE TABLE Complaints (
    Id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    StudentId INT NOT NULL,
    StudentName VARCHAR(100) NOT NULL,
    Description VARCHAR(500) NOT NULL,
    Status VARCHAR(20) NOT NULL CHECK (Status IN ('Pending', 'In Progress', 'Resolved')) DEFAULT 'Pending',
    DateSubmitted DATE NOT NULL,
    ResolvedDate DATE NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(Id)
);

-- Create indexes for Complaints table
CREATE INDEX IDX_Complaint_StudentId ON Complaints(StudentId);
CREATE INDEX IDX_Complaint_StudentName ON Complaints(StudentName);
CREATE INDEX IDX_Complaint_Status ON Complaints(Status);
CREATE INDEX IDX_Complaint_DateSubmitted ON Complaints(DateSubmitted);

GO

-- =====================================================
-- 8. ATTENDANCE TABLE
-- =====================================================
CREATE TABLE Attendance (
    Id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    StudentId INT NOT NULL,
    StudentName VARCHAR(100) NOT NULL,
    RoomNumber VARCHAR(10) NOT NULL,
    [Date] DATE NOT NULL,
    Status VARCHAR(10) NOT NULL CHECK (Status IN ('Present', 'Absent')),
    FOREIGN KEY (StudentId) REFERENCES Students(Id),
    FOREIGN KEY (RoomNumber) REFERENCES Rooms(RoomNo)
);

-- Create indexes for Attendance table
CREATE UNIQUE INDEX IDX_Attendance_StudentDate ON Attendance(StudentId, [Date]);
CREATE INDEX IDX_Attendance_Date ON Attendance([Date]);
CREATE INDEX IDX_Attendance_Status ON Attendance(Status);
CREATE INDEX IDX_Attendance_StudentId ON Attendance(StudentId);
CREATE INDEX IDX_Attendance_RoomNumber ON Attendance(RoomNumber);

GO

-- =====================================================
-- 9. LOGIN_USERS TABLE
-- =====================================================
CREATE TABLE LoginUsers (
    Id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL
);

-- Create indexes for LoginUsers table
CREATE INDEX IDX_LoginUser_Username ON LoginUsers(Username);

GO

-- =====================================================
-- INSERT SAMPLE DATA - ROOMS (16 Rooms)
-- =====================================================
INSERT INTO Rooms (RoomNo, Capacity, Status) VALUES
-- Floor 1 (Rooms 101-104)
('Room 101', 2, 'Occupied'),
('Room 102', 2, 'Occupied'),
('Room 103', 2, 'Occupied'),
('Room 104', 2, 'Occupied'),
-- Floor 2 (Rooms 201-204)
('Room 201', 2, 'Occupied'),
('Room 202', 2, 'Occupied'),
('Room 203', 2, 'Occupied'),
('Room 204', 2, 'Occupied'),
-- Floor 3 (Rooms 301-304)
('Room 301', 2, 'Occupied'),
('Room 302', 2, 'Occupied'),
('Room 303', 2, 'Occupied'),
('Room 304', 2, 'Occupied'),
-- Floor 4 (Rooms 401-404) - 2 occupied, 2 available
('Room 401', 2, 'Occupied'),
('Room 402', 2, 'Occupied'),
('Room 403', 2, 'Available'),
('Room 404', 2, 'Available');

GO

-- =====================================================
-- INSERT SAMPLE DATA - HOSTELS
-- =====================================================
INSERT INTO Hostels (Name, Location, Warden) VALUES
('COMSATS Hostel', 'Campus Main Building', 'Ahmed Khan');

GO

-- =====================================================
-- INSERT SAMPLE DATA - STUDENTS (28 Students - 2 per room for 14 rooms)
-- =====================================================
INSERT INTO Students (Name, DateOfBirth, Gender, Contact, Address, AdmissionDate, AssignedRoom) VALUES
-- Room 101 (2 students)
('Ali Hassan', '2000-05-15', 'Male', '9876543210', 'House 123, F-7, Islamabad', '2024-06-01', 'Room 101'),
('Usman Ahmed', '1999-08-10', 'Male', '9876543211', 'House 789, DHA Phase 5, Karachi', '2024-04-01', 'Room 101'),
-- Room 102 (2 students)
('Fatima Zahra', '2001-03-22', 'Female', '9876543212', 'House 456, Gulberg, Lahore', '2024-07-30', 'Room 102'),
('Ayesha Siddiqui', '2000-12-05', 'Female', '9876543213', 'House 321, Bahria Town, Rawalpindi', '2024-08-28', 'Room 102'),
-- Room 103 (2 students)
('Bilal Khan', '2001-07-18', 'Male', '9876543214', 'House 654, Model Town, Lahore', '2024-06-29', 'Room 103'),
('Hamza Raza', '1999-11-30', 'Male', '9876543215', 'House 234, E-11, Islamabad', '2024-06-01', 'Room 103'),
-- Room 104 (2 students)
('Zainab Malik', '2000-09-25', 'Female', '9876543216', 'House 789, Clifton, Karachi', '2024-05-01', 'Room 104'),
('Maryam Noor', '2001-02-14', 'Female', '9876543217', 'House 567, Johar Town, Lahore', '2024-06-29', 'Room 104'),
-- Room 201 (2 students)
('Saad Iqbal', '2000-04-08', 'Male', '9876543218', 'House 890, North Nazimabad, Karachi', '2024-07-30', 'Room 201'),
('Faisal Mahmood', '2001-01-12', 'Male', '9876543219', 'House 678, G-10, Islamabad', '2024-08-28', 'Room 201'),
-- Room 202 (2 students)
('Hira Ashraf', '1999-06-20', 'Female', '9876543220', 'House 345, Satellite Town, Rawalpindi', '2024-04-01', 'Room 202'),
('Sana Tariq', '2000-08-05', 'Female', '9876543221', 'House 901, Defence, Lahore', '2024-06-01', 'Room 202'),
-- Room 203 (2 students)
('Imran Shah', '1999-10-18', 'Male', '9876543222', 'House 123, Malir, Karachi', '2024-05-01', 'Room 203'),
('Arslan Haider', '2000-07-09', 'Male', '9876543223', 'House 789, Garden Town, Lahore', '2024-07-30', 'Room 203'),
-- Room 204 (2 students)
('Khadija Nawaz', '2001-03-28', 'Female', '9876543224', 'House 456, I-8, Islamabad', '2024-06-29', 'Room 204'),
('Nida Riaz', '1999-12-22', 'Female', '9876543225', 'House 234, Saddar, Karachi', '2024-04-01', 'Room 204'),
-- Room 301 (2 students)
('Talha Amir', '2001-05-16', 'Male', '9876543226', 'House 567, F-10, Islamabad', '2024-06-01', 'Room 301'),
('Kamran Yousaf', '1999-09-07', 'Male', '9876543227', 'House 345, Gulshan-e-Iqbal, Karachi', '2024-05-01', 'Room 301'),
-- Room 302 (2 students)
('Mahnoor Farooq', '2000-11-03', 'Female', '9876543228', 'House 890, Cavalry Ground, Lahore', '2024-08-28', 'Room 302'),
('Amna Aziz', '2001-04-19', 'Female', '9876543229', 'House 678, G-11, Islamabad', '2024-06-29', 'Room 302'),
-- Room 303 (2 students)
('Asad Qureshi', '2000-02-11', 'Male', '9876543230', 'House 901, Wapda Town, Lahore', '2024-07-30', 'Room 303'),
('Owais Nadeem', '2001-06-15', 'Male', '9876543231', 'House 456, Askari, Rawalpindi', '2024-06-01', 'Room 303'),
-- Room 304 (2 students)
('Rabia Hussain', '1999-08-24', 'Female', '9876543232', 'House 123, Korangi, Karachi', '2024-04-01', 'Room 304'),
('Sabeen Akram', '2000-10-29', 'Female', '9876543233', 'House 789, Township, Lahore', '2024-08-28', 'Room 304'),
-- Room 401 (2 students)
('Fahad Umar', '1999-12-06', 'Male', '9876543234', 'House 234, DHA Phase 2, Karachi', '2024-05-01', 'Room 401'),
('Danish Ali', '2000-03-13', 'Male', '9876543235', 'House 890, Allama Iqbal Town, Lahore', '2024-07-30', 'Room 401'),
-- Room 402 (2 students)
('Nimra Baig', '2001-07-21', 'Female', '9876543236', 'House 567, Chaklala, Rawalpindi', '2024-06-29', 'Room 402'),
('Aiman Sheikh', '1999-11-27', 'Female', '9876543237', 'House 345, Nazimabad, Karachi', '2024-04-01', 'Room 402');

GO

-- =====================================================
-- INSERT SAMPLE DATA - STAFF
-- =====================================================
INSERT INTO Staff (Name, Role, Contact) VALUES
('Ahmed Khan', 'Warden', '1234567890'),
('Fatima Ali', 'Security Officer', '1234567891'),
('Hassan Malik', 'Maintenance Staff', '1234567892'),
('Ayesha Khan', 'Cook', '1234567893'),
('Muhammad Hassan', 'Cleaner', '1234567894');

GO

-- =====================================================
-- INSERT SAMPLE DATA - LOGIN USERS
-- =====================================================
INSERT INTO LoginUsers (Username, Password) VALUES
('admin', 'admin123'),
('warden1', 'warden@123'),
('staff1', 'staff@123'),
('staff2', 'staff@123');

GO

-- =====================================================
-- INSERT SAMPLE DATA - FEES (Sample fee records for 28 students)
-- =====================================================
INSERT INTO Fees (StudentId, StudentName, Amount, DueDate, IsPaid) VALUES
(1, 'Ali Hassan', 5000.00, '2024-12-27', 0),
(2, 'Usman Ahmed', 5000.00, '2024-12-27', 0),
(3, 'Fatima Zahra', 5000.00, '2024-12-27', 1),
(4, 'Ayesha Siddiqui', 5000.00, '2024-12-27', 1),
(5, 'Bilal Khan', 5000.00, '2024-12-27', 0),
(6, 'Hamza Raza', 5000.00, '2024-12-27', 0),
(7, 'Zainab Malik', 5000.00, '2024-12-27', 1),
(8, 'Maryam Noor', 5000.00, '2024-12-27', 1),
(9, 'Saad Iqbal', 5000.00, '2024-12-27', 0),
(10, 'Faisal Mahmood', 5000.00, '2024-12-27', 0),
(11, 'Hira Ashraf', 5000.00, '2024-12-27', 1),
(12, 'Sana Tariq', 5000.00, '2024-12-27', 1),
(13, 'Imran Shah', 5000.00, '2024-12-27', 0),
(14, 'Arslan Haider', 5000.00, '2024-12-27', 0),
(15, 'Khadija Nawaz', 5000.00, '2024-12-27', 1),
(16, 'Nida Riaz', 5000.00, '2024-12-27', 1),
(17, 'Talha Amir', 5000.00, '2024-12-27', 0),
(18, 'Kamran Yousaf', 5000.00, '2024-12-27', 0),
(19, 'Mahnoor Farooq', 5000.00, '2024-12-27', 1),
(20, 'Amna Aziz', 5000.00, '2024-12-27', 1),
(21, 'Asad Qureshi', 5000.00, '2024-12-27', 0),
(22, 'Owais Nadeem', 5000.00, '2024-12-27', 0),
(23, 'Rabia Hussain', 5000.00, '2024-12-27', 1),
(24, 'Sabeen Akram', 5000.00, '2024-12-27', 1),
(25, 'Fahad Umar', 5000.00, '2024-12-27', 0),
(26, 'Danish Ali', 5000.00, '2024-12-27', 0),
(27, 'Nimra Baig', 5000.00, '2024-12-27', 1),
(28, 'Aiman Sheikh', 5000.00, '2024-12-27', 1);

GO

-- =====================================================
-- INSERT SAMPLE DATA - ATTENDANCE (Sample records)
-- =====================================================
-- Today's attendance (14 students present out of 28)
INSERT INTO Attendance (StudentId, StudentName, RoomNumber, [Date], Status) VALUES
(1, 'Ali Hassan', 'Room 101', GETDATE(), 'Present'),
(2, 'Usman Ahmed', 'Room 101', GETDATE(), 'Present'),
(3, 'Fatima Zahra', 'Room 102', GETDATE(), 'Present'),
(4, 'Ayesha Siddiqui', 'Room 102', GETDATE(), 'Absent'),
(5, 'Bilal Khan', 'Room 103', GETDATE(), 'Present'),
(6, 'Hamza Raza', 'Room 103', GETDATE(), 'Present'),
(7, 'Zainab Malik', 'Room 104', GETDATE(), 'Present'),
(8, 'Maryam Noor', 'Room 104', GETDATE(), 'Absent'),
(9, 'Saad Iqbal', 'Room 201', GETDATE(), 'Present'),
(10, 'Faisal Mahmood', 'Room 201', GETDATE(), 'Present'),
(11, 'Hira Ashraf', 'Room 202', GETDATE(), 'Present'),
(12, 'Sana Tariq', 'Room 202', GETDATE(), 'Absent'),
(13, 'Imran Shah', 'Room 203', GETDATE(), 'Present'),
(14, 'Arslan Haider', 'Room 203', GETDATE(), 'Present');

-- Yesterday's attendance (20 students present out of 28)
INSERT INTO Attendance (StudentId, StudentName, RoomNumber, [Date], Status) VALUES
(1, 'Ali Hassan', 'Room 101', DATEADD(DAY, -1, GETDATE()), 'Present'),
(2, 'Usman Ahmed', 'Room 101', DATEADD(DAY, -1, GETDATE()), 'Present'),
(3, 'Fatima Zahra', 'Room 102', DATEADD(DAY, -1, GETDATE()), 'Absent'),
(4, 'Ayesha Siddiqui', 'Room 102', DATEADD(DAY, -1, GETDATE()), 'Present'),
(5, 'Bilal Khan', 'Room 103', DATEADD(DAY, -1, GETDATE()), 'Present'),
(6, 'Hamza Raza', 'Room 103', DATEADD(DAY, -1, GETDATE()), 'Absent'),
(7, 'Zainab Malik', 'Room 104', DATEADD(DAY, -1, GETDATE()), 'Present'),
(8, 'Maryam Noor', 'Room 104', DATEADD(DAY, -1, GETDATE()), 'Present'),
(9, 'Saad Iqbal', 'Room 201', DATEADD(DAY, -1, GETDATE()), 'Present'),
(10, 'Faisal Mahmood', 'Room 201', DATEADD(DAY, -1, GETDATE()), 'Present'),
(11, 'Hira Ashraf', 'Room 202', DATEADD(DAY, -1, GETDATE()), 'Present'),
(12, 'Sana Tariq', 'Room 202', DATEADD(DAY, -1, GETDATE()), 'Present'),
(13, 'Imran Shah', 'Room 203', DATEADD(DAY, -1, GETDATE()), 'Absent'),
(14, 'Arslan Haider', 'Room 203', DATEADD(DAY, -1, GETDATE()), 'Present'),
(15, 'Khadija Nawaz', 'Room 204', DATEADD(DAY, -1, GETDATE()), 'Present'),
(16, 'Nida Riaz', 'Room 204', DATEADD(DAY, -1, GETDATE()), 'Present'),
(17, 'Talha Amir', 'Room 301', DATEADD(DAY, -1, GETDATE()), 'Present'),
(18, 'Kamran Yousaf', 'Room 301', DATEADD(DAY, -1, GETDATE()), 'Present'),
(19, 'Mahnoor Farooq', 'Room 302', DATEADD(DAY, -1, GETDATE()), 'Present'),
(20, 'Amna Aziz', 'Room 302', DATEADD(DAY, -1, GETDATE()), 'Present');

-- 2 days ago attendance (24 students present out of 28)
INSERT INTO Attendance (StudentId, StudentName, RoomNumber, [Date], Status) VALUES
(1, 'Ali Hassan', 'Room 101', DATEADD(DAY, -2, GETDATE()), 'Absent'),
(2, 'Usman Ahmed', 'Room 101', DATEADD(DAY, -2, GETDATE()), 'Present'),
(3, 'Fatima Zahra', 'Room 102', DATEADD(DAY, -2, GETDATE()), 'Present'),
(4, 'Ayesha Siddiqui', 'Room 102', DATEADD(DAY, -2, GETDATE()), 'Present'),
(5, 'Bilal Khan', 'Room 103', DATEADD(DAY, -2, GETDATE()), 'Present'),
(6, 'Hamza Raza', 'Room 103', DATEADD(DAY, -2, GETDATE()), 'Present'),
(7, 'Zainab Malik', 'Room 104', DATEADD(DAY, -2, GETDATE()), 'Present'),
(8, 'Maryam Noor', 'Room 104', DATEADD(DAY, -2, GETDATE()), 'Present'),
(9, 'Saad Iqbal', 'Room 201', DATEADD(DAY, -2, GETDATE()), 'Present'),
(10, 'Faisal Mahmood', 'Room 201', DATEADD(DAY, -2, GETDATE()), 'Absent'),
(11, 'Hira Ashraf', 'Room 202', DATEADD(DAY, -2, GETDATE()), 'Present'),
(12, 'Sana Tariq', 'Room 202', DATEADD(DAY, -2, GETDATE()), 'Present'),
(13, 'Imran Shah', 'Room 203', DATEADD(DAY, -2, GETDATE()), 'Present'),
(14, 'Arslan Haider', 'Room 203', DATEADD(DAY, -2, GETDATE()), 'Present'),
(15, 'Khadija Nawaz', 'Room 204', DATEADD(DAY, -2, GETDATE()), 'Present'),
(16, 'Nida Riaz', 'Room 204', DATEADD(DAY, -2, GETDATE()), 'Present'),
(17, 'Talha Amir', 'Room 301', DATEADD(DAY, -2, GETDATE()), 'Present'),
(18, 'Kamran Yousaf', 'Room 301', DATEADD(DAY, -2, GETDATE()), 'Present'),
(19, 'Mahnoor Farooq', 'Room 302', DATEADD(DAY, -2, GETDATE()), 'Present'),
(20, 'Amna Aziz', 'Room 302', DATEADD(DAY, -2, GETDATE()), 'Present'),
(21, 'Asad Qureshi', 'Room 303', DATEADD(DAY, -2, GETDATE()), 'Present'),
(22, 'Owais Nadeem', 'Room 303', DATEADD(DAY, -2, GETDATE()), 'Present'),
(23, 'Rabia Hussain', 'Room 304', DATEADD(DAY, -2, GETDATE()), 'Absent'),
(24, 'Sabeen Akram', 'Room 304', DATEADD(DAY, -2, GETDATE()), 'Present');

GO

-- =====================================================
-- STORED PROCEDURES
-- =====================================================

-- =====================================================
-- 1. STORED PROCEDURE - VALIDATE LOGIN
-- =====================================================
CREATE PROCEDURE sp_ValidateLogin
    @Username VARCHAR(50),
    @Password VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check credentials and return user info if valid
    SELECT 
        Id,
        Username,
        'Login successful' AS Message
    FROM LoginUsers 
    WHERE Username = @Username AND Password = @Password;
END;

GO

-- =====================================================
-- 2. STORED PROCEDURE - GET ALL STUDENTS
-- =====================================================
CREATE PROCEDURE sp_GetAllStudents
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        Name,
        DateOfBirth,
        Gender,
        Contact,
        Address,
        AdmissionDate,
        AssignedRoom
    FROM Students
    ORDER BY Id;
END;

GO

-- =====================================================
-- 3. STORED PROCEDURE - ADD NEW STUDENT
-- =====================================================
CREATE PROCEDURE sp_AddStudent
    @Name VARCHAR(100),
    @DateOfBirth DATE,
    @Gender VARCHAR(20),
    @Contact VARCHAR(20),
    @Address VARCHAR(255),
    @AdmissionDate DATE,
    @AssignedRoom VARCHAR(10),
    @NewStudentId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if contact already exists
        IF EXISTS (SELECT 1 FROM Students WHERE Contact = @Contact)
        BEGIN
            RAISERROR('Contact number already exists. Please use a unique contact number.', 16, 1);
            RETURN;
        END
        
        -- Check room capacity
        DECLARE @RoomCapacity INT;
        DECLARE @CurrentOccupancy INT;
        
        SELECT @RoomCapacity = Capacity 
        FROM Rooms 
        WHERE RoomNo = @AssignedRoom;
        
        IF @RoomCapacity IS NULL
        BEGIN
            RAISERROR('Room does not exist.', 16, 1);
            RETURN;
        END
        
        SELECT @CurrentOccupancy = COUNT(*) 
        FROM Students 
        WHERE AssignedRoom = @AssignedRoom;
        
        IF @CurrentOccupancy >= @RoomCapacity
        BEGIN
            RAISERROR('Room is at full capacity. Cannot assign more students to this room.', 16, 1);
            RETURN;
        END
        
        -- Insert new student
        INSERT INTO Students (Name, DateOfBirth, Gender, Contact, Address, AdmissionDate, AssignedRoom)
        VALUES (@Name, @DateOfBirth, @Gender, @Contact, @Address, @AdmissionDate, @AssignedRoom);
        
        -- Get the new student ID
        SET @NewStudentId = SCOPE_IDENTITY();
        
        -- Update room status based on new occupancy
        DECLARE @NewOccupancy INT;
        SELECT @NewOccupancy = COUNT(*) 
        FROM Students 
        WHERE AssignedRoom = @AssignedRoom;
        
        -- Set to Occupied if at full capacity, otherwise Available
        IF @NewOccupancy >= @RoomCapacity
        BEGIN
            UPDATE Rooms 
            SET Status = 'Occupied' 
            WHERE RoomNo = @AssignedRoom;
        END
        ELSE
        BEGIN
            UPDATE Rooms 
            SET Status = 'Available' 
            WHERE RoomNo = @AssignedRoom;
        END
        
        COMMIT TRANSACTION;
        
        -- Return success message
        SELECT 
            @NewStudentId AS StudentId,
            'Student added successfully.' AS Message,
            1 AS Success;
            
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        SELECT 
            0 AS StudentId,
            ERROR_MESSAGE() AS Message,
            0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 4. STORED PROCEDURE - UPDATE STUDENT
-- =====================================================
CREATE PROCEDURE sp_UpdateStudent
    @StudentId INT,
    @Name VARCHAR(100),
    @DateOfBirth DATE,
    @Gender VARCHAR(20),
    @Contact VARCHAR(20),
    @Address VARCHAR(255),
    @AdmissionDate DATE,
    @AssignedRoom VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if student exists
        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)
        BEGIN
            RAISERROR('Student not found.', 16, 1);
            RETURN;
        END
        
        -- Check if contact already exists for another student
        IF EXISTS (SELECT 1 FROM Students WHERE Contact = @Contact AND Id != @StudentId)
        BEGIN
            RAISERROR('Contact number already exists for another student.', 16, 1);
            RETURN;
        END
        
        -- Get current room assignment
        DECLARE @OldRoom VARCHAR(10);
        SELECT @OldRoom = AssignedRoom FROM Students WHERE Id = @StudentId;
        
        -- If room is changing, check new room capacity
        IF @OldRoom != @AssignedRoom
        BEGIN
            DECLARE @RoomCapacity INT;
            DECLARE @CurrentOccupancy INT;
            
            SELECT @RoomCapacity = Capacity 
            FROM Rooms 
            WHERE RoomNo = @AssignedRoom;
            
            IF @RoomCapacity IS NULL
            BEGIN
                RAISERROR('Room does not exist.', 16, 1);
                RETURN;
            END
            
            SELECT @CurrentOccupancy = COUNT(*) 
            FROM Students 
            WHERE AssignedRoom = @AssignedRoom;
            
            IF @CurrentOccupancy >= @RoomCapacity
            BEGIN
                RAISERROR('Room is at full capacity. Cannot assign more students to this room.', 16, 1);
                RETURN;
            END
        END
        
        -- Update student
        UPDATE Students
        SET 
            Name = @Name,
            DateOfBirth = @DateOfBirth,
            Gender = @Gender,
            Contact = @Contact,
            Address = @Address,
            AdmissionDate = @AdmissionDate,
            AssignedRoom = @AssignedRoom
        WHERE Id = @StudentId;
        
        -- If room changed, update room statuses
        IF @OldRoom != @AssignedRoom
        BEGIN
            -- Check old room occupancy and capacity
            DECLARE @OldRoomStudents INT;
            DECLARE @OldRoomCapacity INT;
            
            SELECT @OldRoomStudents = COUNT(*) 
            FROM Students 
            WHERE AssignedRoom = @OldRoom;
            
            SELECT @OldRoomCapacity = Capacity
            FROM Rooms
            WHERE RoomNo = @OldRoom;
            
            -- Set old room to Available if below capacity
            IF @OldRoomStudents < @OldRoomCapacity
            BEGIN
                UPDATE Rooms 
                SET Status = 'Available' 
                WHERE RoomNo = @OldRoom;
            END
            ELSE
            BEGIN
                UPDATE Rooms 
                SET Status = 'Occupied' 
                WHERE RoomNo = @OldRoom;
            END
            
            -- Check new room occupancy after this student moves in
            DECLARE @NewRoomStudents INT;
            DECLARE @NewRoomCapacity INT;
            
            SELECT @NewRoomStudents = COUNT(*) 
            FROM Students 
            WHERE AssignedRoom = @AssignedRoom;
            
            SELECT @NewRoomCapacity = Capacity
            FROM Rooms
            WHERE RoomNo = @AssignedRoom;
            
            -- Set new room to Occupied if at capacity, otherwise Available
            IF @NewRoomStudents >= @NewRoomCapacity
            BEGIN
                UPDATE Rooms 
                SET Status = 'Occupied' 
                WHERE RoomNo = @AssignedRoom;
            END
            ELSE
            BEGIN
                UPDATE Rooms 
                SET Status = 'Available' 
                WHERE RoomNo = @AssignedRoom;
            END
        END
        
        COMMIT TRANSACTION;
        
        -- Return success message
        SELECT 
            @StudentId AS StudentId,
            'Student updated successfully.' AS Message,
            1 AS Success;
            
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        SELECT 
            0 AS StudentId,
            ERROR_MESSAGE() AS Message,
            0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 5. STORED PROCEDURE - DELETE STUDENT
-- =====================================================
CREATE PROCEDURE sp_DeleteStudent
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if student exists and get their room assignment
        DECLARE @AssignedRoom VARCHAR(10);
        
        SELECT @AssignedRoom = AssignedRoom 
        FROM Students 
        WHERE Id = @StudentId;
        
        IF @AssignedRoom IS NULL
        BEGIN
            RAISERROR('Student not found.', 16, 1);
            RETURN;
        END
        
        -- Delete related records first (to maintain referential integrity)
        DELETE FROM Attendance WHERE StudentId = @StudentId;
        DELETE FROM Complaints WHERE StudentId = @StudentId;
        DELETE FROM Visitors WHERE StudentId = @StudentId;
        DELETE FROM Fees WHERE StudentId = @StudentId;
        
        -- Delete the student
        DELETE FROM Students WHERE Id = @StudentId;
        
        -- Check room occupancy and update status
        DECLARE @RemainingStudents INT;
        DECLARE @RoomCapacity INT;
        
        SELECT @RemainingStudents = COUNT(*) 
        FROM Students 
        WHERE AssignedRoom = @AssignedRoom;
        
        SELECT @RoomCapacity = Capacity
        FROM Rooms
        WHERE RoomNo = @AssignedRoom;
        
        -- Set to Available if room is below capacity, Occupied if at full capacity
        IF @RemainingStudents < @RoomCapacity
        BEGIN
            UPDATE Rooms 
            SET Status = 'Available' 
            WHERE RoomNo = @AssignedRoom;
        END
        
        COMMIT TRANSACTION;
        
        -- Return success message
        SELECT 
            @StudentId AS StudentId,
            'Student and all related records deleted successfully.' AS Message,
            1 AS Success;
            
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        SELECT 
            0 AS StudentId,
            ERROR_MESSAGE() AS Message,
            0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 6. STORED PROCEDURE - GET ALL ROOMS
-- =====================================================
CREATE PROCEDURE sp_GetAllRooms
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        RoomNo,
        Capacity,
        Status
    FROM Rooms
    ORDER BY Id;
END;

GO

-- =====================================================
-- 7. STORED PROCEDURE - ADD ROOM
-- =====================================================
CREATE PROCEDURE sp_AddRoom
    @RoomNo VARCHAR(10),
    @Capacity INT,
    @Status VARCHAR(20),
    @NewRoomId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if room number already exists
        IF EXISTS (SELECT 1 FROM Rooms WHERE RoomNo = @RoomNo)
        BEGIN
            SET @NewRoomId = -1;
            SELECT 'Room number already exists' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Insert new room
        INSERT INTO Rooms (RoomNo, Capacity, Status)
        VALUES (@RoomNo, @Capacity, @Status);
        
        SET @NewRoomId = SCOPE_IDENTITY();
        SELECT 'Room added successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SET @NewRoomId = -1;
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 8. STORED PROCEDURE - UPDATE ROOM
-- =====================================================
CREATE PROCEDURE sp_UpdateRoom
    @Id INT,
    @RoomNo VARCHAR(10),
    @Capacity INT,
    @Status VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if room exists
        IF NOT EXISTS (SELECT 1 FROM Rooms WHERE Id = @Id)
        BEGIN
            SELECT 'Room not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Check if room number already exists for another room
        IF EXISTS (SELECT 1 FROM Rooms WHERE RoomNo = @RoomNo AND Id != @Id)
        BEGIN
            SELECT 'Room number already exists' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Update room
        UPDATE Rooms
        SET RoomNo = @RoomNo,
            Capacity = @Capacity,
            Status = @Status
        WHERE Id = @Id;
        
        SELECT 'Room updated successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 9. STORED PROCEDURE - DELETE ROOM
-- =====================================================
CREATE PROCEDURE sp_DeleteRoom
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if room exists
        IF NOT EXISTS (SELECT 1 FROM Rooms WHERE Id = @Id)
        BEGIN
            SELECT 'Room not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Check if room is assigned to any students using JOIN
        IF EXISTS (
            SELECT 1 
            FROM Rooms r
            INNER JOIN Students s ON s.AssignedRoom = r.RoomNo
            WHERE r.Id = @Id
        )
        BEGIN
            SELECT 'Cannot delete room that is assigned to students' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Delete room
        DELETE FROM Rooms WHERE Id = @Id;
        
        SELECT 'Room deleted successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO
-- =====================================================
-- 10. STORED PROCEDURE - GET ALL STAFF
-- =====================================================
CREATE PROCEDURE sp_GetAllStaff
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT Id, Name, Role, Contact
    FROM Staff
    ORDER BY Id;
END;

GO

-- =====================================================
-- 11. STORED PROCEDURE - ADD STAFF
-- =====================================================
CREATE PROCEDURE sp_AddStaff
    @Name VARCHAR(100),
    @Role VARCHAR(50),
    @Contact VARCHAR(20),
    @NewStaffId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Staff WHERE Contact = @Contact)
        BEGIN
            SET @NewStaffId = -1;
            SELECT 'Contact number already exists' AS Message, 0 AS Success;
            RETURN;
        END
        
        INSERT INTO Staff (Name, Role, Contact)
        VALUES (@Name, @Role, @Contact);
        
        SET @NewStaffId = SCOPE_IDENTITY();
        SELECT 'Staff added successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SET @NewStaffId = -1;
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 12. STORED PROCEDURE - UPDATE STAFF
-- =====================================================
CREATE PROCEDURE sp_UpdateStaff
    @Id INT,
    @Name VARCHAR(100),
    @Role VARCHAR(50),
    @Contact VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Staff WHERE Id = @Id)
        BEGIN
            SELECT 'Staff not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        IF EXISTS (SELECT 1 FROM Staff WHERE Contact = @Contact AND Id != @Id)
        BEGIN
            SELECT 'Contact number already exists' AS Message, 0 AS Success;
            RETURN;
        END
        
        UPDATE Staff
        SET Name = @Name, Role = @Role, Contact = @Contact
        WHERE Id = @Id;
        
        SELECT 'Staff updated successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 13. STORED PROCEDURE - DELETE STAFF
-- =====================================================
CREATE PROCEDURE sp_DeleteStaff
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Staff WHERE Id = @Id)
        BEGIN
            SELECT 'Staff not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        DELETE FROM Staff WHERE Id = @Id;
        SELECT 'Staff deleted successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 14. STORED PROCEDURE - GET ALL FEES
-- =====================================================
CREATE PROCEDURE sp_GetAllFees
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT Id, StudentId, StudentName, Amount, DueDate, IsPaid, PaidDate
    FROM Fees
    ORDER BY Id;
END;

GO

-- =====================================================
-- 15. STORED PROCEDURE - ADD FEE
-- =====================================================
CREATE PROCEDURE sp_AddFee
    @StudentId INT,
    @StudentName VARCHAR(100),
    @Amount DECIMAL(10,2),
    @DueDate DATE,
    @IsPaid BIT,
    @NewFeeId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Fees (StudentId, StudentName, Amount, DueDate, IsPaid, PaidDate)
        VALUES (@StudentId, @StudentName, @Amount, @DueDate, @IsPaid, CASE WHEN @IsPaid = 1 THEN GETDATE() ELSE NULL END);
        
        SET @NewFeeId = SCOPE_IDENTITY();
        SELECT 'Fee record added successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SET @NewFeeId = -1;
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 16. STORED PROCEDURE - UPDATE FEE
-- =====================================================
CREATE PROCEDURE sp_UpdateFee
    @Id INT,
    @StudentId INT,
    @StudentName VARCHAR(100),
    @Amount DECIMAL(10,2),
    @DueDate DATE,
    @IsPaid BIT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Fees WHERE Id = @Id)
        BEGIN
            SELECT 'Fee record not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        UPDATE Fees
        SET StudentId = @StudentId,
            StudentName = @StudentName,
            Amount = @Amount,
            DueDate = @DueDate,
            IsPaid = @IsPaid,
            PaidDate = CASE WHEN @IsPaid = 1 AND PaidDate IS NULL THEN GETDATE() ELSE PaidDate END
        WHERE Id = @Id;
        
        SELECT 'Fee record updated successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 17. STORED PROCEDURE - DELETE FEE
-- =====================================================
CREATE PROCEDURE sp_DeleteFee
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Fees WHERE Id = @Id)
        BEGIN
            SELECT 'Fee record not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        DELETE FROM Fees WHERE Id = @Id;
        SELECT 'Fee record deleted successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 18. STORED PROCEDURE - RECORD PAYMENT
-- =====================================================
CREATE PROCEDURE sp_RecordPayment
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Fees WHERE Id = @Id)
        BEGIN
            SELECT 'Fee record not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        UPDATE Fees
        SET IsPaid = 1, PaidDate = GETDATE()
        WHERE Id = @Id;
        
        SELECT 'Payment recorded successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO


-- =====================================================
-- 19. STORED PROCEDURE - GET ALL VISITORS
-- =====================================================
CREATE PROCEDURE sp_GetAllVisitors
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT Id, StudentId, StudentName, VisitorName, Relation, VisitDate, CheckInTime, CheckOutTime, Contact
    FROM Visitors
    ORDER BY VisitDate DESC, CheckInTime DESC;
END;

GO

-- =====================================================
-- 20. STORED PROCEDURE - ADD VISITOR
-- =====================================================
CREATE PROCEDURE sp_AddVisitor
    @StudentId INT,
    @StudentName VARCHAR(100),
    @VisitorName VARCHAR(100),
    @Relation VARCHAR(50),
    @VisitDate DATE,
    @CheckInTime DATETIME,
    @CheckOutTime DATETIME = NULL,
    @Contact VARCHAR(20),
    @NewVisitorId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Validate CheckOutTime must be greater than CheckInTime if both are provided
        IF @CheckOutTime IS NOT NULL AND @CheckInTime IS NOT NULL AND @CheckOutTime <= @CheckInTime
        BEGIN
            SET @NewVisitorId = -1;
            SELECT 'Check-out time must be greater than check-in time.' AS Message, 0 AS Success;
            RETURN;
        END
        
        INSERT INTO Visitors (StudentId, StudentName, VisitorName, Relation, VisitDate, CheckInTime, CheckOutTime, Contact)
        VALUES (@StudentId, @StudentName, @VisitorName, @Relation, @VisitDate, @CheckInTime, @CheckOutTime, @Contact);
        
        SET @NewVisitorId = SCOPE_IDENTITY();
        SELECT 'Visitor record added successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SET @NewVisitorId = -1;
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 21. STORED PROCEDURE - UPDATE VISITOR
-- =====================================================
CREATE PROCEDURE sp_UpdateVisitor
    @Id INT,
    @StudentId INT,
    @StudentName VARCHAR(100),
    @VisitorName VARCHAR(100),
    @Relation VARCHAR(50),
    @VisitDate DATE,
    @CheckInTime DATETIME,
    @CheckOutTime DATETIME = NULL,
    @Contact VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Visitors WHERE Id = @Id)
        BEGIN
            SELECT 'Visitor record not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Validate CheckOutTime must be greater than CheckInTime if both are provided
        IF @CheckOutTime IS NOT NULL AND @CheckInTime IS NOT NULL AND @CheckOutTime <= @CheckInTime
        BEGIN
            SELECT 'Check-out time must be greater than check-in time.' AS Message, 0 AS Success;
            RETURN;
        END
        
        UPDATE Visitors
        SET StudentId = @StudentId,
            StudentName = @StudentName,
            VisitorName = @VisitorName,
            Relation = @Relation,
            VisitDate = @VisitDate,
            CheckInTime = @CheckInTime,
            CheckOutTime = @CheckOutTime,
            Contact = @Contact
        WHERE Id = @Id;
        
        SELECT 'Visitor record updated successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 22. STORED PROCEDURE - DELETE VISITOR
-- =====================================================
CREATE PROCEDURE sp_DeleteVisitor
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Visitors WHERE Id = @Id)
        BEGIN
            SELECT 'Visitor record not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        DELETE FROM Visitors WHERE Id = @Id;
        SELECT 'Visitor record deleted successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- 23. STORED PROCEDURE - CHECK OUT VISITOR
-- =====================================================
CREATE PROCEDURE sp_CheckOutVisitor
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        DECLARE @CheckInTime DATETIME;
        
        -- Get the check-in time and verify visitor exists
        SELECT @CheckInTime = CheckInTime 
        FROM Visitors 
        WHERE Id = @Id;
        
        IF @CheckInTime IS NULL
        BEGIN
            SELECT 'Visitor record not found or not checked in.' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Ensure CheckOutTime will be greater than CheckInTime
        IF GETDATE() <= @CheckInTime
        BEGIN
            SELECT 'Check-out time must be greater than check-in time.' AS Message, 0 AS Success;
            RETURN;
        END
        
        UPDATE Visitors
        SET CheckOutTime = GETDATE()
        WHERE Id = @Id;
        
        SELECT 'Visitor checked out successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- COMPLAINT MANAGEMENT PROCEDURES
-- =====================================================

-- Drop existing complaint procedures if they exist
IF OBJECT_ID('sp_DeleteComplaint', 'P') IS NOT NULL
    DROP PROCEDURE sp_DeleteComplaint;
GO

IF OBJECT_ID('sp_UpdateComplaint', 'P') IS NOT NULL
    DROP PROCEDURE sp_UpdateComplaint;
GO

IF OBJECT_ID('sp_AddComplaint', 'P') IS NOT NULL
    DROP PROCEDURE sp_AddComplaint;
GO

IF OBJECT_ID('sp_GetAllComplaints', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetAllComplaints;
GO

-- =====================================================
-- 1. GET ALL COMPLAINTS
-- =====================================================


CREATE PROCEDURE sp_GetAllComplaints
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        c.Id,
        c.StudentId,
        s.Name AS StudentName,
        c.Description,
        c.Status,
        c.DateSubmitted,
        c.ResolvedDate
    FROM Complaints c
    INNER JOIN Students s ON c.StudentId = s.Id
    ORDER BY c.DateSubmitted DESC;
END;
GO

-- =====================================================
-- 2. ADD COMPLAINT
-- =====================================================
CREATE PROCEDURE sp_AddComplaint
    @StudentId INT,
    @Description NVARCHAR(500),
    @Status NVARCHAR(50),
    @DateSubmitted DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Validate student exists
        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)
        BEGIN
            SELECT 'Student not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        IF LTRIM(RTRIM(@Description)) = ''
        BEGIN
            SELECT 'Description is required' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Insert complaint
        INSERT INTO Complaints (StudentId, StudentName, Description, Status, DateSubmitted)
        SELECT @StudentId, Name, @Description, @Status, @DateSubmitted
        FROM Students WHERE Id = @StudentId;
        
        SELECT 'Complaint added successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;
GO

-- =====================================================
-- 3. UPDATE COMPLAINT
-- =====================================================
CREATE PROCEDURE sp_UpdateComplaint
    @Id INT,
    @StudentId INT,
    @Description NVARCHAR(500),
    @Status NVARCHAR(50),
    @DateSubmitted DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if complaint exists
        IF NOT EXISTS (SELECT 1 FROM Complaints WHERE Id = @Id)
        BEGIN
            SELECT 'Complaint not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Validate student exists
        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)
        BEGIN
            SELECT 'Student not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        IF LTRIM(RTRIM(@Description)) = ''
        BEGIN
            SELECT 'Description is required' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Update complaint
        UPDATE Complaints
        SET StudentId = @StudentId,
            StudentName = (SELECT Name FROM Students WHERE Id = @StudentId),
            Description = @Description,
            Status = @Status,
            DateSubmitted = @DateSubmitted
        WHERE Id = @Id;
        
        SELECT 'Complaint updated successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;
GO

-- =====================================================
-- 4. DELETE COMPLAINT
-- =====================================================
CREATE PROCEDURE sp_DeleteComplaint
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if complaint exists
        IF NOT EXISTS (SELECT 1 FROM Complaints WHERE Id = @Id)
        BEGIN
            SELECT 'Complaint not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Delete complaint
        DELETE FROM Complaints WHERE Id = @Id;
        
        SELECT 'Complaint deleted successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- ATTENDANCE MANAGEMENT PROCEDURES
-- =====================================================

-- =====================================================
-- 24. STORED PROCEDURE - GET ALL ATTENDANCE
-- =====================================================
CREATE PROCEDURE sp_GetAllAttendance
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.Id,
        a.StudentId,
        s.Name AS StudentName,
        a.RoomNumber,
        a.[Date],
        a.Status
    FROM Attendance a
    INNER JOIN Students s ON a.StudentId = s.Id
    ORDER BY a.[Date] DESC, a.StudentId;
END;
GO

-- =====================================================
-- 25. STORED PROCEDURE - MARK ATTENDANCE
-- =====================================================
CREATE PROCEDURE sp_MarkAttendance
    @StudentId INT,
    @Date DATE,
    @Status VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Validate student exists
        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)
        BEGIN
            SELECT 'Student not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Check if attendance already exists for this student on this date
        IF EXISTS (SELECT 1 FROM Attendance WHERE StudentId = @StudentId AND [Date] = @Date)
        BEGIN
            SELECT 'Attendance already marked for this student on this date' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Insert attendance
        INSERT INTO Attendance (StudentId, StudentName, RoomNumber, [Date], Status)
        SELECT 
            @StudentId, 
            s.Name, 
            s.AssignedRoom, 
            @Date, 
            @Status
        FROM Students s 
        WHERE s.Id = @StudentId;
        
        SELECT 'Attendance marked successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;
GO

-- =====================================================
-- 26. STORED PROCEDURE - UPDATE ATTENDANCE
-- =====================================================
CREATE PROCEDURE sp_UpdateAttendance
    @Id INT,
    @StudentId INT,
    @Date DATE,
    @Status VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if attendance record exists
        IF NOT EXISTS (SELECT 1 FROM Attendance WHERE Id = @Id)
        BEGIN
            SELECT 'Attendance record not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Validate student exists
        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)
        BEGIN
            SELECT 'Student not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Update attendance
        UPDATE Attendance
        SET StudentId = @StudentId,
            StudentName = (SELECT Name FROM Students WHERE Id = @StudentId),
            RoomNumber = (SELECT AssignedRoom FROM Students WHERE Id = @StudentId),
            [Date] = @Date,
            Status = @Status
        WHERE Id = @Id;
        
        SELECT 'Attendance updated successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;
GO

-- =====================================================
-- 27. STORED PROCEDURE - DELETE ATTENDANCE
-- =====================================================
CREATE PROCEDURE sp_DeleteAttendance
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if attendance record exists
        IF NOT EXISTS (SELECT 1 FROM Attendance WHERE Id = @Id)
        BEGIN
            SELECT 'Attendance record not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Delete attendance
        DELETE FROM Attendance WHERE Id = @Id;
        
        SELECT 'Attendance record deleted successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;
GO

-- =====================================================
-- 28. STORED PROCEDURE - MARK ALL PRESENT TODAY
-- =====================================================
CREATE PROCEDURE sp_MarkAllPresentToday
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        DECLARE @Today DATE = CAST(GETDATE() AS DATE);
        DECLARE @MarkedCount INT = 0;
        
        -- Insert attendance for all students who don't have a record for today
        INSERT INTO Attendance (StudentId, StudentName, RoomNumber, [Date], Status)
        SELECT 
            s.Id,
            s.Name,
            s.AssignedRoom,
            @Today,
            'Present'
        FROM Students s
        WHERE NOT EXISTS (
            SELECT 1 FROM Attendance a 
            WHERE a.StudentId = s.Id AND a.[Date] = @Today
        );
        
        SET @MarkedCount = @@ROWCOUNT;
        
        SELECT CONCAT(@MarkedCount, ' students marked as present for today') AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;


GO

-- =====================================================
-- HOSTEL MANAGEMENT PROCEDURES
-- =====================================================

-- =====================================================
-- 29. STORED PROCEDURE - GET ALL HOSTELS
-- =====================================================
CREATE PROCEDURE sp_GetAllHostels
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT Id, Name, Location, Warden
    FROM Hostels
    ORDER BY Id;
END;
GO

-- =====================================================
-- 30. STORED PROCEDURE - ADD HOSTEL
-- =====================================================
CREATE PROCEDURE sp_AddHostel
    @Name VARCHAR(100),
    @Location VARCHAR(255),
    @Warden VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if hostel name already exists
        IF EXISTS (SELECT 1 FROM Hostels WHERE Name = @Name)
        BEGIN
            SELECT 'Hostel name already exists' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Insert new hostel
        INSERT INTO Hostels (Name, Location, Warden)
        VALUES (@Name, @Location, @Warden);
        
        SELECT 'Hostel added successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;
GO

-- =====================================================
-- 31. STORED PROCEDURE - UPDATE HOSTEL
-- =====================================================
CREATE PROCEDURE sp_UpdateHostel
    @Id INT,
    @Name VARCHAR(100),
    @Location VARCHAR(255),
    @Warden VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if hostel exists
        IF NOT EXISTS (SELECT 1 FROM Hostels WHERE Id = @Id)
        BEGIN
            SELECT 'Hostel not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Check if name already exists for another hostel
        IF EXISTS (SELECT 1 FROM Hostels WHERE Name = @Name AND Id != @Id)
        BEGIN
            SELECT 'Hostel name already exists' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Update hostel
        UPDATE Hostels
        SET Name = @Name,
            Location = @Location,
            Warden = @Warden
        WHERE Id = @Id;
        
        SELECT 'Hostel updated successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;
GO

-- =====================================================
-- 32. STORED PROCEDURE - DELETE HOSTEL
-- =====================================================
CREATE PROCEDURE sp_DeleteHostel
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if hostel exists
        IF NOT EXISTS (SELECT 1 FROM Hostels WHERE Id = @Id)
        BEGIN
            SELECT 'Hostel not found' AS Message, 0 AS Success;
            RETURN;
        END
        
        -- Delete hostel
        DELETE FROM Hostels WHERE Id = @Id;
        
        SELECT 'Hostel deleted successfully' AS Message, 1 AS Success;
    END TRY
    BEGIN CATCH
        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;
    END CATCH
END;

GO

-- =====================================================
-- VERIFICATION QUERIES
-- =====================================================
SELECT 'Students' AS TableName, COUNT(*) AS RecordCount FROM Students
UNION ALL
SELECT 'Rooms', COUNT(*) FROM Rooms
UNION ALL
SELECT 'Hostels', COUNT(*) FROM Hostels
UNION ALL
SELECT 'Staff', COUNT(*) FROM Staff
UNION ALL
SELECT 'Fees', COUNT(*) FROM Fees
UNION ALL
SELECT 'Attendance', COUNT(*) FROM Attendance
UNION ALL
SELECT 'LoginUsers', COUNT(*) FROM LoginUsers;

GO




-- ========================================
-- HOSTEL MANAGEMENT SYSTEM - TRIGGERS
-- ========================================
-- This file contains database triggers for automatic data management
-- Execute this file AFTER running HostelManagementQuery.sql

USE HostelManagementSystemDB;
GO

-- ========================================
-- TRIGGER 1: Auto-Update StudentName in Related Tables
-- ========================================
-- Purpose: When a student's name is updated in Students table,
--          automatically update the denormalized StudentName in
--          Fees, Complaints, Visitors, and Attendance tables
-- ========================================


CREATE TRIGGER trg_UpdateStudentName
ON Students
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if Name was actually changed
    IF UPDATE(Name)
    BEGIN
        -- Update Fees table
        UPDATE f
        SET f.StudentName = i.Name
        FROM Fees f
        INNER JOIN inserted i ON f.StudentId = i.Id
        INNER JOIN deleted d ON i.Id = d.Id
        WHERE i.Name <> d.Name;
        
        -- Update Complaints table
        UPDATE c
        SET c.StudentName = i.Name
        FROM Complaints c
        INNER JOIN inserted i ON c.StudentId = i.Id
        INNER JOIN deleted d ON i.Id = d.Id
        WHERE i.Name <> d.Name;
        
        -- Update Visitors table
        UPDATE v
        SET v.StudentName = i.Name
        FROM Visitors v
        INNER JOIN inserted i ON v.StudentId = i.Id
        INNER JOIN deleted d ON i.Id = d.Id
        WHERE i.Name <> d.Name;
        
        -- Update Attendance table
        UPDATE a
        SET a.StudentName = i.Name
        FROM Attendance a
        INNER JOIN inserted i ON a.StudentId = i.Id
        INNER JOIN deleted d ON i.Id = d.Id
        WHERE i.Name <> d.Name;
    END
END;
GO

PRINT 'Trigger 1: trg_UpdateStudentName created successfully';
GO

-- ========================================
-- TRIGGER 2: Validate Attendance Date
-- ========================================
-- Purpose: Prevent insertion of attendance records with future dates
--          and ensure AttendanceDate is not null
-- ========================================

IF OBJECT_ID('trg_ValidateAttendanceDate', 'TR') IS NOT NULL
    DROP TRIGGER trg_ValidateAttendanceDate;
GO

CREATE TRIGGER trg_ValidateAttendanceDate
ON Attendance
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check for future dates or null dates
    IF EXISTS (
        SELECT 1 
        FROM inserted 
        WHERE [Date] > CAST(GETDATE() AS DATE) 
           OR [Date] IS NULL
    )
    BEGIN
        RAISERROR('Attendance date cannot be in the future or null', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    
    -- If validation passes, insert the records
    INSERT INTO Attendance (StudentId, StudentName, RoomNumber, [Date], Status)
    SELECT StudentId, StudentName, RoomNumber, [Date], Status
    FROM inserted;
END;
GO

PRINT 'Trigger 2: trg_ValidateAttendanceDate created successfully';
GO

-- ========================================
-- VERIFICATION QUERIES
-- ========================================

-- View all triggers in the database
SELECT 
    OBJECT_NAME(parent_id) AS TableName,
    name AS TriggerName,
    type_desc AS TriggerType,
    create_date AS CreatedDate,
    modify_date AS ModifiedDate
FROM sys.triggers
WHERE parent_class = 1
ORDER BY TableName, TriggerName;
GO

