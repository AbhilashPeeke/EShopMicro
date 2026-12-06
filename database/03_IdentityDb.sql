IF DB_ID('IdentityDb') IS NULL CREATE DATABASE IdentityDb;
GO
USE IdentityDb;
GO
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id           INT IDENTITY(1,1) NOT NULL,
        Email        NVARCHAR(256)     NOT NULL,
        PasswordHash NVARCHAR(200)     NOT NULL,
        Role         NVARCHAR(20)      NOT NULL CONSTRAINT DF_Users_Role DEFAULT ('User'),
        CreatedAt    DATETIME2         NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Users_Email UNIQUE (Email)
    );
END
GO