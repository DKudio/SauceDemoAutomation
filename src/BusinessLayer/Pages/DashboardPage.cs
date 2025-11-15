using CoreLayer.Configuration;
using CoreLayer.Logging;
using OpenQA.Selenium;

namespace BusinessLayer.Pages;

public class DashboardPage : BasePage
{
    private readonly By _titleLabel = By.XPath("//div[@class='app_logo']");

    public DashboardPage(IWebDriver driver, AppSettings settings, ITestLogger logger)
        : base(driver, settings, logger)
    {
    }

    public string ReadTitle()
    {
        return Driver.FindElement(_titleLabel).Text.Trim();
    }
}
