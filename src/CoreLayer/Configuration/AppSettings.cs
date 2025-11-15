namespace CoreLayer.Configuration;

public class AppSettings
{
    public string BaseUrl { get; init; } = string.Empty;
    public List<string> AcceptedUsers { get; init; } = new();
    public string Password { get; init; } = string.Empty;
    public BrowserType DefaultBrowser { get; init; } = BrowserType.Chrome;
    public int ImplicitWaitSeconds { get; init; } = 5;
    public int PageLoadTimeoutSeconds { get; init; } = 15;
}
