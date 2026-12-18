using log4net;

namespace PaymentFileProcessor;

public sealed class PaymentProcessor
{
    private static readonly ILog Logger = LoggerHelper.GetLogger<PaymentProcessor>();

    private readonly PaymentFileParser _parser;
    private readonly PaymentRepository _repository;

    public PaymentProcessor(PaymentFileParser parser, PaymentRepository repository)
    {
        _parser = parser;
        _repository = repository;
    }

    public async Task ProcessFileAsync(string filePath, string processedFolder, string failedFolder)
    {
        var fileName = Path.GetFileName(filePath);

        Logger.Info($"FILE START file={fileName}");

        var lines = await File.ReadAllLinesAsync(filePath);

        if (lines.Length <= 1)
        {
            Logger.Warn($"File contains no payment records. file={fileName}");
            return;
        }

        var failedCount = 0;
        var successCount = 0;

        for (var i = 1; i < lines.Length; i++)
        {
            var lineNumber = i + 1;
            var line = lines[i];

            if (string.IsNullOrWhiteSpace(line))
                continue;

            PaymentRecord? payment = null;

            try
            {
                // BREAKPOINT #3:
                // Inspect line, lineNumber and fileName.
                payment = _parser.Parse(line, fileName, lineNumber);

                // BREAKPOINT #4:
                // Inspect payment.PaymentId, Amount and Currency.
                var exists = await _repository.PaymentExistsAsync(payment.PaymentId);

                if (!exists)
                {
                    throw new PaymentValidationException(
                        payment.PaymentId,
                        "PaymentId",
                        "PaymentId does not exist in the pre-existing Payments table.");
                }

                await _repository.UpdateStatusAsync(
                    payment.PaymentId,
                    "COMPLETED",
                    null,
                    null);

                successCount++;
                Logger.Info($"PAYMENT COMPLETED paymentId={payment.PaymentId}, amount={payment.Amount}, currency={payment.Currency}");
                Console.WriteLine($"SUCCESS: {payment.PaymentId} | {payment.Amount} {payment.Currency} | COMPLETED");
            }
            catch (PaymentValidationException ex)
            {
                failedCount++;

                // BREAKPOINT #5:
                // Inspect ex.PaymentId, ex.FieldName and ex.Message.
                Logger.Error(
                    $"PAYMENT FAILED paymentId={ex.PaymentId}, field={ex.FieldName}, file={fileName}, line={lineNumber}, reason={ex.Message}");

                Console.WriteLine(
                    $"FAILED: PaymentId={ex.PaymentId}, Field={ex.FieldName}, Reason={ex.Message}");

                if (!string.IsNullOrWhiteSpace(ex.PaymentId) && ex.PaymentId != "UNKNOWN")
                {
                    await _repository.UpdateStatusAsync(
                        ex.PaymentId,
                        "FAILED",
                        ex.FieldName,
                        ex.Message);
                }
            }
            catch (Exception ex)
            {
                // BREAKPOINT #6:
                // Unexpected technical errors such as DB connectivity problems.
                Logger.Error(
                    $"UNEXPECTED SYSTEM ERROR file={fileName}, line={lineNumber}, paymentId={payment?.PaymentId ?? "UNKNOWN"}",
                    ex);

                Console.WriteLine($"UNEXPECTED ERROR: {ex.Message}");

                if (payment is not null)
                {
                    await _repository.UpdateStatusAsync(
                        payment.PaymentId,
                        "FAILED",
                        "SYSTEM",
                        ex.Message);
                }
            }
        }

        Directory.CreateDirectory(processedFolder);
        Directory.CreateDirectory(failedFolder);

        var destinationFolder = failedCount == 0 ? processedFolder : failedFolder;
        var destinationPath = Path.Combine(destinationFolder, fileName);

        if (File.Exists(destinationPath))
            File.Delete(destinationPath);

        File.Move(filePath, destinationPath);

        Logger.Info(
            $"FILE END file={fileName}, successCount={successCount}, failedCount={failedCount}, destination={destinationFolder}");

        Console.WriteLine(
            $"FILE RESULT: {(failedCount == 0 ? "PROCESSED" : "FAILED")} -> {destinationPath}");
    }
}
