using System.Linq;
using CoreLayer.Configuration;
using CoreLayer.Logging;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BusinessLayer.Pages;

public class LoginPage : BasePage
{
    private readonly By _usernameInput = By.XPath("//input[@data-test='username']");
    private readonly By _passwordInput = By.XPath("//input[@data-test='password']");
    private readonly By _loginButton = By.XPath("//input[@data-test='login-button']");
    private readonly By _errorMessage = By.XPath("//*[@data-test='error' or contains(text(),'Epic sadface')]"); 

    public LoginPage(IWebDriver driver, AppSettings settings, ITestLogger logger)
        : base(driver, settings, logger)
    {
    }

    public LoginPage Open()
    {
        NavigateTo();
        return this;
    }

    public LoginPage EnterUsername(string username)
    {
        var element = Driver.FindElement(_usernameInput);
        element.Clear();
        element.SendKeys(username);
        Logger.Debug($"Username entered: {username}");
        return this;
    }

    public LoginPage ClearUsername()
    {
        Driver.FindElement(_usernameInput).Clear();
        return this;
    }

    public LoginPage EnterPassword(string password)
    {
        var element = Driver.FindElement(_passwordInput);
        element.Clear();
        element.SendKeys(password);
        Logger.Debug("Password entered");
        return this;
    }

    public LoginPage ClearPassword()
    {
        Driver.FindElement(_passwordInput).Clear();
        return this;
    }

    public LoginPage Submit()
    {
        Driver.FindElement(_loginButton).Click();
        return this;
    }

    public string ReadErrorMessage()
    {
        try
        {
            var element = Wait.Until(_ =>
            {
                var elements = Driver.FindElements(_errorMessage);
                return elements.FirstOrDefault(e => e.Displayed);
            });

            return element?.Text.Trim() ?? string.Empty;
        }
        catch (WebDriverTimeoutException)
        {
            return string.Empty;
        }
    }
}
