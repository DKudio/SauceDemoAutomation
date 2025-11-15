using CoreLayer.Configuration;

namespace CoreLayer.Data;

public static class TestDataProvider
{
    public static IEnumerable<CredentialSet> GetAcceptedCredentials(AppSettings settings)
    {
        foreach (var username in settings.AcceptedUsers)
        {
            yield return new CredentialSet(username, settings.Password);
        }
    }
}
