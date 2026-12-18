using System.Globalization;
using log4net;

namespace PaymentFileProcessor;

public sealed class PaymentFileParser
{
    private static readonly ILog Logger = LoggerHelper.GetLogger<PaymentFileParser>();

    public PaymentRecord Parse(string line, string fileName, int lineNumber)
    {
       

        ////////////////New Business requirement
        // Inspect the raw CSV line, file name and line number.
        Logger.Debug($"Parsing file={fileName}, line={lineNumber}");

        var parts = line.Split(',');

        if (parts.Length != 6)
        {
            Logger.Warn($"Invalid file format. file={fileName}, line={lineNumber}, fieldCount={parts.Length}");
            throw new PaymentValidationException(
                "UNKNOWN",
                "FILE_FORMAT",
                $"{fileName}, line {lineNumber}: expected 6 comma-separated fields but found {parts.Length}.");
        }

        var paymentId = parts[0].Trim();
        var accountNumber = parts[1].Trim();
        var amountText = parts[2].Trim();
        var currency = parts[3].Trim();
        var beneficiary = parts[4].Trim();
        var paymentDate = parts[5].Trim();

        // Do NOT log full account numbers in a real banking application.
        Logger.Debug($"Parsed paymentId={paymentId}, amountText={amountText}, currency={currency}, line={lineNumber}");

        // BREAKPOINT #2:
        if (string.IsNullOrWhiteSpace(paymentId))
            throw new PaymentValidationException("UNKNOWN", "PaymentId", "PaymentId is empty.");

        if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            throw new PaymentValidationException(paymentId, "Amount", $"Amount '{amountText}' is not a valid decimal.");

        if (amount <= 0)
            throw new PaymentValidationException(paymentId, "Amount", "Amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(accountNumber) || accountNumber.Length < 8)
            throw new PaymentValidationException(paymentId, "AccountNumber", "AccountNumber must contain at least 8 characters.");

        if (currency is not ("INR" or "USD" or "EUR"))
            throw new PaymentValidationException(paymentId, "Currency", $"Unsupported currency '{currency}'.");

        if (string.IsNullOrWhiteSpace(beneficiary))
            throw new PaymentValidationException(paymentId, "Beneficiary", "Beneficiary is empty.");

        if (!DateTime.TryParseExact(paymentDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out _))
            throw new PaymentValidationException(paymentId, "PaymentDate",
                $"PaymentDate '{paymentDate}' must use yyyy-MM-dd.");

        Logger.Debug($"Validation passed. paymentId={paymentId}");

        return new PaymentRecord
        {
            PaymentId = paymentId,
            AccountNumber = accountNumber,
            Amount = amount,
            Currency = currency,
            Beneficiary = beneficiary,
            PaymentDate = paymentDate
        };
    }
}
