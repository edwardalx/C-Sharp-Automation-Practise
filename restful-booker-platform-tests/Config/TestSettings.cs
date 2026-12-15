using Microsoft.Extensions.Configuration;

namespace RestfulBooker.Tests.Config;

/// <summary>
/// Layered settings, last one wins: appsettings.json (committed, non-secret), then
/// appsettings.Local.json (gitignored, optional), then environment variables prefixed RBP_
/// (e.g. RBP_ADMINUSERNAME). Secrets are never committed.
/// </summary>
public sealed class TestSettings
{
    public string BaseUrl { get; init; } = "";
    public int TimeoutSeconds { get; init; } = 30;
    public string? AdminUsername { get; init; }
    public string? AdminPassword { get; init; }

    public bool HasAdminCredentials =>
        !string.IsNullOrWhiteSpace(AdminUsername) && !string.IsNullOrWhiteSpace(AdminPassword);

    public static TestSettings Load()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Local.json", optional: true) // gitignored, local secrets
            .AddEnvironmentVariables(prefix: "RBP_")
            .Build();

        var settings = configuration.Get<TestSettings>()
            ?? throw new InvalidOperationException("Could not bind test settings.");

        if (!Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException(
                $"BaseUrl '{settings.BaseUrl}' is not an absolute URL. Check appsettings.json or RBP_BASEURL.");
        }

        return settings;
    }
}
