namespace CoreLayer.Logging;

public interface ITestLogger
{
    void Info(string message);
    void Error(string message, Exception? exception = null);
    void Debug(string message);
}
