using System;
using UnityEngine;

public class DungeonSystem : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float scoutingChance = 0.25f;

    public Dungeon CurrentDungeon { get; private set; }
    public DungeonFloor CurrentFloor { get; private set; }
    public DungeonRoom CurrentRoom { get; private set; }

    public DungeonCorridor CurrentCorridor { get; private set; }

    // -1은 첫 번째 방, TileCount는 반대편 방의 위치다.
    public int CorridorPosition { get; private set; }

    public int DungeonTime { get; private set; }

    public event Action<DungeonRoom> OnRoomEntered;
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

        CurrentCorridor = null;
        CorridorPosition = -1;
        DungeonTime = 0;

        CurrentRoom.Visit();

        OnDungeonChanged?.Invoke();
        OnDungeonTimeChanged?.Invoke(DungeonTime);
    }

    public bool CanMoveRoom(DungeonRoom targetRoom)
    {
        if (CurrentRoom == null || targetRoom == null)
            return false;

        if (CurrentCorridor == null)
            return CurrentRoom.TryGetCorridor(targetRoom, out _);

        return (targetRoom == CurrentCorridor.FirstRoom &&
                CorridorPosition >= -1 && CorridorPosition <= 0) ||
               (targetRoom == CurrentCorridor.LastRoom &&
                CorridorPosition >= DungeonCorridor.TileCount - 1);
    }

    public bool TryMoveRoom(DungeonRoom targetRoom)
    {
        if (!CanMoveRoom(targetRoom))
            return false;

        if (CurrentCorridor == null)
        {
            CurrentRoom.TryGetCorridor(targetRoom, out var corridor);

            CurrentCorridor = corridor;
            CorridorPosition = CurrentRoom == corridor.FirstRoom
                ? -1
                : DungeonCorridor.TileCount;
        }
        else
        {
            bool enteredRoom = targetRoom != CurrentRoom;
            bool firstVisit = !targetRoom.IsVisited;

            CurrentRoom = targetRoom;
            CurrentCorridor = null;
            CorridorPosition = -1;

            CurrentRoom.Visit();

            if (firstVisit && UnityEngine.Random.Range(0f, 1f) < scoutingChance)
                ScoutAdjacentRooms();

            if (enteredRoom)
                OnRoomEntered?.Invoke(CurrentRoom);
        }

        OnDungeonChanged?.Invoke();
        return true;
    }

    public bool CanMoveCorridorTile(DungeonCorridor corridor, int tileIndex)
    {
        return corridor != null &&
               corridor == CurrentCorridor &&
               tileIndex >= 0 &&
               tileIndex < DungeonCorridor.TileCount &&
               Math.Abs(tileIndex - CorridorPosition) == 1;
    }

    public bool TryMoveCorridorTile(DungeonCorridor corridor, int tileIndex)
    {
        if (!CanMoveCorridorTile(corridor, tileIndex))
            return false;

        CorridorPosition = tileIndex;
        corridor.Visit(tileIndex);

        AdvanceTime(1);
        OnDungeonChanged?.Invoke();

        return true;
    }

    private void ScoutAdjacentRooms()
    {
        foreach (DungeonRoom room in CurrentRoom.ConnectedRooms)
            room.Discover();
    }

    public void AdvanceTime(int amount)
    {
        if (CurrentDungeon == null || amount <= 0)
            return;

        DungeonTime += amount;
        OnDungeonTimeChanged?.Invoke(DungeonTime);
    }
}

