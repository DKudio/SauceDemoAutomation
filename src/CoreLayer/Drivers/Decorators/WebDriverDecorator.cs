using System.Collections.ObjectModel;
using OpenQA.Selenium;

namespace CoreLayer.Drivers.Decorators;

public class WebDriverDecorator : IWebDriver
{
    protected IWebDriver InnerDriver { get; }

    public WebDriverDecorator(IWebDriver innerDriver)
    {
        InnerDriver = innerDriver;
    }

    public virtual string Url
    {
        get => InnerDriver.Url;
        set => InnerDriver.Url = value;
    }

    public virtual string Title => InnerDriver.Title;

    public virtual string PageSource => InnerDriver.PageSource;

    public virtual string CurrentWindowHandle => InnerDriver.CurrentWindowHandle;

    public virtual ReadOnlyCollection<string> WindowHandles => InnerDriver.WindowHandles;

    public virtual void Close() => InnerDriver.Close();

    public virtual void Dispose() => InnerDriver.Dispose();

    public virtual IWebElement FindElement(By by) => InnerDriver.FindElement(by);

    public virtual ReadOnlyCollection<IWebElement> FindElements(By by) => InnerDriver.FindElements(by);

    public virtual IOptions Manage() => InnerDriver.Manage();

    public virtual INavigation Navigate() => InnerDriver.Navigate();

    public virtual void Quit() => InnerDriver.Quit();

    public virtual ITargetLocator SwitchTo() => InnerDriver.SwitchTo();
}
