-- ============================================
-- Library Management System - Database Script
-- DB First Approach
-- ============================================

CREATE DATABASE LibraryDB;
GO

USE LibraryDB;
GO

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin','Student'))
);
GO

CREATE TABLE Books (
    BookID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(150) NOT NULL,
    CoverImage NVARCHAR(255) NULL
);
GO

CREATE TABLE BorrowRecords (
    RecordID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    BookID INT NOT NULL FOREIGN KEY REFERENCES Books(BookID),
    BorrowDate DATETIME NOT NULL DEFAULT GETDATE(),
    ReturnDate DATETIME NULL
);
GO

-- Seed data
INSERT INTO Users (Name, Email, Password, Role) VALUES
('Admin User', 'admin@library.com', 'admin123', 'Admin'),
('Ali Khan', 'ali@student.com', 'student123', 'Student'),
('Sara Ahmed', 'sara@student.com', 'student123', 'Student');
GO

INSERT INTO Books (Title, Author, CoverImage) VALUES
('Clean Code', 'Robert C. Martin', NULL),
('Design Patterns', 'Erich Gamma', NULL),
('The Pragmatic Programmer', 'Andrew Hunt', NULL);
GO

INSERT INTO BorrowRecords (UserID, BookID, BorrowDate, ReturnDate) VALUES
(2, 1, '2026-05-01', '2026-05-10'),
(2, 2, '2026-06-01', NULL),
(3, 1, '2026-06-10', NULL);
GO
