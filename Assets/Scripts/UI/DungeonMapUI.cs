using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DungeonMapUI : MonoBehaviour
{
    [SerializeField] private DungeonSystem dungeonSystem;
    [SerializeField] private RectTransform roomsRoot;
    [SerializeField] private DungeonRoomUI roomUIPrefab;

    [SerializeField] private float roomSpacing = 120f;

    private readonly List<DungeonRoomUI> roomUIs = new();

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

        foreach (var room in displayedFloor.Rooms)
        {
            DungeonRoomUI roomUI = Instantiate(roomUIPrefab, roomsRoot);

            roomUI.Setup(room, OnRoomClicked);

            RectTransform rect = (RectTransform)roomUI.transform;

            rect.anchoredPosition = (Vector2)room.Position * roomSpacing;

            roomUIs.Add(roomUI);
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

        roomUIs.Clear();
    }
}
