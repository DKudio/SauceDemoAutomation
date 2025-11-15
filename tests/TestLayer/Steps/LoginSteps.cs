using System.Linq;
using BusinessLayer.Pages;
using BusinessLayer.Services;
using CoreLayer.Configuration;
using CoreLayer.Data;
using CoreLayer.Drivers;
using CoreLayer.Drivers.Decorators;
using CoreLayer.Logging;
using FluentAssertions;
using OpenQA.Selenium;

namespace TestLayer.Steps;

public class LoginSteps : IDisposable
{
    private readonly AppSettings _settings;
    private readonly ITestLogger _logger;
    private readonly CredentialSet[] _acceptedCredentials;
    private IWebDriver? _driver;
    private LoginService? _loginService;

    public LoginSteps()
    {
        _settings = AppSettingsProvider.Settings;
        _logger = LoggerFactory.CreateLogger<LoginSteps>();
        _acceptedCredentials = TestDataProvider.GetAcceptedCredentials(_settings).ToArray();
    }

    public static IEnumerable<object[]> GetBrowserMatrix()
    {
        var settings = AppSettingsProvider.Settings;
        foreach (var credential in TestDataProvider.GetAcceptedCredentials(settings))
        {
            if (credential.Username.Equals("locked_out_user", StringComparison.OrdinalIgnoreCase))
                continue;

            yield return new object[] { credential.Username, BrowserType.Chrome };
            yield return new object[] { credential.Username, BrowserType.Edge };
        }
    }

    public static IEnumerable<object[]> GetSupportedBrowsers()
    {
        yield return new object[] { BrowserType.Chrome };
        yield return new object[] { BrowserType.Edge };
    }

    public void Given_the_login_page_is_open_for_browser(BrowserType browser)
    {
        StartDriver(browser);
        _loginService!.OpenLoginPage();
    }

    public void When_the_user_clears_all_credentials_and_submits()
    {
        _loginService!.OpenLoginPage()
                     .ClearUsername()
                     .ClearPassword()
                     .Submit();
    }

    public void When_the_user_clears_only_password_and_submits()
    {
        var credential = _acceptedCredentials.First();

        _loginService!.OpenLoginPage()
                     .EnterUsername(credential.Username)
                     .ClearPassword()
                     .Submit();
    }

    public void When_the_user_logs_in_with(string username)
    {
        _loginService!.OpenLoginPage();
        _loginService.Login(username, _settings.Password);
    }

    public void Then_an_error_message_is_displayed(string expectedMessage)
    {
        var loginPage = new LoginPage(GetDriverOrThrow(), _settings, _logger);
        var message = loginPage.ReadErrorMessage();
        message.Should().Be(expectedMessage);
    }

    public void Then_the_dashboard_title_should_be(string expectedTitle)
    {
        var dashboard = new BusinessLayer.Pages.DashboardPage(GetDriverOrThrow(), _settings, _logger);
        dashboard.ReadTitle().Should().Be(expectedTitle);
    }

    private void StartDriver(BrowserType browser)
    {
        _driver?.Quit();
        _driver?.Dispose();

        var factory = DriverFactoryProvider.CreateFactory(browser, _settings, _logger);
        var rawDriver = factory.CreateDriver();
        _driver = new LoggingWebDriverDecorator(rawDriver, _logger);
        _loginService = new LoginService(_driver, _settings, _logger);
    }

    private IWebDriver GetDriverOrThrow()
    {
        if (_driver is null)
        {
            throw new InvalidOperationException("WebDriver is not initialized. Ensure a Given step started the browser.");
        }

        return _driver;
    }

    public void Dispose()
    {
        _driver?.Quit();
        _driver?.Dispose();
        _driver = null;
    }
}
