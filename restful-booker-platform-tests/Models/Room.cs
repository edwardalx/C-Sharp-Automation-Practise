namespace RestfulBooker.Tests.Models;

/// <summary>Mirrors the Room schema in /api/room/v3/api-docs.</summary>
public sealed record Room
{
    public int? Roomid { get; init; }
    public string RoomName { get; init; } = "";
    public string Type { get; init; } = "";
    public bool Accessible { get; init; }
    public string Image { get; init; } = "";
    public string Description { get; init; } = "";
    public IReadOnlyList<string> Features { get; init; } = [];
    public int RoomPrice { get; init; }
}

public sealed record RoomList(IReadOnlyList<Room> Rooms);
