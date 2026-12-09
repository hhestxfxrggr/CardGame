using UnityEngine;
using System.Collections.Generic;

public class TestSystem : MonoBehaviour
{
    [SerializeField] private DungeonGenerator dungeonGenerator;
    [SerializeField] private DungeonSystem dungeonSystem;

    private void Start()
    {
        Dungeon dungeon = dungeonGenerator.Generate();

        dungeonSystem.Setup(dungeon);
    }

}
