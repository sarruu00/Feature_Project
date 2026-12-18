USE PaymentProcessingDemo;
GO

SELECT
    PaymentId,
    AccountNumber,
    Amount,
    Currency,
    Beneficiary,
    PaymentDate,
    Status,
    ErrorField,
    ErrorMessage,
    UpdatedAt
FROM dbo.Payments
ORDER BY PaymentId;
GO

-- Useful debugging query:
SELECT PaymentId, Status, ErrorField, ErrorMessage
FROM dbo.Payments
WHERE Status <> 'COMPLETED'
ORDER BY PaymentId;
GO
