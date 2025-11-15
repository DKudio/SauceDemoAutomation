using NLog;

namespace CoreLayer.Logging;

public class NLogAdapter : ITestLogger
{
    private readonly Logger _logger;

    public NLogAdapter(string name)
    {
        _logger = LogManager.GetLogger(name);
    }

    public void Debug(string message) => _logger.Debug(message);

    public void Error(string message, Exception? exception = null)
    {
        if (exception is null)
        {
            _logger.Error(message);
        }
        else
        {
            _logger.Error(exception, message);
        }
    }

    public void Info(string message) => _logger.Info(message);
}
