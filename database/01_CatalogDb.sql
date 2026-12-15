IF DB_ID('CatalogDb') IS NULL CREATE DATABASE CatalogDb;
GO
USE CatalogDb;
GO
IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id        INT IDENTITY(1,1) NOT NULL,
        Name      NVARCHAR(200)     NOT NULL,
        Price     DECIMAL(18,2)     NOT NULL,
        Stock     INT               NOT NULL,
        CreatedAt DATETIME2         NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_Products PRIMARY KEY CLUSTERED (Id)
    );
END
IF OBJECT_ID('dbo.ProcessedMessages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProcessedMessages
    (
        MessageId   UNIQUEIDENTIFIER NOT NULL,
        ProcessedAt DATETIME2        NOT NULL CONSTRAINT DF_ProcessedMessages_At DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_ProcessedMessages PRIMARY KEY CLUSTERED (MessageId)
    );
END
GO