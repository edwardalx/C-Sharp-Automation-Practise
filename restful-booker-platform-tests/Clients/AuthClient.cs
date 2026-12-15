using RestfulBooker.Tests.Models;

namespace RestfulBooker.Tests.Clients;

public sealed class AuthClient(HttpClient http) : ApiClientBase(http)
{
    public Task<HttpResponseMessage> LoginAsync(LoginRequest credentials) =>
        Http.SendAsync(Request(HttpMethod.Post, "api/auth/login", body: new { username = credentials.Username, password = credentials.Password }));

    /// <summary>
    /// The login response body is empty (observed 2026-12-15, although the OpenAPI doc says it returns a
    /// Token body). The token is only in the Set-Cookie header.
    /// </summary>
    public static string? ExtractToken(HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues("Set-Cookie", out var cookies)) return null;
        var tokenCookie = cookies.FirstOrDefault(c => c.StartsWith("token=", StringComparison.Ordinal));
        return tokenCookie?.Split(';')[0]["token=".Length..];
    }

    public Task<HttpResponseMessage> ValidateAsync(string token) =>
        Http.SendAsync(Request(HttpMethod.Post, "api/auth/validate", body: new { token }));
}
