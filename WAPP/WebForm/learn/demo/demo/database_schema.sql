-- ====================================================================
-- DEMO PROJECT - UNIFIED DATABASE SCHEMA
-- Database: demo_project
-- Description: Complete CRUD operations for ASP.NET WebForms application
-- ====================================================================

-- Create Database (if not exists)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'demo_project')
BEGIN
    CREATE DATABASE demo_project;
END
GO

USE demo_project;
GO

-- ====================================================================
-- 1. USERS TABLE - Main user authentication and management
-- ====================================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UsersR' AND xtype='U')
BEGIN
    CREATE TABLE UsersR (
        UserID int IDENTITY(1,1) PRIMARY KEY,
        Username nvarchar(50) NOT NULL UNIQUE,
        Password nvarchar(255) NOT NULL,
        Email nvarchar(100) NOT NULL UNIQUE,
        Role nvarchar(20) NOT NULL CHECK (Role IN ('Admin', 'Teacher', 'HR', 'Member', 'User')),
        CreatedDate datetime NOT NULL DEFAULT GETDATE(),
        UpdatedDate datetime NULL,
        IsActive bit NOT NULL DEFAULT 1,
        INDEX IX_UsersR_Username (Username),
        INDEX IX_UsersR_Email (Email),
        INDEX IX_UsersR_Role (Role)
    );
END
GO

-- ====================================================================
-- 2. CALCULATION RESULTS TABLE - For WebForm2/WebForm3 calculators
-- ====================================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CalculationResults' AND xtype='U')
BEGIN
    CREATE TABLE CalculationResults (
        ResultID int IDENTITY(1,1) PRIMARY KEY,
        UserID int NULL,
        FirstNumber decimal(18,4) NOT NULL,
        SecondNumber decimal(18,4) NOT NULL,
        Result decimal(18,4) NOT NULL,
        Operation nvarchar(10) NOT NULL DEFAULT 'Addition',
        CalculatedDate datetime NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (UserID) REFERENCES UsersR(UserID) ON DELETE SET NULL
    );
END
GO

-- ====================================================================
-- 3. FORM SUBMISSIONS TABLE - For form.aspx data
-- ====================================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='FormSubmissions' AND xtype='U')
BEGIN
    CREATE TABLE FormSubmissions (
        SubmissionID int IDENTITY(1,1) PRIMARY KEY,
        UserID int NULL,
        FirstNumber nvarchar(100) NULL,
        LastName nvarchar(100) NULL,
        SubmittedDate datetime NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (UserID) REFERENCES UsersR(UserID) ON DELETE SET NULL
    );
END
GO

-- ====================================================================
-- 4. CLASSES TABLE - For teacher management
-- ====================================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Classes' AND xtype='U')
BEGIN
    CREATE TABLE Classes (
        ClassID int IDENTITY(1,1) PRIMARY KEY,
        ClassName nvarchar(100) NOT NULL,
        TeacherID int NOT NULL,
        Schedule nvarchar(200) NULL,
        Description nvarchar(500) NULL,
        CreatedDate datetime NOT NULL DEFAULT GETDATE(),
        IsActive bit NOT NULL DEFAULT 1,
        FOREIGN KEY (TeacherID) REFERENCES UsersR(UserID) ON DELETE CASCADE
    );
END
GO

-- ====================================================================
-- 5. STUDENT CLASSES TABLE - Many-to-many relationship
-- ====================================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='StudentClasses' AND xtype='U')
BEGIN
    CREATE TABLE StudentClasses (
        StudentClassID int IDENTITY(1,1) PRIMARY KEY,
        ClassID int NOT NULL,
        StudentID int NOT NULL,
        EnrollmentDate datetime NOT NULL DEFAULT GETDATE(),
        IsActive bit NOT NULL DEFAULT 1,
        FOREIGN KEY (ClassID) REFERENCES Classes(ClassID) ON DELETE CASCADE,
        FOREIGN KEY (StudentID) REFERENCES UsersR(UserID) ON DELETE CASCADE,
        UNIQUE(ClassID, StudentID)
    );
END
GO

-- ====================================================================
-- 6. ANNOUNCEMENTS TABLE - For teacher announcements
-- ====================================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Announcements' AND xtype='U')
BEGIN
    CREATE TABLE Announcements (
        AnnouncementID int IDENTITY(1,1) PRIMARY KEY,
        Title nvarchar(200) NOT NULL,
        Content nvarchar(MAX) NOT NULL,
        TeacherID int NOT NULL,
        ClassID int NULL,
        PostedDate datetime NOT NULL DEFAULT GETDATE(),
        IsActive bit NOT NULL DEFAULT 1,
        FOREIGN KEY (TeacherID) REFERENCES UsersR(UserID) ON DELETE CASCADE,
        FOREIGN KEY (ClassID) REFERENCES Classes(ClassID) ON DELETE SET NULL
    );
END
GO

-- ====================================================================
-- 7. AUDIT LOG TABLE - Track all CRUD operations
-- ====================================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AuditLog' AND xtype='U')
BEGIN
    CREATE TABLE AuditLog (
        LogID int IDENTITY(1,1) PRIMARY KEY,
        TableName nvarchar(50) NOT NULL,
        Operation nvarchar(10) NOT NULL CHECK (Operation IN ('INSERT', 'UPDATE', 'DELETE')),
        RecordID int NOT NULL,
        UserID int NULL,
        OldValues nvarchar(MAX) NULL,
        NewValues nvarchar(MAX) NULL,
        Timestamp datetime NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (UserID) REFERENCES UsersR(UserID) ON DELETE SET NULL
    );
END
GO

-- ====================================================================
-- INSERT SAMPLE DATA
-- ====================================================================

-- Sample Admin User (Password: Admin123!)
IF NOT EXISTS (SELECT * FROM UsersR WHERE Username = 'admin')
BEGIN
    INSERT INTO UsersR (Username, Password, Email, Role)
    VALUES ('admin', 'QWRtaW4xMjMh', 'admin@demo.com', 'Admin');
END
GO

-- Sample Teacher User (Password: Teacher123!)
IF NOT EXISTS (SELECT * FROM UsersR WHERE Username = 'teacher')
BEGIN
    INSERT INTO UsersR (Username, Password, Email, Role)
    VALUES ('teacher', 'VGVhY2hlcjEyMyE=', 'teacher@demo.com', 'Teacher');
END
GO

-- Sample Regular User (Password: User123!)
IF NOT EXISTS (SELECT * FROM UsersR WHERE Username = 'user')
BEGIN
    INSERT INTO UsersR (Username, Password, Email, Role)
    VALUES ('user', 'VXNlcjEyMyE=', 'user@demo.com', 'User');
END
GO

-- Sample Classes
IF NOT EXISTS (SELECT * FROM Classes WHERE ClassName = 'Mathematics 101')
BEGIN
    DECLARE @TeacherID int = (SELECT UserID FROM UsersR WHERE Username = 'teacher');
    INSERT INTO Classes (ClassName, TeacherID, Schedule, Description)
    VALUES 
    ('Mathematics 101', @TeacherID, 'Mon/Wed/Fri 9:00-10:00 AM', 'Basic Mathematics Course'),
    ('Advanced Calculus', @TeacherID, 'Tue/Thu 2:00-3:30 PM', 'Advanced Mathematics Course');
END
GO

-- Sample Announcements
IF NOT EXISTS (SELECT * FROM Announcements WHERE Title = 'Welcome to the Course')
BEGIN
    DECLARE @TeacherID int = (SELECT UserID FROM UsersR WHERE Username = 'teacher');
    DECLARE @ClassID int = (SELECT ClassID FROM Classes WHERE ClassName = 'Mathematics 101');
    
    INSERT INTO Announcements (Title, Content, TeacherID, ClassID)
    VALUES 
    ('Welcome to the Course', 'Welcome to Mathematics 101! Please review the syllabus and prepare for our first lesson.', @TeacherID, @ClassID),
    ('Assignment Due', 'Don''t forget that Assignment 1 is due next Friday.', @TeacherID, @ClassID);
END
GO

-- ====================================================================
-- STORED PROCEDURES FOR COMMON CRUD OPERATIONS
-- ====================================================================

-- User Management Procedures
IF EXISTS (SELECT * FROM sysobjects WHERE name='sp_GetAllUsers' AND type='P')
    DROP PROCEDURE sp_GetAllUsers;
GO

CREATE PROCEDURE sp_GetAllUsers
AS
BEGIN
    SELECT UserID, Username, Email, Role, CreatedDate, IsActive
    FROM UsersR
    WHERE IsActive = 1
    ORDER BY CreatedDate DESC;
END
GO

IF EXISTS (SELECT * FROM sysobjects WHERE name='sp_GetUserByID' AND type='P')
    DROP PROCEDURE sp_GetUserByID;
GO

CREATE PROCEDURE sp_GetUserByID
    @UserID int
AS
BEGIN
    SELECT UserID, Username, Email, Role, CreatedDate, UpdatedDate, IsActive
    FROM UsersR
    WHERE UserID = @UserID;
END
GO

IF EXISTS (SELECT * FROM sysobjects WHERE name='sp_UpdateUser' AND type='P')
    DROP PROCEDURE sp_UpdateUser;
GO

CREATE PROCEDURE sp_UpdateUser
    @UserID int,
    @Username nvarchar(50),
    @Email nvarchar(100),
    @Role nvarchar(20)
AS
BEGIN
    UPDATE UsersR
    SET Username = @Username,
        Email = @Email,
        Role = @Role,
        UpdatedDate = GETDATE()
    WHERE UserID = @UserID;
END
GO

-- ====================================================================
-- VIEWS FOR COMMON QUERIES
-- ====================================================================

-- View for Teacher Dashboard
IF EXISTS (SELECT * FROM sysobjects WHERE name='vw_TeacherDashboard' AND type='V')
    DROP VIEW vw_TeacherDashboard;
GO

CREATE VIEW vw_TeacherDashboard
AS
SELECT 
    c.ClassID,
    c.ClassName,
    c.Schedule,
    u.Username as TeacherName,
    COUNT(sc.StudentID) as StudentCount,
    c.CreatedDate
FROM Classes c
INNER JOIN UsersR u ON c.TeacherID = u.UserID
LEFT JOIN StudentClasses sc ON c.ClassID = sc.ClassID AND sc.IsActive = 1
WHERE c.IsActive = 1
GROUP BY c.ClassID, c.ClassName, c.Schedule, u.Username, c.CreatedDate;
GO

-- ====================================================================
-- SUCCESS MESSAGE
-- ====================================================================
PRINT 'Database schema created successfully!';
PRINT 'Database: demo_project';
PRINT 'Tables created: UsersR, CalculationResults, FormSubmissions, Classes, StudentClasses, Announcements, AuditLog';
PRINT 'Sample data inserted for testing';
PRINT 'Stored procedures and views created';
GO 