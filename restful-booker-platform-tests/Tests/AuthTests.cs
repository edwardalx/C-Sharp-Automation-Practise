using System.Net;
using RestfulBooker.Tests.Models;

namespace RestfulBooker.Tests.Tests;

[TestFixture, Parallelizable(ParallelScope.All), Category("Auth")]
public class AuthTests : ApiTestBase
{
    [Test]
    public async Task Login_WithInvalidCredentials_Returns403_AndNoToken()
    {
        using var response = await Auth.LoginAsync(new LoginRequest("not-a-user", "not-a-password"));
        var body = await response.Content.ReadAsStringAsync();

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
            Assert.That(body, Does.Not.Contain("token"), "A rejected login must not return a token.");
        });
    }

    [Test]
    public async Task Login_WithValidCredentials_ReturnsAToken_ThatValidates()
    {
        RequireAdmin();

        using var response = await Auth.ValidateAsync(AdminToken!);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }
}
