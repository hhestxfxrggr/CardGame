using System.Collections.Generic;
using UnityEngine;

public class DungeonRoom
{
    public int Id { get; }
    public Vector2Int Position { get; }
    public DungeonRoomType RoomType { get; private set; }

    public bool IsDiscovered { get; private set; }
    public bool IsVisited { get; private set; }
    public bool IsCleared { get; private set; }

    private readonly List<DungeonRoom> connectedRooms = new();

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

        if (!connectedRooms.Contains(room))
            connectedRooms.Add(room);

        if (!room.connectedRooms.Contains(this))
            room.connectedRooms.Add(this);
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

    public void MarkCleared()
    {
        IsCleared = true;
    }
}
