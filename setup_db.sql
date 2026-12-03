IF DB_ID('CollegeData') IS NULL
BEGIN
    CREATE DATABASE [CollegeData];
END
GO

USE [CollegeData];
GO

IF OBJECT_ID('dbo.StudentData', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StudentData]
    (
        [rollno] INT NOT NULL PRIMARY KEY,
        [sname] NVARCHAR(100) NOT NULL,
        [fathername] NVARCHAR(100) NOT NULL,
        [mothername] NVARCHAR(100) NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[StudentData])
BEGIN
    INSERT INTO [dbo].[StudentData] ([rollno], [sname], [fathername], [mothername]) VALUES
    (1001, N'Aarav Sharma', N'Rajesh Sharma', N'Sunita Sharma'),
    (1002, N'Priya Verma', N'Anil Verma', N'Meena Verma'),
    (1003, N'Rohan Gupta', N'Suresh Gupta', N'Kavita Gupta');
END
GO
