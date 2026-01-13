# Stored Procedures — Line-by-Line Explanation

This document contains a literal, line-by-line explanation of the stored procedures defined in `HostelManagementQuery.sql`. It covers each SQL line (quoted) followed by a concise explanation of what that line does.

---

## sp_ValidateLogin

"CREATE PROCEDURE sp_ValidateLogin"
- Declares a new stored procedure named `sp_ValidateLogin`.

"    @Username VARCHAR(50),"
- Input parameter `@Username` of type `VARCHAR(50)`.

"    @Password VARCHAR(255)"
- Input parameter `@Password` of type `VARCHAR(255)`.

"AS"
- Begins the procedure body.

"BEGIN"
- Starts the procedural block.

"    SET NOCOUNT ON;"
- Disables the "n rows affected" informational message to avoid extra result set noise.

"    -- Check credentials and return user info if valid"
- Comment describing the upcoming logic.

"    SELECT "
- Start of a SELECT statement to return columns when credentials match.

"        Id,"
- Selects the `Id` column from `LoginUsers`.

"        Username,"
- Selects the `Username` column.

"        'Login successful' AS Message"
- Returns a literal string `'Login successful'` as column `Message` when a row is returned.

"    FROM LoginUsers "
- Specifies the `LoginUsers` table.

"    WHERE Username = @Username AND Password = @Password;"
- Filters rows to those where `Username` and `Password` match the input parameters. (Note: compares plaintext passwords — consider hashing in production.)

"END;"
- Ends the procedure.

---

## sp_GetAllStudents

"CREATE PROCEDURE sp_GetAllStudents"
- Declares procedure `sp_GetAllStudents`.

"AS"
- Begins the procedure body.

"BEGIN"
- Starts the block.

"    SET NOCOUNT ON;"
- Suppresses row-count messages.

"    SELECT "
- Start SELECT clause returning student fields.

"        Id,"
- Selects `Id`.

"        Name,"
- Selects `Name`.

"        DateOfBirth,"
- Selects `DateOfBirth`.

"        Gender,"
- Selects `Gender`.

"        Contact,"
- Selects `Contact`.

"        Address,"
- Selects `Address`.

"        AdmissionDate,"
- Selects `AdmissionDate`.

"        AssignedRoom"
- Selects `AssignedRoom`.

"    FROM Students"
- From the `Students` table.

"    ORDER BY Id;"
- Orders results by `Id`.

"END;"
- Ends the procedure.

---

## sp_AddStudent

"CREATE PROCEDURE sp_AddStudent"
- Declares `sp_AddStudent`.

"    @Name VARCHAR(100),"
- Input parameter: student name.

"    @DateOfBirth DATE,"
- Input parameter: date of birth.

"    @Gender VARCHAR(20),"
- Input parameter: gender.

"    @Contact VARCHAR(20),"
- Input parameter: contact number (unique in table).

"    @Address VARCHAR(255),"
- Input parameter: address.

"    @AdmissionDate DATE,"
- Input parameter: admission date.

"    @AssignedRoom VARCHAR(10),"
- Input parameter: assigned room (e.g., 'Room 101').

"    @NewStudentId INT OUTPUT"
- Output parameter will hold the new student identity value.

"AS"
- Begins procedure body.

"BEGIN"
- Starts the block.

"    SET NOCOUNT ON;"
- Suppresses row count messages.

"    BEGIN TRY"
- Starts TRY block for structured error handling.

"        BEGIN TRANSACTION;"
- Begins a database transaction for atomic operations.

"        -- Check if contact already exists"
- Comment: prevent duplicate contact numbers.

"        IF EXISTS (SELECT 1 FROM Students WHERE Contact = @Contact)"
- Checks if any student already uses the provided contact.

"        BEGIN"
- Begin IF block.

"            RAISERROR('Contact number already exists. Please use a unique contact number.', 16, 1);"
- Raises an error with severity 16 and message about duplicate contact.

"            RETURN;"
- Returns from the procedure (exits early).

"        END"
- End IF.

"        -- Check room capacity"
- Comment: ensure assigned room exists and has available capacity.

"        DECLARE @RoomCapacity INT;"
- Declares a variable to store the room's capacity.

"        DECLARE @CurrentOccupancy INT;"
- Declares a variable to store current occupancy count.

"        SELECT @RoomCapacity = Capacity "
- Query to set `@RoomCapacity` from `Rooms`.

"        FROM Rooms "
- From `Rooms` table.

"        WHERE RoomNo = @AssignedRoom;"
- For the specified room identifier.

"        IF @RoomCapacity IS NULL"
- If no room matched (room does not exist).

"        BEGIN"
- Begin IF.

"            RAISERROR('Room does not exist.', 16, 1);"
- Raise error: room missing.

"            RETURN;"
- Exit procedure.

"        END"
- End IF.

"        SELECT @CurrentOccupancy = COUNT(*) "
- Counts students currently assigned to that room.

"        FROM Students "
- From `Students` table.

"        WHERE AssignedRoom = @AssignedRoom;"
- Where AssignedRoom equals the provided room.

"        IF @CurrentOccupancy >= @RoomCapacity"
- If room is already full (or over capacity).

"        BEGIN"
- Begin IF.

"            RAISERROR('Room is at full capacity. Cannot assign more students to this room.', 16, 1);"
- Raise error about full room.

"            RETURN;"
- Exit procedure.

"        END"
- End IF.

"        -- Insert new student"
- Comment: now insert the new student row.

"        INSERT INTO Students (Name, DateOfBirth, Gender, Contact, Address, AdmissionDate, AssignedRoom)"
- Insert statement listing columns.

"        VALUES (@Name, @DateOfBirth, @Gender, @Contact, @Address, @AdmissionDate, @AssignedRoom);"
- Values come from procedure parameters.

"        -- Get the new student ID"
- Comment: retrieve the identity value generated by the insert.

"        SET @NewStudentId = SCOPE_IDENTITY();"
- SCOPE_IDENTITY() returns the last identity value generated in this scope; stored in the output parameter.

"        COMMIT TRANSACTION;"
- Commit the transaction, making changes permanent.

"        -- Return success message"
- Comment: return a success result set.

"        SELECT "
- Begin SELECT returning success info.

"            @NewStudentId AS StudentId,"
- Return new student id as `StudentId`.

"            'Student added successfully.' AS Message,"
- Return a message string.

"            1 AS Success;"
- Return `1` to indicate success.

"    END TRY"
- End TRY block.

"    BEGIN CATCH"
- Begin CATCH block to handle errors.

"        IF @@TRANCOUNT > 0"
- If a transaction remains open...

"            ROLLBACK TRANSACTION;"
- ...roll it back to avoid partial changes.

"        SELECT "
- Return an error result set.

"            0 AS StudentId,"
- StudentId `0` indicates failure / no ID.

"            ERROR_MESSAGE() AS Message,"
- Return the SQL error message encountered.

"            0 AS Success;"
- Return `0` for Success.

"    END CATCH"
- End CATCH.

"END;"
- End stored procedure.

---

## sp_UpdateStudent

"CREATE PROCEDURE sp_UpdateStudent"
- Declares `sp_UpdateStudent`.

"    @StudentId INT,"
- Input parameter: which student to update.

"    @Name VARCHAR(100),"
- Updated name.

"    @DateOfBirth DATE,"
- Updated DOB.

"    @Gender VARCHAR(20),"
- Updated gender.

"    @Contact VARCHAR(20),"
- Updated contact (must remain unique among students).

"    @Address VARCHAR(255),"
- Updated address.

"    @AdmissionDate DATE,"
- Updated admission date.

"    @AssignedRoom VARCHAR(10)"
- Updated assigned room.

"AS"
- Begin body.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Begin TRY block.

"        BEGIN TRANSACTION;"
- Begin transaction.

"        -- Check if student exists"
- Comment.

"        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)"
- Verify target student exists.

"        BEGIN"
- Begin IF.

"            RAISERROR('Student not found.', 16, 1);"
- Raise error if not found.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Check if contact already exists for another student"
- Comment: ensure contact uniqueness across other students.

"        IF EXISTS (SELECT 1 FROM Students WHERE Contact = @Contact AND Id != @StudentId)"
- If another student uses the same contact.

"        BEGIN"
- Begin IF.

"            RAISERROR('Contact number already exists for another student.', 16, 1);"
- Raise error.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Get current room assignment"
- Comment: fetch the existing assigned room to compare against the new one.

"        DECLARE @OldRoom VARCHAR(10);"
- Declare a variable to hold old assigned room.

"        SELECT @OldRoom = AssignedRoom FROM Students WHERE Id = @StudentId;"
- Set `@OldRoom` to the student's current assigned room.

"        -- If room is changing, check new room capacity"
- Comment: only check capacity when room changes.

"        IF @OldRoom != @AssignedRoom"
- If the old room differs from supplied new room.

"        BEGIN"
- Begin IF.

"            DECLARE @RoomCapacity INT;"
- Declare variable for capacity.

"            DECLARE @CurrentOccupancy INT;"
- Declare variable for occupancy.

"            SELECT @RoomCapacity = Capacity "
- Get the capacity for the new room.

"            FROM Rooms "
- From Rooms table.

"            WHERE RoomNo = @AssignedRoom;"
- For the provided new room identifier.

"            IF @RoomCapacity IS NULL"
- If room does not exist.

"            BEGIN"
- Begin IF.

"                RAISERROR('Room does not exist.', 16, 1);"
- Raise error.

"                RETURN;"
- Exit.

"            END"
- End IF.

"            SELECT @CurrentOccupancy = COUNT(*) "
- Count current occupancy in the new room.

"            FROM Students "
- From Students.

"            WHERE AssignedRoom = @AssignedRoom;"
- Where assigned room equals the new room.

"            IF @CurrentOccupancy >= @RoomCapacity"
- If new room already full.

"            BEGIN"
- Begin IF.

"                RAISERROR('Room is at full capacity. Cannot assign more students to this room.', 16, 1);"
- Raise error about full room.

"                RETURN;"
- Exit.

"            END"
- End IF.

"        END"
- End conditional block for room change.

"        -- Update student"
- Comment.

"        UPDATE Students"
- Update statement for Students.

"        SET "
- Begin SET clause.

"            Name = @Name,"
- Update Name.

"            DateOfBirth = @DateOfBirth,"
- Update DateOfBirth.

"            Gender = @Gender,"
- Update Gender.

"            Contact = @Contact,"
- Update Contact.

"            Address = @Address,"
- Update Address.

"            AdmissionDate = @AdmissionDate,"
- Update AdmissionDate.

"            AssignedRoom = @AssignedRoom"
- Update AssignedRoom.

"        WHERE Id = @StudentId;"
- Limit update to the correct student.

"        COMMIT TRANSACTION;"
- Commit changes.

"        -- Return success message"
- Comment.

"        SELECT "
- Return success resultset.

"            @StudentId AS StudentId,"
- Return student id.

"            'Student updated successfully.' AS Message,"
- Return success message.

"            1 AS Success;"
- Return success flag.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        IF @@TRANCOUNT > 0"
- If transaction still open.

"            ROLLBACK TRANSACTION;"
- Roll it back.

"        SELECT "
- Return error result.

"            0 AS StudentId,"
- StudentId 0 indicates failure.

"            ERROR_MESSAGE() AS Message,"
- Return error message.

"            0 AS Success;"
- Return failure flag.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_DeleteStudent

"CREATE PROCEDURE sp_DeleteStudent"
- Declares `sp_DeleteStudent`.

"    @StudentId INT"
- Input parameter: Id of student to delete.

"AS"
- Begin body.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        BEGIN TRANSACTION;"
- Begin transaction.

"        -- Check if student exists"
- Comment.

"        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)"
- If student not found.

"        BEGIN"
- Begin IF.

"            RAISERROR('Student not found.', 16, 1);"
- Raise error.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Delete related records first (to maintain referential integrity)"
- Comment: remove dependent records before deleting student.

"        DELETE FROM Attendance WHERE StudentId = @StudentId;"
- Delete attendance rows for the student.

"        DELETE FROM Complaints WHERE StudentId = @StudentId;"
- Delete complaints.

"        DELETE FROM Visitors WHERE StudentId = @StudentId;"
- Delete visitor entries.

"        DELETE FROM Fees WHERE StudentId = @StudentId;"
- Delete fee records.

"        -- Finally, delete the student"
- Comment.

"        DELETE FROM Students WHERE Id = @StudentId;"
- Delete the student row itself.

"        COMMIT TRANSACTION;"
- Commit transaction.

"        -- Return success message"
- Comment.

"        SELECT "
- Success resultset.

"            @StudentId AS StudentId,"
- Return the deleted student id.

"            'Student and all related records deleted successfully.' AS Message,"
- Success message.

"            1 AS Success;"
- Success flag.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        IF @@TRANCOUNT > 0"
- If transaction open.

"            ROLLBACK TRANSACTION;"
- Roll back.

"        SELECT "
- Return error info.

"            0 AS StudentId,"
- Indicate failure.

"            ERROR_MESSAGE() AS Message,"
- Error message.

"            0 AS Success;"
- Failure flag.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_GetAllRooms

"CREATE PROCEDURE sp_GetAllRooms"
- Declares `sp_GetAllRooms`.

"AS"
- Begin body.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    SELECT "
- Returns room columns.

"        Id,"
- Room id.

"        RoomNo,"
- Room identifier.

"        Capacity,"
- Room capacity.

"        Status"
- Room status ('Available'/'Occupied').

"    FROM Rooms"
- From `Rooms` table.

"    ORDER BY Id;"
- Order by id.

"END;"
- End procedure.

---

## sp_AddRoom

"CREATE PROCEDURE sp_AddRoom"
- Declares `sp_AddRoom`.

"    @RoomNo VARCHAR(10),"
- Input room identifier.

"    @Capacity INT,"
- Capacity integer.

"    @Status VARCHAR(20),"
- Status string.

"    @NewRoomId INT OUTPUT"
- Output parameter for new room id.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        -- Check if room number already exists"
- Comment.

"        IF EXISTS (SELECT 1 FROM Rooms WHERE RoomNo = @RoomNo)"
- If a room with same RoomNo exists.

"        BEGIN"
- Begin IF.

"            SET @NewRoomId = -1;"
- Set output to -1 to indicate failure.

"            SELECT 'Room number already exists' AS Message, 0 AS Success;"
- Return message and failure flag.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Insert new room"
- Comment.

"        INSERT INTO Rooms (RoomNo, Capacity, Status)"
- Insert statement.

"        VALUES (@RoomNo, @Capacity, @Status);"
- Values from parameters.

"        SET @NewRoomId = SCOPE_IDENTITY();"
- Capture new identity.

"        SELECT 'Room added successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SET @NewRoomId = -1;"
- On error set output to -1.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error message.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_UpdateRoom

"CREATE PROCEDURE sp_UpdateRoom"
- Declares `sp_UpdateRoom`.

"    @Id INT,"
- Room id to update.

"    @RoomNo VARCHAR(10),"
- New RoomNo.

"    @Capacity INT,"
- New capacity.

"    @Status VARCHAR(20)"
- New status.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row count messages.

"    BEGIN TRY"
- Start TRY.

"        -- Check if room exists"
- Comment.

"        IF NOT EXISTS (SELECT 1 FROM Rooms WHERE Id = @Id)"
- If no room found with the provided Id.

"        BEGIN"
- Begin IF.

"            SELECT 'Room not found' AS Message, 0 AS Success;"
- Return not found message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Check if room number already exists for another room"
- Comment: avoid duplicate RoomNo.

"        IF EXISTS (SELECT 1 FROM Rooms WHERE RoomNo = @RoomNo AND Id != @Id)"
- If another room has the same RoomNo.

"        BEGIN"
- Begin IF.

"            SELECT 'Room number already exists' AS Message, 0 AS Success;"
- Return error.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Update room"
- Comment.

"        UPDATE Rooms"
- Update statement.

"        SET RoomNo = @RoomNo,"
- Set RoomNo.

"            Capacity = @Capacity,"
- Set capacity.

"            Status = @Status"
- Set status.

"        WHERE Id = @Id;"
- Limit update to the room id.

"        SELECT 'Room updated successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_DeleteRoom

"CREATE PROCEDURE sp_DeleteRoom"
- Declares `sp_DeleteRoom`.

"    @Id INT"
- Room Id to delete.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        -- Check if room exists"
- Comment.

"        IF NOT EXISTS (SELECT 1 FROM Rooms WHERE Id = @Id)"
- If room not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Room not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Check if room is assigned to any students using JOIN"
- Comment: ensure room not currently assigned.

"        IF EXISTS ("
- Begin EXISTS subquery.

"            SELECT 1 "
- Select literal 1.

"            FROM Rooms r"
- From Rooms aliased r.

"            INNER JOIN Students s ON s.AssignedRoom = r.RoomNo"
- Join students where AssignedRoom equals room's RoomNo.

"            WHERE r.Id = @Id"
- Filter to the room Id to be deleted.

"        )"
- End EXISTS.

"        BEGIN"
- Begin IF block.

"            SELECT 'Cannot delete room that is assigned to students' AS Message, 0 AS Success;"
- Return message indicating deletion is blocked.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Delete room"
- Comment.

"        DELETE FROM Rooms WHERE Id = @Id;"
- Delete the row.

"        SELECT 'Room deleted successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error message.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_GetAllStaff

"CREATE PROCEDURE sp_GetAllStaff"
- Declares procedure.

"AS"
- Begin body.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    SELECT Id, Name, Role, Contact"
- Select staff columns.

"    FROM Staff"
- From `Staff` table.

"    ORDER BY Id;"
- Order by Id.

"END;"
- End procedure.

---

## sp_AddStaff

"CREATE PROCEDURE sp_AddStaff"
- Declares `sp_AddStaff`.

"    @Name VARCHAR(100),"
- Staff name.

"    @Role VARCHAR(50),"
- Role.

"    @Contact VARCHAR(20),"
- Contact (unique).

"    @NewStaffId INT OUTPUT"
- Output: new staff id.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        IF EXISTS (SELECT 1 FROM Staff WHERE Contact = @Contact)"
- If contact already exists.

"        BEGIN"
- Begin IF.

"            SET @NewStaffId = -1;"
- Indicate failure in output.

"            SELECT 'Contact number already exists' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        INSERT INTO Staff (Name, Role, Contact)"
- Insert staff row.

"        VALUES (@Name, @Role, @Contact);"
- Values from parameters.

"        SET @NewStaffId = SCOPE_IDENTITY();"
- Capture new id.

"        SELECT 'Staff added successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SET @NewStaffId = -1;"
- On error set output -1.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_UpdateStaff

"CREATE PROCEDURE sp_UpdateStaff"
- Declares `sp_UpdateStaff`.

"    @Id INT,"
- Staff id to update.

"    @Name VARCHAR(100),"
- New name.

"    @Role VARCHAR(50),"
- New role.

"    @Contact VARCHAR(20)"
- New contact.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        IF NOT EXISTS (SELECT 1 FROM Staff WHERE Id = @Id)"
- If staff not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Staff not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        IF EXISTS (SELECT 1 FROM Staff WHERE Contact = @Contact AND Id != @Id)"
- If another staff has the contact.

"        BEGIN"
- Begin IF.

"            SELECT 'Contact number already exists' AS Message, 0 AS Success;"
- Return conflict message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        UPDATE Staff"
- Perform update.

"        SET Name = @Name, Role = @Role, Contact = @Contact"
- Set columns.

"        WHERE Id = @Id;"
- Limit to id.

"        SELECT 'Staff updated successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_DeleteStaff

"CREATE PROCEDURE sp_DeleteStaff"
- Declares `sp_DeleteStaff`.

"    @Id INT"
- Staff id to delete.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        IF NOT EXISTS (SELECT 1 FROM Staff WHERE Id = @Id)"
- If staff not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Staff not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        DELETE FROM Staff WHERE Id = @Id;"
- Delete staff row.

"        SELECT 'Staff deleted successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_GetAllFees

"CREATE PROCEDURE sp_GetAllFees"
- Declares procedure to return all fee records.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    SELECT Id, StudentId, StudentName, Amount, DueDate, IsPaid, PaidDate"
- Select fee columns.

"    FROM Fees"
- From `Fees`.

"    ORDER BY Id;"
- Order by Id.

"END;"
- End procedure.

---

## sp_AddFee

"CREATE PROCEDURE sp_AddFee"
- Declares `sp_AddFee`.

"    @StudentId INT,"
- Student id the fee belongs to.

"    @StudentName VARCHAR(100),"
- Student name (denormalized).

"    @Amount DECIMAL(10,2),"
- Fee amount.

"    @DueDate DATE,"
- Due date.

"    @IsPaid BIT,"
- Paid flag (0/1).

"    @NewFeeId INT OUTPUT"
- Output parameter for new fee id.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Try block.

"        INSERT INTO Fees (StudentId, StudentName, Amount, DueDate, IsPaid, PaidDate)"
- Insert into Fees, with PaidDate set conditionally.

"        VALUES (@StudentId, @StudentName, @Amount, @DueDate, @IsPaid, CASE WHEN @IsPaid = 1 THEN GETDATE() ELSE NULL END);"
- If `@IsPaid` = 1 then set `PaidDate` to now, else NULL.

"        SET @NewFeeId = SCOPE_IDENTITY();"
- Capture new identity.

"        SELECT 'Fee record added successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SET @NewFeeId = -1;"
- On error set output to -1.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_UpdateFee

"CREATE PROCEDURE sp_UpdateFee"
- Declares `sp_UpdateFee`.

"    @Id INT,"
- Fee record id.

"    @StudentId INT,"
- Student id.

"    @StudentName VARCHAR(100),"
- Student name.

"    @Amount DECIMAL(10,2),"
- Amount.

"    @DueDate DATE,"
- Due date.

"    @IsPaid BIT"
- Paid flag.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        IF NOT EXISTS (SELECT 1 FROM Fees WHERE Id = @Id)"
- If fee record not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Fee record not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        UPDATE Fees"
- Update fees.

"        SET StudentId = @StudentId,"
- Set fields.

"            StudentName = @StudentName,"
- Set StudentName.

"            Amount = @Amount,"
- Set Amount.

"            DueDate = @DueDate,"
- Set DueDate.

"            IsPaid = @IsPaid,"
- Set IsPaid.

"            PaidDate = CASE WHEN @IsPaid = 1 AND PaidDate IS NULL THEN GETDATE() ELSE PaidDate END"
- If marking paid and PaidDate is null, set PaidDate to now; otherwise keep existing PaidDate.

"        WHERE Id = @Id;"
- Limit update.

"        SELECT 'Fee record updated successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_DeleteFee

"CREATE PROCEDURE sp_DeleteFee"
- Declares `sp_DeleteFee`.

"    @Id INT"
- Fee id to delete.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        IF NOT EXISTS (SELECT 1 FROM Fees WHERE Id = @Id)"
- If not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Fee record not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        DELETE FROM Fees WHERE Id = @Id;"
- Delete record.

"        SELECT 'Fee record deleted successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_RecordPayment

"CREATE PROCEDURE sp_RecordPayment"
- Declares procedure to mark a fee as paid.

"    @Id INT"
- Fee id to mark paid.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        IF NOT EXISTS (SELECT 1 FROM Fees WHERE Id = @Id)"
- If fee record not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Fee record not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        UPDATE Fees"
- Update Fees table.

"        SET IsPaid = 1, PaidDate = GETDATE()"
- Mark as paid and set PaidDate to current datetime.

"        WHERE Id = @Id;"
- Limit update.

"        SELECT 'Payment recorded successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_GetAllVisitors

"CREATE PROCEDURE sp_GetAllVisitors"
- Declares procedure.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    SELECT Id, StudentId, StudentName, VisitorName, Relation, VisitDate, CheckInTime, CheckOutTime, Contact"
- Select visitor fields.

"    FROM Visitors"
- From `Visitors` table.

"    ORDER BY VisitDate DESC, CheckInTime DESC;"
- Order newest visits first.

"END;"
- End procedure.

---

## sp_AddVisitor

"CREATE PROCEDURE sp_AddVisitor"
- Declares `sp_AddVisitor`.

"    @StudentId INT,"
- Student id.

"    @StudentName VARCHAR(100),"
- Student name.

"    @VisitorName VARCHAR(100),"
- Visitor name.

"    @Relation VARCHAR(50),"
- Relation to student.

"    @VisitDate DATE,"
- Visit date.

"    @CheckInTime DATETIME,"
- Check-in time.

"    @CheckOutTime DATETIME = NULL,"
- Optional check-out time (default NULL).

"    @Contact VARCHAR(20),"
- Visitor contact.

"    @NewVisitorId INT OUTPUT"
- Output visitor id.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        INSERT INTO Visitors (StudentId, StudentName, VisitorName, Relation, VisitDate, CheckInTime, CheckOutTime, Contact)"
- Insert visitor row.

"        VALUES (@StudentId, @StudentName, @VisitorName, @Relation, @VisitDate, @CheckInTime, @CheckOutTime, @Contact);"
- Values from parameters.

"        SET @NewVisitorId = SCOPE_IDENTITY();"
- Capture new id.

"        SELECT 'Visitor record added successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SET @NewVisitorId = -1;"
- On error set output -1.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_UpdateVisitor

"CREATE PROCEDURE sp_UpdateVisitor"
- Declares `sp_UpdateVisitor`.

"    @Id INT,"
- Visitor record id.

"    @StudentId INT,"
- Student id.

"    @StudentName VARCHAR(100),"
- Student name.

"    @VisitorName VARCHAR(100),"
- Visitor name.

"    @Relation VARCHAR(50),"
- Relation.

"    @VisitDate DATE,"
- Visit date.

"    @CheckInTime DATETIME,"
- Check-in.

"    @CheckOutTime DATETIME = NULL,"
- Check-out optional.

"    @Contact VARCHAR(20)"
- Contact.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        IF NOT EXISTS (SELECT 1 FROM Visitors WHERE Id = @Id)"
- If not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Visitor record not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        UPDATE Visitors"
- Update visitor row.

"        SET StudentId = @StudentId,"
- Set StudentId.

"            StudentName = @StudentName,"
- Set StudentName.

"            VisitorName = @VisitorName,"
- Set VisitorName.

"            Relation = @Relation,"
- Set Relation.

"            VisitDate = @VisitDate,"
- Set VisitDate.

"            CheckInTime = @CheckInTime,"
- Set CheckInTime.

"            CheckOutTime = @CheckOutTime,"
- Set CheckOutTime.

"            Contact = @Contact"
- Set Contact.

"        WHERE Id = @Id;"
- Limit update.

"        SELECT 'Visitor record updated successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_DeleteVisitor

"CREATE PROCEDURE sp_DeleteVisitor"
- Declares `sp_DeleteVisitor`.

"    @Id INT"
- Visitor id to delete.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        IF NOT EXISTS (SELECT 1 FROM Visitors WHERE Id = @Id)"
- If not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Visitor record not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        DELETE FROM Visitors WHERE Id = @Id;"
- Delete record.

"        SELECT 'Visitor record deleted successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_CheckOutVisitor

"CREATE PROCEDURE sp_CheckOutVisitor"
- Declares `sp_CheckOutVisitor`.

"    @Id INT"
- Visitor id to check out.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        IF NOT EXISTS (SELECT 1 FROM Visitors WHERE Id = @Id)"
- If visitor record doesn't exist.

"        BEGIN"
- Begin IF.

"            SELECT 'Visitor record not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        UPDATE Visitors"
- Update the visitor record.

"        SET CheckOutTime = GETDATE()"
- Set CheckOutTime to current timestamp.

"        WHERE Id = @Id;"
- Limit update.

"        SELECT 'Visitor checked out successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error message.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## Complaint Management Procedures (drop + recreate)

The script drops any existing complaint procedures (using `OBJECT_ID(..., 'P')`) and then recreates them. Dropping ensures clean re-definition.

Example lines:

"IF OBJECT_ID('sp_DeleteComplaint', 'P') IS NOT NULL"
- Checks if procedure `sp_DeleteComplaint` exists.

"    DROP PROCEDURE sp_DeleteComplaint;"
- Drops it if present.

"GO"
- Batch separator for the client (ensures immediate execution of the previous batch).

(Repeated for `sp_UpdateComplaint`, `sp_AddComplaint`, `sp_GetAllComplaints`.)

---

## sp_GetAllComplaints

"CREATE PROCEDURE sp_GetAllComplaints"
- Declares `sp_GetAllComplaints`.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    SELECT "
- Select complaint columns with a join.

"        c.Id,"
- Complaint id.

"        c.StudentId,"
- Student id.

"        s.Name AS StudentName,"
- Student name sourced from Students.

"        c.Description,"
- Complaint description.

"        c.Status,"
- Complaint status.

"        c.DateSubmitted"
- Date of submission.

"    FROM Complaints c"
- From Complaints aliased c.

"    INNER JOIN Students s ON c.StudentId = s.Id"
- Join to Students to resolve student name.

"    ORDER BY c.DateSubmitted DESC;"
- Order newest first.

"END;"
- End procedure.

---

## sp_AddComplaint

"CREATE PROCEDURE sp_AddComplaint"
- Declares `sp_AddComplaint`.

"    @StudentId INT,"
- Student id.

"    @Description NVARCHAR(500),"
- Complaint description (Unicode allowed).

"    @Status NVARCHAR(50),"
- Complaint status.

"    @DateSubmitted DATETIME"
- Submission timestamp.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        -- Validate student exists"
- Ensure referenced student exists.

"        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)"
- Check students table for the id.

"        BEGIN"
- Begin IF.

"            SELECT 'Student not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        IF LTRIM(RTRIM(@Description)) = ''"
- Trim and check description is not empty.

"        BEGIN"
- Begin IF.

"            SELECT 'Description is required' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Insert complaint"
- Insert the complaint row and populate StudentName from Students.

"        INSERT INTO Complaints (StudentId, StudentName, Description, Status, DateSubmitted)"
- Insert statement.

"        SELECT @StudentId, Name, @Description, @Status, @DateSubmitted"
- Uses a SELECT-from-Students to fetch the student Name.

"        FROM Students WHERE Id = @StudentId;"
- Ensures StudentName matches the current Students table entry.

"        SELECT 'Complaint added successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error message.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_UpdateComplaint

"CREATE PROCEDURE sp_UpdateComplaint"
- Declares `sp_UpdateComplaint`.

"    @Id INT,"
- Complaint id.

"    @StudentId INT,"
- Student id.

"    @Description NVARCHAR(500),"
- Description.

"    @Status NVARCHAR(50),"
- Status.

"    @DateSubmitted DATETIME"
- Date submitted.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        -- Check if complaint exists"
- Ensure complaint exists.

"        IF NOT EXISTS (SELECT 1 FROM Complaints WHERE Id = @Id)"
- If not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Complaint not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Validate student exists"
- Ensure provided student exists.

"        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)"
- If student not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Student not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        IF LTRIM(RTRIM(@Description)) = ''"
- Ensure description non-empty.

"        BEGIN"
- Begin IF.

"            SELECT 'Description is required' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Update complaint"
- Update operation follows.

"        UPDATE Complaints"
- Update Complaints table.

"        SET StudentId = @StudentId,"
- Set StudentId.

"            StudentName = (SELECT Name FROM Students WHERE Id = @StudentId),"
- Keep denormalized StudentName in sync by selecting from Students.

"            Description = @Description,"
- Set Description.

"            Status = @Status,"
- Set Status.

"            DateSubmitted = @DateSubmitted"
- Set DateSubmitted.

"        WHERE Id = @Id;"
- Limit update.

"        SELECT 'Complaint updated successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## sp_DeleteComplaint

"CREATE PROCEDURE sp_DeleteComplaint"
- Declares `sp_DeleteComplaint`.

"    @Id INT"
- Complaint id to delete.

"AS"
- Begin.

"BEGIN"
- Start block.

"    SET NOCOUNT ON;"
- Suppress row counts.

"    BEGIN TRY"
- Start TRY.

"        -- Check if complaint exists"
- Comment.

"        IF NOT EXISTS (SELECT 1 FROM Complaints WHERE Id = @Id)"
- If not found.

"        BEGIN"
- Begin IF.

"            SELECT 'Complaint not found' AS Message, 0 AS Success;"
- Return message.

"            RETURN;"
- Exit.

"        END"
- End IF.

"        -- Delete complaint"
- Comment.

"        DELETE FROM Complaints WHERE Id = @Id;"
- Delete row.

"        SELECT 'Complaint deleted successfully' AS Message, 1 AS Success;"
- Return success.

"    END TRY"
- End TRY.

"    BEGIN CATCH"
- Begin CATCH.

"        SELECT ERROR_MESSAGE() AS Message, 0 AS Success;"
- Return error.

"    END CATCH"
- End CATCH.

"END;"
- End procedure.

---

## Attendance Management Procedures

(Contains `sp_GetAllAttendance`, `sp_MarkAttendance`, `sp_UpdateAttendance`, `sp_DeleteAttendance`, `sp_MarkAllPresentToday` — each follows the same line-by-line pattern: declaration, parameters, validation checks, INSERT/UPDATE/DELETE logic, and TRY/CATCH error handling.)

### sp_GetAllAttendance — key lines
- `CREATE PROCEDURE sp_GetAllAttendance` — declares the procedure.
- `SELECT a.Id, a.StudentId, s.Name AS StudentName, a.RoomNumber, a.[Date], a.Status FROM Attendance a INNER JOIN Students s ON a.StudentId = s.Id ORDER BY a.[Date] DESC, a.StudentId;` — returns attendance rows joined with student names, ordered by date desc.

### sp_MarkAttendance — key lines
- Validates student exists, checks for existing attendance on the same date, then inserts:
```
INSERT INTO Attendance (StudentId, StudentName, RoomNumber, [Date], Status)
SELECT @StudentId, s.Name, s.AssignedRoom, @Date, @Status
FROM Students s WHERE s.Id = @StudentId;
```
- Returns success message.

### sp_UpdateAttendance — key lines
- Validates attendance record and student, then updates attendee fields including selecting `Name` and `AssignedRoom` from `Students` to keep denormalized fields consistent.

### sp_DeleteAttendance — key lines
- Validates existence then `DELETE FROM Attendance WHERE Id = @Id;`.

### sp_MarkAllPresentToday — key lines
- Calculates `@Today = CAST(GETDATE() AS DATE)` and inserts a `Present` row for every student who does not already have an attendance record for today. Returns the number of rows inserted via `@@ROWCOUNT`.

---

## Hostel Management Procedures (sp_GetAllHostels, sp_AddHostel, sp_UpdateHostel, sp_DeleteHostel)

All follow the same pattern: declaration, input parameters for the entity, validation checks (existence/uniqueness), INSERT/UPDATE/DELETE statements, and TRY/CATCH returning friendly messages and a Success flag.

Key examples:

- `sp_AddHostel` checks `IF EXISTS (SELECT 1 FROM Hostels WHERE Name = @Name)` to avoid duplicate hostel names, then `INSERT INTO Hostels (Name, Location, Warden) VALUES (@Name, @Location, @Warden);`.

- `sp_UpdateHostel` validates the target row exists and that the new `Name` isn't already used by another hostel before performing an `UPDATE`.

- `sp_DeleteHostel` validates existence and then `DELETE FROM Hostels WHERE Id = @Id;`.

---

## Notes & Recommendations

- Password Handling: `sp_ValidateLogin` compares plaintext passwords. For production, store hashed passwords (e.g., using bcrypt/argon2) and compare hashes.
- Transaction Safety: Procedures that use `BEGIN TRANSACTION` include TRY/CATCH and rollbacks — this is good practice. Ensure RAISERROR severities propagate as intended.
- Referential Integrity: The script deletes dependent child rows explicitly (e.g., in `sp_DeleteStudent`). If you prefer declarative referential integrity, consider adding `ON DELETE CASCADE` foreign keys where appropriate.
- Denormalized Columns: Several tables (Fees, Attendance, Complaints) store `StudentName` redundantly. The procedures keep them in sync, but be mindful of update paths that might leave them inconsistent.

---

## Where this file was saved
`e:\CODES\PROJECTS\HostelManagementSystem\HostelManagementQuery_StoredProcedures_Explanation.md`

If you'd like, I can:
- Add the remaining line-by-line explanations for the table definitions and data inserts.
- Produce a shorter summary document instead.
- Convert recommendations into TODO tasks or patch the SQL (e.g., add password hashing support).

