---------------------------------------------------
-- CREATE DATABASE IF NOT EXISTS
---------------------------------------------------
IF DB_ID('LibraryDB') IS NULL
BEGIN
    CREATE DATABASE LibraryDB;
END
GO

-- Switch to LibraryDB
USE LibraryDB;
GO

---------------------------------------------------
-- CREATE Books TABLE (ONLY IF NOT EXISTS)
---------------------------------------------------
IF OBJECT_ID('Books', 'U') IS NULL
BEGIN
    CREATE TABLE Books
    (
        BookId INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Author NVARCHAR(200) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        TotalCopies INT NOT NULL,
        AvailableCopies INT NOT NULL,
        AddedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

---------------------------------------------------
-- CREATE Members TABLE (ONLY IF NOT EXISTS)
---------------------------------------------------
IF OBJECT_ID('Members', 'U') IS NULL
BEGIN
    CREATE TABLE Members
    (
        MemberId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(200) NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        Phone NVARCHAR(50),
        Address NVARCHAR(300),
        MembershipDate DATETIME NOT NULL DEFAULT GETDATE(),
        IsActive BIT NOT NULL DEFAULT 1,
        UserId NVARCHAR(450) NULL  -- Link to AspNetUsers.Id
    );
    
    -- Create index for faster lookups
    CREATE INDEX IX_Members_UserId ON Members(UserId);
    CREATE UNIQUE INDEX IX_Members_Email ON Members(Email);
END
GO

---------------------------------------------------
-- CREATE IssueRecords TABLE
---------------------------------------------------
IF OBJECT_ID('IssueRecords', 'U') IS NOT NULL
BEGIN
    DROP TABLE IssueRecords;
END
GO

CREATE TABLE IssueRecords
(
    IssueId INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT NOT NULL,
    MemberId INT NOT NULL,
    IssueDate DATETIME NOT NULL DEFAULT GETDATE(),
    DueDate DATETIME NOT NULL,
    ReturnDate DATETIME NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Issued',
    FineAmount DECIMAL(10,2) NOT NULL DEFAULT 0,

    CONSTRAINT FK_IssueRecords_Books 
        FOREIGN KEY (BookId) REFERENCES Books(BookId),

    CONSTRAINT FK_IssueRecords_Members 
        FOREIGN KEY (MemberId) REFERENCES Members(MemberId)
);
GO

---------------------------------------------------
-- INSERT SAMPLE DATA
---------------------------------------------------
-- Clear existing data
DELETE FROM IssueRecords;
DELETE FROM Books;
DELETE FROM Members;
DBCC CHECKIDENT ('Members', RESEED, 0);
DBCC CHECKIDENT ('Books', RESEED, 0);
DBCC CHECKIDENT ('IssueRecords', RESEED, 0);
GO

-- Insert Members (without UserId initially - will be linked on login)
INSERT INTO Members (FullName, Email, Phone, Address, IsActive, MembershipDate)
VALUES 
    ('Alice Johnson', 'alice.johnson@email.com', '123-456-7890', '123 Main St, City', 1, DATEADD(DAY, -30, GETDATE())),
    ('Bob Smith', 'bob.smith@email.com', '234-567-8901', '456 Oak Ave, Town', 1, DATEADD(DAY, -25, GETDATE())),
    ('Carol Williams', 'carol.williams@yahoo.com', '345-678-9012', '789 Pine Rd, Village', 1, DATEADD(DAY, -20, GETDATE())),
    ('David Brown', 'david.brown@email.com', '456-789-0123', '321 Elm St, City', 1, DATEADD(DAY, -15, GETDATE()));
GO

-- Insert Books
INSERT INTO Books (Title, Author, Category, TotalCopies, AvailableCopies)
VALUES 
    ('The Great Gatsby', 'F. Scott Fitzgerald', 'Classic', 5, 3),
    ('To Kill a Mockingbird', 'Harper Lee', 'Classic', 4, 2),
    ('1984', 'George Orwell', 'Dystopian', 6, 4),
    ('The Hobbit', 'J.R.R. Tolkien', 'Fantasy', 7, 5),
    ('Pride and Prejudice', 'Jane Austen', 'Romance', 4, 2),
    ('The Catcher in the Rye', 'J.D. Salinger', 'Fiction', 3, 1);
GO

-- Insert Issue Records
INSERT INTO IssueRecords (BookId, MemberId, IssueDate, DueDate, Status)
VALUES 
    (1, 1, DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, 7, DATEADD(DAY, -10, GETDATE())), 'Returned'),
    (2, 2, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, 7, DATEADD(DAY, -5, GETDATE())), 'Issued'),
    (3, 3, GETDATE(), DATEADD(DAY, 14, GETDATE()), 'Issued');
GO

---------------------------------------------------
-- VERIFY DATA
---------------------------------------------------
SELECT 'Members' AS TableName, COUNT(*) AS RowCount FROM Members
UNION ALL
SELECT 'Books', COUNT(*) FROM Books
UNION ALL
SELECT 'IssueRecords', COUNT(*) FROM IssueRecords;
GO

SELECT * FROM Members;
SELECT * FROM Books;
SELECT * FROM IssueRecords;
GO

---------------------------------------------------
-- CREATE HELPER STORED PROCEDURE TO LINK MEMBERS
---------------------------------------------------
IF OBJECT_ID('usp_LinkMemberToUser', 'P') IS NOT NULL
    DROP PROCEDURE usp_LinkMemberToUser;
GO

CREATE PROCEDURE usp_LinkMemberToUser
    @MemberEmail NVARCHAR(200),
    @UserId NVARCHAR(450)
AS
BEGIN
    UPDATE Members
    SET UserId = @UserId
    WHERE Email = @MemberEmail
        AND (UserId IS NULL OR UserId != @UserId);
    
    SELECT @@ROWCOUNT AS RowsUpdated;
END
GO
USE LibraryManagementSystem;
GO

-- 1. Ensure Carol has Member.Profile claim
IF NOT EXISTS (
    SELECT 1 FROM AspNetUserClaims 
    WHERE UserId = (SELECT Id FROM AspNetUsers WHERE Email = 'carol.williams@yahoo.com')
    AND ClaimType = 'Permission' AND ClaimValue = 'Member.Profile'
)
BEGIN
    INSERT INTO AspNetUserClaims (UserId, ClaimType, ClaimValue)
    SELECT Id, 'Permission', 'Member.Profile'
    FROM AspNetUsers 
    WHERE Email = 'carol.williams@yahoo.com';
END
GO

-- 2. Check all permissions
SELECT 
    u.Email,
    r.Name AS Role,
    c.ClaimType,
    c.ClaimValue
FROM AspNetUsers u
LEFT JOIN AspNetUserRoles ur ON u.Id = ur.UserId
LEFT JOIN AspNetRoles r ON ur.RoleId = r.Id
LEFT JOIN AspNetUserClaims c ON u.Id = c.UserId
WHERE u.Email = 'carol.williams@yahoo.com';
GO