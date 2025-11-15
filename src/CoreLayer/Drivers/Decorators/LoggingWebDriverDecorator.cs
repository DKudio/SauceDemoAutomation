using System.Collections.ObjectModel;
using CoreLayer.Logging;
using OpenQA.Selenium;

namespace CoreLayer.Drivers.Decorators;

public class LoggingWebDriverDecorator : WebDriverDecorator
{
    private readonly ITestLogger _logger;

    public LoggingWebDriverDecorator(IWebDriver innerDriver, ITestLogger logger) : base(innerDriver)
    {
        _logger = logger;
    }

    public override string Url
    {
        get => base.Url;
        set
        {
            _logger.Info($"Navigating to {value}");
            base.Url = value;
        }
    }

    public override IWebElement FindElement(By by)
    {
        _logger.Debug($"Finding element by {by}");
        return base.FindElement(by);
    }

    public override ReadOnlyCollection<IWebElement> FindElements(By by)
    {
        _logger.Debug($"Finding elements by {by}");
        return base.FindElements(by);
    }

    public override void Quit()
    {
        _logger.Info("Closing browser");
        base.Quit();
    }

    public override void Dispose()
    {
        base.Dispose();
        _logger.Debug("WebDriver disposed");
    }
}
