using Demo;
using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    [SerializeField] private List<DungeonFloorData> floorDatas = new();

    private readonly Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    public Dungeon Generate()
    {
        Dungeon dungeon = new();

        for (int i = 0; i < floorDatas.Count; i++)
        {
            DungeonFloor floor = GenerateFloor(i + 1, floorDatas[i]);
            dungeon.AddFloor(floor);
        }

        return dungeon;
    }

    private DungeonFloor GenerateFloor(int floorNumber, DungeonFloorData floorData)
    {
        DungeonFloor floor = new(floorNumber);

        Dictionary<Vector2Int, DungeonRoom> rooms = new();

        DungeonRoom entrance = new(0, Vector2Int.zero, DungeonRoomType.Entrance);

        rooms.Add(entrance.Position, entrance);
        floor.AddRoom(entrance);

        while (rooms.Count < floorData.RoomCount)
        {
            ExpandRoom(rooms, floor);
        }

        ConnectExtraRooms(rooms, floorData.ExtraConnectionChance);

        AssignRoomTypes(floor, floorData);

        return floor;
    }

    private void ExpandRoom(Dictionary<Vector2Int, DungeonRoom> rooms, DungeonFloor floor)
    {
        List<DungeonRoom> candidates = new();

        foreach (var room in rooms.Values)
        {
            foreach (var direction in directions)
            {
                if (!rooms.ContainsKey(room.Position + direction))
                {
                    candidates.Add(room);
                    break;
                }
            }
        }

        DungeonRoom parent = candidates[Random.Range(0, candidates.Count)];

        List<Vector2Int> availablePositions = new();

        foreach (var direction in directions)
        {
            Vector2Int position = parent.Position + direction;

            if (!rooms.ContainsKey(position))
            {
                availablePositions.Add(position);
            }
        }

        Vector2Int newPosition = availablePositions[Random.Range(0, availablePositions.Count)];

        DungeonRoom newRoom = new(rooms.Count, newPosition, DungeonRoomType.Combat);

        parent.ConnectRoom(newRoom);

        rooms.Add(newPosition, newRoom);

        floor.AddRoom(newRoom);
    }

    private void ConnectExtraRooms(Dictionary<Vector2Int, DungeonRoom> rooms, float extraConnectionChance)
    {
        foreach (var room in rooms.Values)
        {
            foreach (var direction in directions)
            {
                Vector2Int position = room.Position + direction;

                if (!rooms.TryGetValue(position, out var neighbor))
                    continue;

                if (room.Id >= neighbor.Id)
                    continue;

                if (Random.value < extraConnectionChance)
                {
                    room.ConnectRoom(neighbor);
                }
            }
        }
    }

    private void AssignRoomTypes(DungeonFloor floor, DungeonFloorData floorData)
    {
        DungeonRoom farthestRoom = FindFarthestRoom(floor.EntranceRoom);

        if (floor.FloorNumber == floorDatas.Count)
        {
            farthestRoom.SetRoomType(DungeonRoomType.Boss);
        }
        else
        {
            farthestRoom.SetRoomType(DungeonRoomType.Stairs);
        }

        foreach (var room in floor.Rooms)
        {
            if (room == floor.EntranceRoom || room == farthestRoom)
                continue;

            room.SetRoomType(GetRandomRoomType(floorData));
        }
    }

    private DungeonRoom FindFarthestRoom(DungeonRoom entrance)
    {
        Queue<DungeonRoom> queue = new();

        Dictionary<DungeonRoom, int> distances = new();

        queue.Enqueue(entrance);

        distances.Add(entrance, 0);

        DungeonRoom farthestRoom = entrance;

        while (queue.Count > 0)
        {
            DungeonRoom current = queue.Dequeue();

            foreach (var neighbor in current.ConnectedRooms)
            {
                if (distances.ContainsKey(neighbor))
                    continue;

                distances.Add(neighbor, distances[current] + 1);

                queue.Enqueue(neighbor);

                if (distances[neighbor] > distances[farthestRoom])
                {
                    farthestRoom = neighbor;
                }
            }
        }

        return farthestRoom;
    }

    private DungeonRoomType GetRandomRoomType(DungeonFloorData floorData)
    {
        WeightedRandom<DungeonRoomType> random = new();

        bool hasWeight = false;

        foreach (var roomWeight in floorData.RoomWeights)
        {
            if (roomWeight.Weight <= 0)
                continue;

            if (roomWeight.RoomType == DungeonRoomType.Entrance ||
                roomWeight.RoomType == DungeonRoomType.Stairs ||
                roomWeight.RoomType == DungeonRoomType.Boss)
                continue;

            random.AddElement(roomWeight.Weight, roomWeight.RoomType);

            hasWeight = true;
        }

        if (!hasWeight)
            return DungeonRoomType.Combat;

        return random.Random();
    }
}
