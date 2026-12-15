using RestfulBooker.Tests.Models;

namespace RestfulBooker.Tests.Clients;

public sealed class RoomClient(HttpClient http) : ApiClientBase(http)
{
    public Task<HttpResponseMessage> GetAllAsync() =>
        Http.SendAsync(Request(HttpMethod.Get, "api/room"));

    public Task<HttpResponseMessage> GetByIdAsync(int id) =>
        Http.SendAsync(Request(HttpMethod.Get, $"api/room/{id}"));

    public Task<HttpResponseMessage> CreateAsync(Room room, string? token = null) =>
        Http.SendAsync(Request(HttpMethod.Post, "api/room", token, room));

    public Task<HttpResponseMessage> UpdateAsync(int id, Room room, string? token = null) =>
        Http.SendAsync(Request(HttpMethod.Put, $"api/room/{id}", token, room));

    public Task<HttpResponseMessage> DeleteAsync(int id, string? token = null) =>
        Http.SendAsync(Request(HttpMethod.Delete, $"api/room/{id}", token));
}
