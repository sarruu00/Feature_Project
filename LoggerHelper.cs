using log4net;

namespace PaymentFileProcessor;

public static class LoggerHelper
{
    public static ILog GetLogger<T>() => LogManager.GetLogger(typeof(T));
}
