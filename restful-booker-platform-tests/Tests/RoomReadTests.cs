using System.Net;
using RestfulBooker.Tests.Clients;
using RestfulBooker.Tests.Models;

namespace RestfulBooker.Tests.Tests;

/// <summary>Read-only tests on seeded data. They never write, so they are safe on the shared site.</summary>
[TestFixture, Parallelizable(ParallelScope.All), Category("Rooms")]
public class RoomReadTests : ApiTestBase
{
    [Test]
    public async Task GetAllRooms_Returns200Json_WithWellFormedRooms()
    {
        using var response = await Rooms.GetAllAsync();
        var list = await ApiClientBase.ReadAsync<RoomList>(response);

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            Assert.That(list.Rooms, Is.Not.Empty);
            Assert.That(list.Rooms, Has.All.Matches<Room>(r => r.Roomid > 0 && r.RoomName != "" && r.RoomPrice > 0));
        });
    }

    [Test]
    public async Task GetRoomById_ForAListedRoom_ReturnsTheSameRoomAsTheList()
    {
        using var listResponse = await Rooms.GetAllAsync();
        var first = (await ApiClientBase.ReadAsync<RoomList>(listResponse)).Rooms[0];

        using var response = await Rooms.GetByIdAsync(first.Roomid!.Value);
        var single = await ApiClientBase.ReadAsync<Room>(response);

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(single, Is.EqualTo(first).UsingPropertiesComparer());
        });
    }

    // KNOWN-DEFECT candidate (BUG-1): observed 500 for an unknown id on 2026-12-15. A missing resource
    // should be 404. Asserts the expected behaviour, so it is ignored until the API is fixed or we
    // agree to characterise current behaviour instead. See docs/progress-report.md.
    [Test, Category("Known-Defect")]
    [Ignore("BUG-1: GET /api/room/{unknown id} returns 500 instead of 404")]
    public async Task GetRoomById_ForUnknownId_Returns404()
    {
        using var response = await Rooms.GetByIdAsync(int.MaxValue);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
