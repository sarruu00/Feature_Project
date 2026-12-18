namespace PaymentFileProcessor;

public sealed class PaymentRecord
{
    public string PaymentId { get; set; } = "";
    public string AccountNumber { get; set; } = "";
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "";
    public string Beneficiary { get; set; } = "";
    public string PaymentDate { get; set; } = "";
    public string Status { get; set; } = "RECEIVED";
}

public sealed class PaymentValidationException : Exception
{
    public string PaymentId { get; }
    public string FieldName { get; }

    public PaymentValidationException(string paymentId, string fieldName, string message)
        : base(message)
    {
        PaymentId = paymentId;
        FieldName = fieldName;
    }
}
