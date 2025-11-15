using System.IO;
using CoreLayer.Configuration;
using CoreLayer.Logging;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;

namespace CoreLayer.Drivers;

public class EdgeDriverFactory : IDriverFactory
{
    private readonly AppSettings _settings;
    private readonly ITestLogger _logger;

    public EdgeDriverFactory(AppSettings settings, ITestLogger logger)
    {
        _settings = settings;
        _logger = logger;
    }

    public IWebDriver CreateDriver()
    {
        var options = new EdgeOptions();
        options.AddArgument("--start-maximized");
        var driverDir = Path.Combine(AppContext.BaseDirectory, "drivers", "edge");
        var service = EdgeDriverService.CreateDefaultService(driverDir, "msedgedriver.exe");
        var driver = new EdgeDriver(service, options);

        ConfigureTimeouts(driver);
        _logger.Info("EdgeDriver initialized");
        return driver;
    }

    private void ConfigureTimeouts(IWebDriver driver)
    {
        driver.Manage().Timeouts().ImplicitWait =
            TimeSpan.FromSeconds(_settings.ImplicitWaitSeconds);
        driver.Manage().Timeouts().PageLoad =
            TimeSpan.FromSeconds(_settings.PageLoadTimeoutSeconds);
    }
}
