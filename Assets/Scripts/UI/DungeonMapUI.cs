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
    private readonly List<(DungeonRoom From, DungeonRoom To, GameObject Line)> connectionLines = new();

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
        CreateConnectionLines();
        
        foreach (var room in displayedFloor.Rooms)
        {
            DungeonRoomUI roomUI = Instantiate(roomUIPrefab, roomsRoot);

            roomUI.Setup(room, OnRoomClicked);

            RectTransform rect = (RectTransform)roomUI.transform;

            rect.anchoredPosition = (Vector2)room.Position * roomSpacing;

            roomUIs.Add(roomUI);
        }
    }

    private void CreateConnectionLines()
    {
        foreach (DungeonRoom room in displayedFloor.Rooms)
        {
            foreach (DungeonRoom neighbor in room.ConnectedRooms)
            {
                if (room.Id >= neighbor.Id)
                    continue;

                GameObject line = new($"Connection {room.Id}-{neighbor.Id}", typeof(RectTransform), typeof(Image));

                line.layer = roomsRoot.gameObject.layer;
                line.transform.SetParent(roomsRoot, false);

                Image image = line.GetComponent<Image>();
                image.color = Color.blue;
                image.raycastTarget = false;

                connectionLines.Add((room, neighbor, line));
            }
        }
    }

    private void UpdateConnectionLines()
    {
        foreach (var connection in connectionLines)
        {
            bool fromDiscovered = connection.From.IsDiscovered;
            bool toDiscovered = connection.To.IsDiscovered;

            if (!fromDiscovered && !toDiscovered)
            {
                connection.Line.SetActive(false);
                continue;
            }

            Vector2 start = (Vector2)connection.From.Position * roomSpacing;
            Vector2 end = (Vector2)connection.To.Position * roomSpacing;
            Vector2 middle = (start + end) * 0.5f;

            if (!fromDiscovered)
                start = middle;

            if (!toDiscovered)
                end = middle;

            Vector2 direction = end - start;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            RectTransform rect = (RectTransform)connection.Line.transform;
            rect.anchoredPosition = (start + end) * 0.5f;
            rect.sizeDelta = new Vector2(direction.magnitude, 20f);
            rect.localRotation = Quaternion.Euler(0f, 0f, angle);

            connection.Line.SetActive(true);
        }
    }

    private void UpdateMapUI()
    {
        if (dungeonSystem.CurrentFloor == null)
            return;

        if (displayedFloor != dungeonSystem.CurrentFloor)
        {
            CreateMapUI();
        }

        DungeonRoom currentRoom = dungeonSystem.CurrentRoom;

        foreach (var roomUI in roomUIs)
        {
            DungeonRoom room = roomUI.Room;

            bool isCurrent = room == currentRoom;

            bool canMove = currentRoom.ConnectedRooms.Contains(room);

            roomUI.UpdateRoom(isCurrent, canMove);
        }

        UpdateConnectionLines();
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

        foreach (var connection in connectionLines)
        {
            connection.Line.SetActive(false);
            Destroy(connection.Line);
        }

        roomUIs.Clear();
        connectionLines.Clear();
    }
}