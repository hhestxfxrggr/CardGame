using System.Collections.Generic;

public class Dungeon
{
    private readonly List<DungeonFloor> floors = new();

    public IReadOnlyList<DungeonFloor> Floors => floors.AsReadOnly();

    public void AddFloor(DungeonFloor floor)
    {
        if (floor == null ||
            GetFloor(floor.FloorNumber) != null)
            return;

        floors.Add(floor);
    }

    public DungeonFloor GetFloor(int floorNumber)
    {
        foreach (var floor in floors)
        {
            if (floor.FloorNumber == floorNumber)
                return floor;
        }

        return null;
    }
}