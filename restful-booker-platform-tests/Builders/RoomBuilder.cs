using RestfulBooker.Tests.Models;

namespace RestfulBooker.Tests.Builders;

/// <summary>Valid-by-default room with a unique name so parallel runs on the shared site do not collide.</summary>
public sealed class RoomBuilder
{
    private Room _room = new()
    {
        // Short unique suffix; the real length/format limits are still to be characterised.
        RoomName = $"T{Random.Shared.Next(100000, 999999)}",
        Type = "Single",
        Accessible = true,
        Image = "https://www.mwtestconsultancy.co.uk/img/room1.jpg",
        Description = "Synthetic room created by the automated test suite.",
        Features = ["WiFi"],
        RoomPrice = 100
    };

    public RoomBuilder WithName(string name) { _room = _room with { RoomName = name }; return this; }
    public RoomBuilder WithType(string type) { _room = _room with { Type = type }; return this; }
    public RoomBuilder WithPrice(int price) { _room = _room with { RoomPrice = price }; return this; }
    public RoomBuilder WithDescription(string description) { _room = _room with { Description = description }; return this; }
    public RoomBuilder WithFeatures(params string[] features) { _room = _room with { Features = features }; return this; }

    public Room Build() => _room;
}
