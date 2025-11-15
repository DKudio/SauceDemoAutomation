using CoreLayer.Configuration;
using CoreLayer.Logging;

namespace CoreLayer.Drivers;

public static class DriverFactoryProvider
{
    public static IDriverFactory CreateFactory(BrowserType browserType, AppSettings settings, ITestLogger logger) =>
        browserType switch
        {
            BrowserType.Chrome => new ChromeDriverFactory(settings, logger),
            BrowserType.Edge => new EdgeDriverFactory(settings, logger),
            _ => throw new ArgumentOutOfRangeException(nameof(browserType), browserType, "Unsupported browser")
        };
}
