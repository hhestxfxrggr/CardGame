using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DungeonMapUI : MonoBehaviour
{
    [SerializeField] private DungeonSystem dungeonSystem;
    [SerializeField] private RectTransform roomsRoot;
    [SerializeField] private DungeonRoomUI roomUIPrefab;

    [SerializeField] private float roomSpacing = 120f;

    private readonly List<DungeonRoomUI> roomUIs = new();
    private readonly Dictionary<DungeonCorridor, Button[]> corridorUIs = new();

    private DungeonFloor displayedFloor;

    private void OnEnable()
    {
        dungeonSystem.OnDungeonChanged += UpdateMapUI;
        UpdateMapUI();
    }

    private void OnDisable()
    {
        dungeonSystem.OnDungeonChanged -= UpdateMapUI;
    }

    private void CreateMapUI()
    {
        ClearMapUI();
        displayedFloor = dungeonSystem.CurrentFloor;

        Vector2Int min = displayedFloor.EntranceRoom.Position;
        Vector2Int max = min;

        foreach (DungeonRoom room in displayedFloor.Rooms)
        {
            min = Vector2Int.Min(min, room.Position);
            max = Vector2Int.Max(max, room.Position);
        }

        Vector2 center = ((Vector2)min + (Vector2)max) * 0.5f;
        Vector2Int gridSize = max - min + Vector2Int.one;
        Vector2 availableSize = roomsRoot.rect.size;

        float spacing = Mathf.Min(roomSpacing, availableSize.x / gridSize.x, availableSize.y / gridSize.y);

        if (spacing <= 0f)
            spacing = roomSpacing;

        foreach (DungeonRoom room in displayedFloor.Rooms)
        {
            foreach (DungeonRoom neighbor in room.ConnectedRooms)
            {
                room.TryGetCorridor(neighbor, out var corridor);

                if (room == corridor.FirstRoom)
                    CreateCorridorUI(corridor, center, spacing);
            }
        }

        foreach (var room in displayedFloor.Rooms)
        {
            DungeonRoomUI roomUI = Instantiate(roomUIPrefab, roomsRoot);

            roomUI.Setup(room, OnRoomClicked);

            RectTransform rect = (RectTransform)roomUI.transform;

            rect.anchoredPosition = (Vector2)room.Position * roomSpacing;

            roomUIs.Add(roomUI);
        }
    }

    private void CreateCorridorUI(DungeonCorridor corridor, Vector2 center, float spacing)
    {
        var tiles = new Button[DungeonCorridor.TileCount];

        Vector2 start = ((Vector2)corridor.FirstRoom.Position - center) * spacing;
        Vector2 end = ((Vector2)corridor.LastRoom.Position - center) * spacing;

        for (int i = 0; i < tiles.Length; i++)
        {
            GameObject tile = new($"Corridor {corridor.FirstRoom.Id}-{corridor.LastRoom.Id} / {i + 1}", typeof(RectTransform), typeof(Image), typeof(Button));

            tile.layer = roomsRoot.gameObject.layer;

            RectTransform rect = (RectTransform)tile.transform;
            rect.SetParent(roomsRoot, false);

            float progress = Mathf.Lerp(0.29f, 0.71f, i / (float)(tiles.Length - 1));
            rect.anchoredPosition = Vector2.Lerp(start, end, progress);
            rect.sizeDelta = Vector2.one * (spacing * 0.115f);

            Button button = tile.GetComponent<Button>();
            button.targetGraphic = tile.GetComponent<Image>();
            button.transition = Selectable.Transition.None;

            int tileIndex = i;
            button.onClick.AddListener(() => dungeonSystem.TryMoveCorridorTile(corridor, tileIndex));

            tiles[i] = button;
        }

        corridorUIs.Add(corridor, tiles);
    }

    private void UpdateMapUI()
    {
        if (dungeonSystem.CurrentFloor == null)
            return;

        if (displayedFloor != dungeonSystem.CurrentFloor)
            CreateMapUI();

        bool isInRoom = dungeonSystem.CurrentCorridor == null ||
                         dungeonSystem.CorridorPosition == -1 ||
                         dungeonSystem.CorridorPosition == DungeonCorridor.TileCount;


        foreach (var roomUI in roomUIs)
        {
            DungeonRoom room = roomUI.Room;

            roomUI.UpdateRoom(isInRoom && room == dungeonSystem.CurrentRoom, dungeonSystem.CanMoveRoom(room));
        }

        foreach (var entry in corridorUIs)
        {
            DungeonCorridor corridor = entry.Key;
            bool isActive = corridor == dungeonSystem.CurrentCorridor;

            for (int i = 0; i < entry.Value.Length; i++)
            {
                Button tile = entry.Value[i];
                tile.interactable = dungeonSystem.CanMoveCorridorTile(corridor, i);

                if (isActive && i == dungeonSystem.CorridorPosition)
                    tile.image.color = new Color32(245, 182, 92, 255);
                else if (tile.interactable)
                    tile.image.color = new Color32(105, 166, 157, 255);
                else if (corridor.IsVisited(i))
                    tile.image.color = new Color32(127, 111, 92, 255);
                else
                    tile.image.color = new Color32(68, 62, 58, 255);
            }
        }
    }

    private void OnRoomClicked(DungeonRoom room)
    {
        dungeonSystem.TryMoveRoom(room);
    }

    private void ClearMapUI()
    {
        foreach (var roomUI in roomUIs)
        {
            roomUI.gameObject.SetActive(false);
            Destroy(roomUI.gameObject);
        }

        foreach (Button[] tiles in corridorUIs.Values)
        {
            foreach (Button tile in tiles)
            {
                tile.gameObject.SetActive(false);
                Destroy(tile.gameObject);
            }
        }

        roomUIs.Clear();
        corridorUIs.Clear();
    }
}
