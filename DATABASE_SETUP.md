# 💾 Database Setup Guide - Hostel Management System

This comprehensive guide will help you set up the database for the Hostel Management System. The database uses Microsoft SQL Server and includes tables, stored procedures, triggers, and sample data.

## 📋 Table of Contents

- [Prerequisites](#prerequisites)
- [Quick Setup](#quick-setup)
- [Detailed Setup Instructions](#detailed-setup-instructions)
- [Database Structure](#database-structure)
- [Stored Procedures](#stored-procedures)
- [Sample Data](#sample-data)
- [Verification](#verification)
- [Troubleshooting](#troubleshooting)
- [Manual Setup](#manual-setup)

## 🔧 Prerequisites

Before setting up the database, ensure you have:

1. **SQL Server 2019 or later** installed
   - SQL Server Express (free) is sufficient
   - Download from: https://www.microsoft.com/sql-server/sql-server-downloads

2. **SQL Server Management Studio (SSMS)** (recommended)
   - Download from: https://docs.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms

3. **Appropriate permissions** to create databases and execute scripts

## ⚡ Quick Setup

The fastest way to set up the database:

### Step 1: Open SQL Server Management Studio

```
1. Launch SSMS
2. Connect to your SQL Server instance
   - Server name: localhost\SQLEXPRESS (or your instance name)
   - Authentication: Windows Authentication (recommended)
3. Click "Connect"
```

### Step 2: Execute Main Script

```sql
1. Open the file: HostelManagementQuery.sql
2. Click "Execute" (F5) or click the Execute button
3. Wait for completion message
```

This script will:
- ✅ Create the database `HostelManagementSystemDB`
- ✅ Create all 9 tables with relationships
- ✅ Insert sample data
- ✅ Create 32+ stored procedures
- ✅ Set up indexes for performance

### Step 3: Execute Triggers Script

```sql
1. Open the file: TriggersSetup.sql
2. Make sure you're using the correct database:
   USE HostelManagementSystemDB;
3. Click "Execute" (F5)
```

### Step 4: Verify Setup

```sql
-- Check if database was created
SELECT name FROM sys.databases WHERE name = 'HostelManagementSystemDB';

-- Check tables
USE HostelManagementSystemDB;
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;

-- Check sample data
SELECT COUNT(*) as StudentCount FROM Students;
SELECT COUNT(*) as RoomCount FROM Rooms;
```

You should see:
- Database created: ✅
- 9 tables created: ✅
- Sample data inserted: ✅
- Stored procedures created: ✅

## 📖 Detailed Setup Instructions

### Method 1: Using SSMS (Recommended)

#### Step 1: Connect to SQL Server

1. Open **SQL Server Management Studio**
2. In the "Connect to Server" dialog:
   - **Server type:** Database Engine
   - **Server name:** 
     - For local: `localhost\SQLEXPRESS` or `.\SQLEXPRESS`
     - Or your custom instance name
   - **Authentication:** Windows Authentication (recommended)
   - Click **Connect**

#### Step 2: Open the SQL Script

1. In SSMS, go to **File > Open > File**
2. Navigate to your project folder
3. Select `HostelManagementQuery.sql`
4. The script will open in a new query window

#### Step 3: Execute the Script

1. Review the script (optional)
2. Click the **Execute** button (or press F5)
3. Monitor the Messages pane for progress
4. Wait for "Commands completed successfully" message

**Expected Output:**
```
Database 'HostelManagementSystemDB' created successfully.
Table 'Students' created.
Table 'Rooms' created.
...
Sample data inserted.
Stored procedures created.
```

#### Step 4: Set Up Triggers

1. Open `TriggersSetup.sql` in SSMS
2. Execute the script (F5)
3. Verify trigger creation

#### Step 5: Configure Application

1. Open `App.config` in your application folder
2. Update the connection string:

```xml
<connectionStrings>
  <add name="HostelManagementDB" 
       connectionString="Server=YOUR_SERVER_NAME\SQLEXPRESS;Database=HostelManagementSystemDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Replace `YOUR_SERVER_NAME` with:
- `localhost` if running locally
- Your computer name (check in System Properties)
- Your SQL Server instance name

### Method 2: Using Command Line (sqlcmd)

#### Step 1: Open Command Prompt

```cmd
# Navigate to your project directory
cd "C:\path\to\HostelManagementSystem"
```

#### Step 2: Execute the Script

```cmd
sqlcmd -S localhost\SQLEXPRESS -E -i HostelManagementQuery.sql
```

Parameters:
- `-S`: Server name
- `-E`: Use Windows Authentication
- `-i`: Input file

For SQL Server Authentication:
```cmd
sqlcmd -S localhost\SQLEXPRESS -U username -P password -i HostelManagementQuery.sql
```

#### Step 3: Execute Triggers Script

```cmd
sqlcmd -S localhost\SQLEXPRESS -E -i TriggersSetup.sql
```

## 🗄 Database Structure

The database consists of **9 core tables** with relationships:

### 1. Students Table
```sql
CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender VARCHAR(20) CHECK (Gender IN ('Male', 'Female', 'Other')),
    Contact VARCHAR(20) NOT NULL UNIQUE,
    Address VARCHAR(255),
    AdmissionDate DATE NOT NULL,
    AssignedRoom VARCHAR(10) NOT NULL
);
```

**Purpose:** Stores student information and room assignments

**Indexes:**
- `IDX_Student_Name` - For quick name searches
- `IDX_Student_AssignedRoom` - For room-based queries
- `IDX_Student_AdmissionDate` - For date-based filtering

### 2. Rooms Table
```sql
CREATE TABLE Rooms (
    Id INT PRIMARY KEY IDENTITY(1,1),
    RoomNo VARCHAR(10) NOT NULL UNIQUE,
    Capacity INT NOT NULL,
    Status VARCHAR(20) CHECK (Status IN ('Available', 'Occupied'))
);
```

**Purpose:** Manages room inventory and availability

**Business Rules:**
- Unique room numbers
- Status must be 'Available' or 'Occupied'
- Capacity defines maximum occupants

### 3. Hostels Table
```sql
CREATE TABLE Hostels (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL,
    Location VARCHAR(255),
    Warden VARCHAR(100)
);
```

**Purpose:** Tracks multiple hostel buildings and their wardens

### 4. Staff Table
```sql
CREATE TABLE Staff (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL,
    Role VARCHAR(50) NOT NULL,
    Contact VARCHAR(20) NOT NULL UNIQUE
);
```

**Purpose:** Employee records management

**Common Roles:**
- Warden
- Security Guard
- Cleaner
- Maintenance
- Cook
- Admin Staff

### 5. Fees Table
```sql
CREATE TABLE Fees (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT NOT NULL,
    StudentName VARCHAR(100) NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    DueDate DATE NOT NULL,
    IsPaid BIT NOT NULL DEFAULT 0,
    PaidDate DATE NULL,
    FOREIGN KEY (StudentId) REFERENCES Students(Id)
);
```

**Purpose:** Fee collection and payment tracking

**Key Features:**
- Links to Students table
- Payment status tracking
- Due date management

### 6. Visitors Table
```sql
CREATE TABLE Visitors (
    Id INT PRIMARY KEY IDENTITY(1,1),
    VisitorName VARCHAR(100) NOT NULL,
    StudentId INT NOT NULL,
    StudentName VARCHAR(100) NOT NULL,
    Relationship VARCHAR(50),
    VisitDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (StudentId) REFERENCES Students(Id)
);
```

**Purpose:** Visitor log and security tracking

**Relationship Types:**
- Parent
- Sibling
- Friend
- Relative
- Guardian
- Other

### 7. Complaints Table
```sql
CREATE TABLE Complaints (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT NOT NULL,
    StudentName VARCHAR(100) NOT NULL,
    ComplaintText VARCHAR(500) NOT NULL,
    Status VARCHAR(20) DEFAULT 'Pending' CHECK (Status IN ('Pending', 'In Progress', 'Resolved')),
    SubmittedDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (StudentId) REFERENCES Students(Id)
);
```

**Purpose:** Complaint management system

**Status Flow:**
1. Pending (initial)
2. In Progress (being addressed)
3. Resolved (completed)

### 8. Attendance Table
```sql
CREATE TABLE Attendance (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT NOT NULL,
    StudentName VARCHAR(100) NOT NULL,
    Date DATE NOT NULL,
    Status VARCHAR(10) CHECK (Status IN ('Present', 'Absent')),
    FOREIGN KEY (StudentId) REFERENCES Students(Id)
);
```

**Purpose:** Daily attendance tracking

**Features:**
- Date-based records
- Present/Absent status
- Historical tracking

### 9. LoginUsers Table
```sql
CREATE TABLE LoginUsers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL
);
```

**Purpose:** Authentication and authorization

**Roles:**
- Admin (full access)
- Warden (management access)
- Staff (limited access)

## 🔄 Stored Procedures

The database includes **32+ stored procedures** for CRUD operations:

### Student Procedures
- `sp_GetAllStudents` - Retrieve all students
- `sp_AddStudent` - Add new student
- `sp_UpdateStudent` - Update student information
- `sp_DeleteStudent` - Remove student record

### Room Procedures
- `sp_GetAllRooms` - List all rooms
- `sp_AddRoom` - Create new room
- `sp_UpdateRoom` - Update room details
- `sp_DeleteRoom` - Remove room

### Hostel Procedures
- `sp_GetAllHostels` - List all hostels
- `sp_AddHostel` - Add new hostel
- `sp_UpdateHostel` - Update hostel information
- `sp_DeleteHostel` - Remove hostel

### Staff Procedures
- `sp_GetAllStaff` - List all staff members
- `sp_AddStaff` - Add new staff member
- `sp_UpdateStaff` - Update staff details
- `sp_DeleteStaff` - Remove staff record

### Fee Procedures
- `sp_GetAllFees` - List all fee records
- `sp_AddFee` - Create new fee record
- `sp_UpdateFee` - Update fee information
- `sp_DeleteFee` - Remove fee record

### Visitor Procedures
- `sp_GetAllVisitors` - List all visitor logs
- `sp_AddVisitor` - Register new visitor
- `sp_UpdateVisitor` - Update visitor information
- `sp_DeleteVisitor` - Remove visitor log

### Complaint Procedures
- `sp_GetAllComplaints` - List all complaints
- `sp_AddComplaint` - Submit new complaint
- `sp_UpdateComplaint` - Update complaint status
- `sp_DeleteComplaint` - Remove complaint

### Attendance Procedures
- `sp_GetAllAttendance` - List all attendance records
- `sp_AddAttendance` - Mark attendance
- `sp_UpdateAttendance` - Update attendance status
- `sp_DeleteAttendance` - Remove attendance record

### Authentication Procedures
- `sp_ValidateLogin` - User authentication

### Example Usage:

```sql
-- Get all students
EXEC sp_GetAllStudents;

-- Add a new student
EXEC sp_AddStudent 
    @Name = 'John Doe',
    @DateOfBirth = '2000-05-15',
    @Gender = 'Male',
    @Contact = '1234567890',
    @Address = '123 Main St',
    @AdmissionDate = '2024-01-10',
    @AssignedRoom = '101';

-- Validate login
EXEC sp_ValidateLogin 
    @Username = 'admin',
    @Password = 'admin123';

-- Mark attendance
EXEC sp_AddAttendance
    @StudentId = 1,
    @StudentName = 'John Doe',
    @Date = '2024-01-15',
    @Status = 'Present';
```

## 📊 Sample Data

The database comes pre-loaded with comprehensive sample data for testing:

### Students (28 records)
- 2 students per occupied room
- Mix of male and female students
- Various admission dates
- Complete contact information

### Rooms (16 records)
- Room Numbers: 101-116
- Capacities: 2-4 persons
- Status: 14 Occupied, 2 Available
- Variety of room types

### Hostels (5 records)
- Main Hostel (Warden: John Smith)
- East Wing Hostel (Warden: Sarah Johnson)
- West Wing Hostel (Warden: Mike Wilson)
- North Block Hostel (Warden: Emily Brown)
- South Block Hostel (Warden: David Lee)

### Staff (11 members)
- 5 Wardens
- 2 Security Guards
- 2 Cleaners
- 1 Maintenance Staff
- 1 Cook

### Fees
- Records for all 28 students
- Various payment statuses
- Realistic amounts ($5000-$10000)
- Different due dates

### Visitors
- Multiple visitor logs
- Different relationship types
- Recent visit dates

### Complaints
- Mix of pending and resolved
- Various complaint types
- Recent submission dates

### Attendance
- 3 days of records
- Mix of present/absent
- Recent dates

### Login Users (3 accounts)
```
Username: admin     | Password: admin123    | Role: Admin
Username: warden    | Password: warden123   | Role: Warden
Username: staff     | Password: staff123    | Role: Staff
```

## ✅ Verification

### Verify Database Creation

```sql
-- Check if database exists
SELECT name, database_id, create_date 
FROM sys.databases 
WHERE name = 'HostelManagementSystemDB';
```

### Verify Tables

```sql
USE HostelManagementSystemDB;

-- List all tables
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Should return 9 tables:
-- Attendance, Complaints, Fees, Hostels, LoginUsers, Rooms, Staff, Students, Visitors
```

### Verify Data Counts

```sql
-- Check record counts
SELECT 'Students' as TableName, COUNT(*) as RecordCount FROM Students
UNION ALL
SELECT 'Rooms', COUNT(*) FROM Rooms
UNION ALL
SELECT 'Hostels', COUNT(*) FROM Hostels
UNION ALL
SELECT 'Staff', COUNT(*) FROM Staff
UNION ALL
SELECT 'Fees', COUNT(*) FROM Fees
UNION ALL
SELECT 'Visitors', COUNT(*) FROM Visitors
UNION ALL
SELECT 'Complaints', COUNT(*) FROM Complaints
UNION ALL
SELECT 'Attendance', COUNT(*) FROM Attendance
UNION ALL
SELECT 'LoginUsers', COUNT(*) FROM LoginUsers;

-- Expected results:
-- Students: 28
-- Rooms: 16
-- Hostels: 5
-- Staff: 11
-- Fees: 28
-- Visitors: 14
-- Complaints: 14
-- Attendance: 84 (28 students × 3 days)
-- LoginUsers: 3
```

### Verify Stored Procedures

```sql
-- List all stored procedures
SELECT name, create_date 
FROM sys.procedures 
WHERE schema_id = SCHEMA_ID('dbo')
ORDER BY name;

-- Count stored procedures
SELECT COUNT(*) as ProcedureCount 
FROM sys.procedures 
WHERE schema_id = SCHEMA_ID('dbo');

-- Should return 32+ procedures
```

### Test Sample Queries

```sql
-- Get all students with their room assignments
SELECT s.Name, s.Contact, s.AssignedRoom, r.Status
FROM Students s
LEFT JOIN Rooms r ON s.AssignedRoom = r.RoomNo
ORDER BY s.Name;

-- Get fee status summary
SELECT 
    CASE WHEN IsPaid = 1 THEN 'Paid' ELSE 'Pending' END as Status,
    COUNT(*) as Count,
    SUM(Amount) as TotalAmount
FROM Fees
GROUP BY IsPaid;

-- Get room occupancy statistics
SELECT 
    Status,
    COUNT(*) as RoomCount,
    SUM(Capacity) as TotalCapacity
FROM Rooms
GROUP BY Status;
```

## 🔧 Troubleshooting

### Common Issues and Solutions

#### Issue 1: "Cannot connect to SQL Server"

**Solutions:**
1. Check if SQL Server service is running:
   - Open **SQL Server Configuration Manager**
   - Check if **SQL Server (SQLEXPRESS)** is running
   - If stopped, right-click and select **Start**

2. Verify instance name:
   ```cmd
   sqlcmd -L
   ```
   This lists all SQL Server instances

3. Check Windows Firewall settings

#### Issue 2: "Database already exists"

**Solution:**
If you need to recreate the database:

```sql
-- Drop existing database (WARNING: This deletes all data!)
USE master;
GO

DROP DATABASE IF EXISTS HostelManagementSystemDB;
GO

-- Now run the main script again
```

#### Issue 3: "Login failed for user"

**Solutions:**
1. Use Windows Authentication if possible
2. Verify SQL Server allows mixed mode authentication:
   - Right-click SQL Server instance in SSMS
   - Properties > Security
   - Select "SQL Server and Windows Authentication mode"
   - Restart SQL Server service

#### Issue 4: "Object already exists"

**Solution:**
This usually happens when running scripts multiple times:

```sql
-- Drop and recreate specific table
USE HostelManagementSystemDB;
GO

DROP TABLE IF EXISTS TableName;
GO

-- Then recreate the table
```

#### Issue 5: Foreign Key Constraint Errors

**Solution:**
Ensure tables are created in the correct order:
1. Students (no dependencies)
2. Rooms (no dependencies)
3. Hostels (no dependencies)
4. Staff (no dependencies)
5. LoginUsers (no dependencies)
6. Fees (depends on Students)
7. Visitors (depends on Students)
8. Complaints (depends on Students)
9. Attendance (depends on Students)

#### Issue 6: Connection String Not Working

**Solutions:**

1. **Find your SQL Server instance name:**
   ```powershell
   # PowerShell
   Get-Service | Where-Object {$_.Name -like "*SQL*"}
   ```

2. **Test connection string:**
   ```csharp
   // In your application
   try {
       using (var connection = new SqlConnection(connectionString))
       {
           connection.Open();
           MessageBox.Show("Connection successful!");
       }
   }
   catch (Exception ex) {
       MessageBox.Show($"Connection failed: {ex.Message}");
   }
   ```

3. **Common connection strings:**
   ```xml
   <!-- Local SQL Express with Windows Auth -->
   Server=localhost\SQLEXPRESS;Database=HostelManagementSystemDB;Integrated Security=True;
   
   <!-- Local SQL Express with SQL Auth -->
   Server=localhost\SQLEXPRESS;Database=HostelManagementSystemDB;User Id=sa;Password=yourpassword;
   
   <!-- Default instance -->
   Server=localhost;Database=HostelManagementSystemDB;Integrated Security=True;
   ```

## 📝 Manual Setup

If you prefer to set up the database manually:

### Step 1: Create Database

```sql
CREATE DATABASE HostelManagementSystemDB;
GO

USE HostelManagementSystemDB;
GO
```

### Step 2: Create Tables (in order)

1. Students table
2. Rooms table
3. Hostels table
4. Staff table
5. LoginUsers table
6. Fees table (with FK to Students)
7. Visitors table (with FK to Students)
8. Complaints table (with FK to Students)
9. Attendance table (with FK to Students)

### Step 3: Insert Sample Data

Use INSERT statements from the main SQL script.

### Step 4: Create Stored Procedures

Execute each stored procedure creation statement from the script.

### Step 5: Set Up Triggers

Run the TriggersSetup.sql script.

## 📚 Additional Resources

- **SQL Script:** `HostelManagementQuery.sql` - Main database creation script
- **Triggers:** `TriggersSetup.sql` - Database triggers setup
- **Procedures Documentation:** `HostelManagementQuery_StoredProcedures_Explanation.md`
- **Quick Reference:** `Database_README.md`

## 🎯 Next Steps

After successful database setup:

1. ✅ Configure `App.config` with your connection string
2. ✅ Build and run the application
3. ✅ Test login with sample credentials
4. ✅ Explore all features with sample data
5. ✅ Customize as needed for your requirements

## 💡 Tips

- **Backup:** Always backup your database before making changes
- **Security:** Change default passwords in production
- **Performance:** Indexes are already set up for optimal performance
- **Maintenance:** Regularly check and optimize database
- **Testing:** Use sample data for testing before going live

## ⚠️ Important Notes

- **Production Use:** Implement proper password hashing (current implementation uses plain text)
- **Backup:** Set up regular automated backups
- **Security:** Use strong passwords and limit access
- **Performance:** Monitor query performance and add indexes as needed
- **Validation:** Add appropriate data validation constraints

---

## 📧 Support

If you encounter issues not covered in this guide:

1. Check the [Troubleshooting](#troubleshooting) section
2. Review SQL Server error logs
3. Consult SQL Server documentation
4. Open an issue on GitHub

---

**Database Version:** 1.0  
**Last Updated:** January 2026  
**Compatible with:** SQL Server 2019+

