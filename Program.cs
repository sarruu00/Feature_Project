using System.Text.Json;
using log4net;
using log4net.Config;

namespace PaymentFileProcessor;

internal class Program
{
    private static readonly ILog Logger = LoggerHelper.GetLogger<Program>();

    private static async Task Main()
    {
        var logRepository = LogManager.GetRepository(typeof(Program).Assembly);
        XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));

        Logger.Info("=== Banking Payment File Processor STARTED ===");

        try
        {
            var baseDirectory = AppContext.BaseDirectory;
            var configPath = Path.Combine(baseDirectory, "appsettings.json");

            var config = JsonSerializer.Deserialize<Dictionary<string, string>>(
                await File.ReadAllTextAsync(configPath))
                ?? throw new InvalidOperationException("Could not load appsettings.json.");

            var connectionString = config["ConnectionString"];
            var inputFolder = Path.GetFullPath(Path.Combine(baseDirectory, config["InputFolder"]));
            var processedFolder = Path.GetFullPath(Path.Combine(baseDirectory, config["ProcessedFolder"]));
            var failedFolder = Path.GetFullPath(Path.Combine(baseDirectory, config["FailedFolder"]));

            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(processedFolder);
            Directory.CreateDirectory(failedFolder);

            Logger.Info($"Input folder={inputFolder}");

            var repository = new PaymentRepository(connectionString);
            var parser = new PaymentFileParser();
            var processor = new PaymentProcessor(parser, repository);

            var files = Directory.GetFiles(inputFolder, "*.csv");

            // BREAKPOINT #7:
            // Inspect files to see which CSV files were discovered.
            Logger.Info($"CSV files discovered={files.Length}");

            if (files.Length == 0)
            {
                Logger.Warn("No CSV files found.");
                return;
            }

            foreach (var file in files.OrderBy(Path.GetFileName))
            {
                await processor.ProcessFileAsync(file, processedFolder, failedFolder);
            }

            Logger.Info("=== Banking Payment File Processor FINISHED ===");
            Console.WriteLine("\nProcessing finished. Check the Logs folder for Log4Net output.");
            Console.ReadLine();
        }
        catch (Exception ex)
        {
            Logger.Fatal("APPLICATION TERMINATED DUE TO UNHANDLED ERROR.", ex);
            Console.WriteLine($"FATAL ERROR: {ex.Message}");
        }
    }
}
