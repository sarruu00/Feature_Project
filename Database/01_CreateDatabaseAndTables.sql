IF DB_ID('PaymentProcessingDemo') IS NULL
BEGIN
    CREATE DATABASE PaymentProcessingDemo;
END
GO

USE PaymentProcessingDemo;
GO

IF OBJECT_ID('dbo.Payments', 'U') IS NOT NULL
    DROP TABLE dbo.Payments;
GO

CREATE TABLE dbo.Payments
(
    PaymentId      VARCHAR(30)  NOT NULL PRIMARY KEY,
    AccountNumber  VARCHAR(30)  NOT NULL,
    Amount         DECIMAL(18,2) NOT NULL,
    Currency       VARCHAR(3)   NOT NULL,
    Beneficiary    VARCHAR(100) NOT NULL,
    PaymentDate    DATE         NOT NULL,
    Status         VARCHAR(20)  NOT NULL DEFAULT 'RECEIVED',
    ErrorField     VARCHAR(50)  NULL,
    ErrorMessage   VARCHAR(500) NULL,
    UpdatedAt      DATETIME2    NULL
);
GO

-- Pre-existing records. The application will find these IDs in the DB.
INSERT INTO dbo.Payments
(PaymentId, AccountNumber, Amount, Currency, Beneficiary, PaymentDate, Status)
VALUES
('PAY10001','1234567890',12500.50,'INR','ABC SUPPLIERS','2026-08-19','RECEIVED'),
('PAY10002','9876543210',2500.00,'INR','XYZ SERVICES','2026-08-19','RECEIVED'),
('PAY10003','1122334455',750.75,'USD','GLOBAL TRADER','2026-08-19','RECEIVED'),
('PAY10004','5566778899',45000.00,'INR','CITY LOGISTICS','2026-08-19','RECEIVED'),
('PAY10005','9988776655',99.99,'EUR','EURO PARTNER','2026-08-19','RECEIVED'),
('PAY10006','4444333322',1200.00,'INR','VALIDATION TEST','2026-08-19','RECEIVED');
GO

SELECT * FROM dbo.Payments ORDER BY PaymentId;
GO
