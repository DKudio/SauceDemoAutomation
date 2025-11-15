using BusinessLayer.Pages;
using CoreLayer.Configuration;
using CoreLayer.Logging;
using OpenQA.Selenium;

namespace BusinessLayer.Services;

public class LoginService
{
    private readonly LoginPage _loginPage;
    private readonly DashboardPage _dashboardPage;

    public LoginService(IWebDriver driver, AppSettings settings, ITestLogger logger)
    {
        _loginPage = new LoginPage(driver, settings, logger);
        _dashboardPage = new DashboardPage(driver, settings, logger);
    }

    public LoginPage OpenLoginPage()
    {
        return _loginPage.Open();
    }

    public DashboardPage Login(string username, string password)
    {
        _loginPage.EnterUsername(username)
                 .EnterPassword(password)
                 .Submit();
        return _dashboardPage;
    }

}
