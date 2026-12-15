using System.Collections.Generic;
using UnityEngine;

public class DungeonRoom
{
    public int Id { get; }
    public Vector2Int Position { get; }
    public DungeonRoomType RoomType { get; private set; }

    public bool IsDiscovered { get; private set; }
    public bool IsVisited { get; private set; }

    private readonly List<DungeonRoom> connectedRooms = new();
    private readonly Dictionary<DungeonRoom, DungeonCorridor> corridors = new();

    public IReadOnlyList<DungeonRoom> ConnectedRooms => connectedRooms.AsReadOnly();

    public DungeonRoom(int id, Vector2Int position, DungeonRoomType roomType)
    {
        Id = id;
        Position = position;
        RoomType = roomType;
    }

    public void SetRoomType(DungeonRoomType roomType)
    {
        RoomType = roomType;
    }

    public void ConnectRoom(DungeonRoom room)
    {
        if (room == null || room == this)
            return;

        if (corridors.ContainsKey(room))
            return;

        DungeonCorridor corridor = new(this, room);

        connectedRooms.Add(room);
        room.connectedRooms.Add(this);

        corridors.Add(room, corridor);
        room.corridors.Add(this, corridor);
    }

    public bool TryGetCorridor(DungeonRoom room, out DungeonCorridor corridor)
    {
        corridor = null;
        return room != null && corridors.TryGetValue(room, out corridor);
    }

    public void Discover()
    {
        IsDiscovered = true;
    }

    public void Visit()
    {
        IsVisited = true;

        Discover();

        foreach (var room in connectedRooms)
        {
            room.Discover();
        }
    }
}
