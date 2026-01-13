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

IF OBJECT_ID('trg_UpdateStudentName', 'TR') IS NOT NULL
    DROP TRIGGER trg_UpdateStudentName;
GO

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

PRINT '';
PRINT '========================================';
PRINT 'TRIGGERS SETUP COMPLETED SUCCESSFULLY';
PRINT '========================================';
PRINT '';
PRINT 'Created Triggers:';
PRINT '1. trg_UpdateStudentName - Auto-syncs student names across tables';
PRINT '2. trg_ValidateAttendanceDate - Prevents future attendance dates';
PRINT '';
PRINT 'Execute the verification query above to see all triggers.';
GO
