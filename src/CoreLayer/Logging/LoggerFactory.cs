namespace CoreLayer.Logging;

public static class LoggerFactory
{
    public static ITestLogger CreateLogger<T>() => new NLogAdapter(typeof(T).Name);
    public static ITestLogger CreateLogger(string name) => new NLogAdapter(name);
}
