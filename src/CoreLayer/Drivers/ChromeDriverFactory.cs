using CoreLayer.Configuration;
using CoreLayer.Logging;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CoreLayer.Drivers;

public class ChromeDriverFactory : IDriverFactory
{
    private readonly AppSettings _settings;
    private readonly ITestLogger _logger;

    public ChromeDriverFactory(AppSettings settings, ITestLogger logger)
    {
        _settings = settings;
        _logger = logger;
    }

    public IWebDriver CreateDriver()
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--no-sandbox");

        var driver = new ChromeDriver(options);

        ConfigureTimeouts(driver);
        _logger.Info("ChromeDriver initialized");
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
