using System.Net;
using RestfulBooker.Tests.Builders;
using RestfulBooker.Tests.Clients;
using RestfulBooker.Tests.Models;

namespace RestfulBooker.Tests.Tests;

/// <summary>Write tests. Each creates its own uniquely named room and removes it in TearDown.</summary>
[TestFixture, Parallelizable(ParallelScope.All), Category("Rooms"), Category("Admin")]
public class RoomAdminTests : ApiTestBase
{
    [Test]
    public async Task CreateRoom_WithoutToken_IsRejected_AndRoomIsNotCreated()
    {
        var room = new RoomBuilder().Build();

        using var response = await Rooms.CreateAsync(room, token: null);

        using var listResponse = await Rooms.GetAllAsync();
        var all = await ApiClientBase.ReadAsync<RoomList>(listResponse);
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
            Assert.That(all.Rooms.Select(r => r.RoomName), Does.Not.Contain(room.RoomName));
        });
    }

    [Test]
    public async Task CreateRoom_AsAdmin_ThenGetById_ReturnsWhatWasSent()
    {
        RequireAdmin();
        var room = new RoomBuilder().Build();

        using var createResponse = await Rooms.CreateAsync(room, AdminToken);
        Assert.That(createResponse.IsSuccessStatusCode, Is.True, $"Create returned {(int)createResponse.StatusCode}.");
        // Response shape of POST is still to be characterised, so we find the room by its unique name.
        using var listResponse = await Rooms.GetAllAsync();
        var created = (await ApiClientBase.ReadAsync<RoomList>(listResponse)).Rooms.Single(r => r.RoomName == room.RoomName);
        Track(created.Roomid!.Value);

        using var getResponse = await Rooms.GetByIdAsync(created.Roomid!.Value);
        var fetched = await ApiClientBase.ReadAsync<Room>(getResponse);

        Assert.Multiple(() =>
        {
            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(fetched, Is.EqualTo(room with { Roomid = created.Roomid }).UsingPropertiesComparer());
        });
    }
}
