using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct RoomWeight
{
    public DungeonRoomType RoomType;
    [Min(0)] public int Weight;
}

[CreateAssetMenu(menuName = "Data/DungeonFloor")]
public class DungeonFloorData : ScriptableObject
{
    [field: SerializeField, Min(2)] public int RoomCount { get; private set; } = 15;
    [field: SerializeField, Range(0f, 1f)] public float ExtraConnectionChance { get; private set; } = 0.2f;
    [field: SerializeField] public List<RoomWeight> RoomWeights { get; private set; } = new();
}
