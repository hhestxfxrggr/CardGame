using System.Collections.Generic;

public class DungeonFloor
{
    public int FloorNumber { get; }

    public DungeonRoom EntranceRoom { get; private set; }

    private readonly List<DungeonRoom> rooms = new();

    public IReadOnlyList<DungeonRoom> Rooms => rooms.AsReadOnly();

    public DungeonFloor(int floorNumber)
    {
        FloorNumber = floorNumber;
    }

    public void AddRoom(DungeonRoom room)
    {
        if (room == null || rooms.Contains(room))
            return;

        rooms.Add(room);

        if (room.RoomType == DungeonRoomType.Entrance)
        {
            EntranceRoom = room;
        }
    }
}
