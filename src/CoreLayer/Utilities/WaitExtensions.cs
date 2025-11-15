using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoreLayer.Utilities;

public static class WaitExtensions
{
    public static WebDriverWait CreateWait(this IWebDriver driver, TimeSpan timeout) => new(driver, timeout);

    public static IWebElement WaitUntilVisible(this IWebDriver driver, By locator, TimeSpan timeout)
    {
        var wait = driver.CreateWait(timeout);
        return wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        });
    }
}
