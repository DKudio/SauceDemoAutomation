using OpenQA.Selenium;

namespace CoreLayer.Drivers;

public interface IDriverFactory
{
    IWebDriver CreateDriver();
}
