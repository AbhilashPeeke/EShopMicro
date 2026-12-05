IF DB_ID('OrdersDb') IS NULL CREATE DATABASE OrdersDb;
GO
USE OrdersDb;
GO
IF OBJECT_ID('dbo.Orders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        Id          INT IDENTITY(1,1) NOT NULL,
        ProductId   INT               NOT NULL,
        ProductName NVARCHAR(200)     NOT NULL,
        UnitPrice   DECIMAL(18,2)     NOT NULL,
        Quantity    INT               NOT NULL,
        TotalAmount DECIMAL(18,2)     NOT NULL,
        Status      NVARCHAR(20)      NOT NULL,
        CreatedAt   DATETIME2         NOT NULL CONSTRAINT DF_Orders_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_Orders PRIMARY KEY CLUSTERED (Id)
    );
    CREATE NONCLUSTERED INDEX IX_Orders_ProductId ON dbo.Orders (ProductId);
END
GO