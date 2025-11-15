using CoreLayer.Configuration;
using LightBDD.Framework;
using LightBDD.Framework.Scenarios;
using LightBDD.MsTest3;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TestLayer.Steps;

namespace TestLayer.Features;

public partial class LoginFeature
{
    [Scenario]
    [Label("UC-1")]
    [DataTestMethod]
    [DynamicData(nameof(LoginSteps.GetSupportedBrowsers), typeof(LoginSteps), DynamicDataSourceType.Method)]
    public void Login_requires_username(BrowserType browser)
    {
        Runner.RunScenario(
            Given => _steps.Given_the_login_page_is_open_for_browser(browser),
            When => _steps.When_the_user_clears_all_credentials_and_submits(),
            Then => _steps.Then_an_error_message_is_displayed("Epic sadface: Username is required"));
    }

    [Scenario]
    [Label("UC-2")]
    [DataTestMethod]
    [DynamicData(nameof(LoginSteps.GetSupportedBrowsers), typeof(LoginSteps), DynamicDataSourceType.Method)]
    public void Login_requires_password(BrowserType browser)
    {
        Runner.RunScenario(
            Given => _steps.Given_the_login_page_is_open_for_browser(browser),
            When => _steps.When_the_user_clears_only_password_and_submits(),
            Then => _steps.Then_an_error_message_is_displayed("Epic sadface: Password is required"));
    }

    [Scenario]
    [Label("UC-3")]
    [DataTestMethod]
    [DynamicData(nameof(LoginSteps.GetBrowserMatrix), typeof(LoginSteps), DynamicDataSourceType.Method)]
    public void Login_successful_for_all_supported_browsers(string username, BrowserType browser)
    {
        Runner.RunScenario(
            Given => _steps.Given_the_login_page_is_open_for_browser(browser),
            When => _steps.When_the_user_logs_in_with(username),
            Then => _steps.Then_the_dashboard_title_should_be("Swag Labs"));
    }

    [Scenario]
    [Label("UC-4")]
    [DataTestMethod]
    [DynamicData(nameof(LoginSteps.GetSupportedBrowsers), typeof(LoginSteps), DynamicDataSourceType.Method)]
    public void Login_locked_out_user_should_see_error(BrowserType browser)
    {
        Runner.RunScenario(
            Given => _steps.Given_the_login_page_is_open_for_browser(browser),
            When => _steps.When_the_user_logs_in_with("locked_out_user"),
            Then => _steps.Then_an_error_message_is_displayed(
                "Epic sadface: Sorry, this user has been locked out."));
    }
}
