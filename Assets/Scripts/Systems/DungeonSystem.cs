using System;
using UnityEngine;

public class DungeonSystem : MonoBehaviour
{
    public Dungeon CurrentDungeon { get; private set; }
    public DungeonFloor CurrentFloor { get; private set; }
    public DungeonRoom CurrentRoom { get; private set; }

    public int DungeonTime { get; private set; }

    public event Action OnDungeonChanged;
    public event Action<int> OnDungeonTimeChanged;

    public void Setup(Dungeon dungeon, int floorNumber = 1)
    {
        if (dungeon == null)
            return;

        DungeonFloor floor = dungeon.GetFloor(floorNumber);

        if (floor == null || floor.EntranceRoom == null)
            return;

        CurrentDungeon = dungeon;
        CurrentFloor = floor;
        CurrentRoom = floor.EntranceRoom;

        DungeonTime = 0;

        CurrentRoom.Visit();

        OnDungeonChanged?.Invoke();
        OnDungeonTimeChanged?.Invoke(DungeonTime);
    }

    public bool TryMoveRoom(DungeonRoom targetRoom)
    {
        if (CurrentRoom == null || targetRoom == null)
            return false;

        foreach (var room in CurrentRoom.ConnectedRooms)
        {
            if (room != targetRoom)
                continue;

            CurrentRoom = targetRoom;

            CurrentRoom.Visit();

            AdvanceTime(1);

            OnDungeonChanged?.Invoke();

            return true;
        }

        return false;
    }

    public void AdvanceTime(int amount)
    {
        if (CurrentDungeon == null || amount <= 0)
            return;

        DungeonTime += amount;

        OnDungeonTimeChanged?.Invoke(DungeonTime);
    }
}

