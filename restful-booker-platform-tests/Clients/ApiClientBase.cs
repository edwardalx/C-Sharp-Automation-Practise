using System.Net.Http.Json;
using System.Text.Json;

namespace RestfulBooker.Tests.Clients;

/// <summary>
/// Shared plumbing. Clients return the raw HttpResponseMessage so tests assert status,
/// headers and body explicitly. No assertions live in clients.
/// </summary>
public abstract class ApiClientBase(HttpClient http)
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        // Do not send "roomid": null on create; the server answers 400 before it checks auth.
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    protected HttpClient Http { get; } = http;

    protected static HttpRequestMessage Request(HttpMethod method, string url, string? token = null, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);
        if (token is not null)
        {
            request.Headers.Add("Cookie", $"token={token}");
        }
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, options: Json);
        }
        return request;
    }

    public static async Task<T> ReadAsync<T>(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<T>(Json)
        ?? throw new InvalidOperationException($"Response body was empty or not a {typeof(T).Name}.");
}
