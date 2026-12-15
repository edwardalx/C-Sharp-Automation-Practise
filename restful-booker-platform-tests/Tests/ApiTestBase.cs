using RestfulBooker.Tests.Clients;
using RestfulBooker.Tests.Config;
using RestfulBooker.Tests.Models;

namespace RestfulBooker.Tests.Tests;

/// <summary>
/// One HttpClient per fixture, typed clients, and cleanup of anything a test creates.
/// Tests register created rooms with Track() so TearDown removes them even if an assertion fails.
/// </summary>
public abstract class ApiTestBase
{
    private readonly List<int> _createdRoomIds = [];
    private HttpClient _http = null!;

    protected TestSettings Settings { get; private set; } = null!;
    protected AuthClient Auth { get; private set; } = null!;
    protected RoomClient Rooms { get; private set; } = null!;
    protected string? AdminToken { get; private set; }

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        Settings = TestSettings.Load();
        // UseCookies=false: otherwise the login cookie is stored and silently sent on later "no token" calls.
        _http = new HttpClient(new SocketsHttpHandler { UseCookies = false })
        {
            BaseAddress = new Uri(Settings.BaseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(Settings.TimeoutSeconds)
        };
        Auth = new AuthClient(_http);
        Rooms = new RoomClient(_http);

        if (Settings.HasAdminCredentials)
        {
            using var response = await Auth.LoginAsync(new LoginRequest(Settings.AdminUsername!, Settings.AdminPassword!));
            Assert.That(response.IsSuccessStatusCode, Is.True, $"Admin login failed with {(int)response.StatusCode}.");
            AdminToken = AuthClient.ExtractToken(response);
            Assert.That(AdminToken, Is.Not.Null.And.Not.Empty, "Login succeeded but no token cookie was returned.");
        }
    }

    [OneTimeTearDown]
    public void OneTimeTearDown() => _http.Dispose();

    [TearDown]
    public async Task CleanUpCreatedData()
    {
        foreach (var id in _createdRoomIds)
        {
            using var _ = await Rooms.DeleteAsync(id, AdminToken);
        }
        _createdRoomIds.Clear();
    }

    protected void Track(int roomId) => _createdRoomIds.Add(roomId);

    /// <summary>Skips (visibly) rather than failing when admin credentials are not configured.</summary>
    protected void RequireAdmin()
    {
        if (AdminToken is null)
        {
            Assert.Ignore("Admin credentials not set. Set RBP_ADMINUSERNAME and RBP_ADMINPASSWORD (see README).");
        }
    }
}
