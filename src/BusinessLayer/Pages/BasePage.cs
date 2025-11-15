using CoreLayer.Configuration;
using CoreLayer.Logging;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BusinessLayer.Pages;

public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected WebDriverWait Wait { get; }
    protected AppSettings Settings { get; }
    protected ITestLogger Logger { get; }

    protected BasePage(IWebDriver driver, AppSettings settings, ITestLogger logger)
    {
        Driver = driver;
        Settings = settings;
        Logger = logger;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(settings.PageLoadTimeoutSeconds));
    }

    public virtual void NavigateTo(string relativePath = "")
    {
        var url = new Uri(new Uri(Settings.BaseUrl), relativePath).ToString();
        Driver.Url = url;
        Logger.Info($"Navigated to {url}");
    }
}
