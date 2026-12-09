using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DungeonRoomUI : MonoBehaviour
{
    [SerializeField] private TMP_Text roomTypeText;
    [SerializeField] private Image background;
    [SerializeField] private Button button;

    [Header("Color")]
    [SerializeField] private Color currentColor;
    [SerializeField] private Color visitedColor;
    [SerializeField] private Color defaultColor;

    public DungeonRoom Room { get; private set; }

    private Action<DungeonRoom> onClick;

    private void Awake()
    {
        button.onClick.AddListener(OnClicked);
    }

    public void Setup(DungeonRoom room, Action<DungeonRoom> onClick)
    {
        Room = room;
        this.onClick = onClick;

        roomTypeText.text = room.RoomType.ToString();
    }

    public void UpdateRoom(bool isCurrent, bool canMove)
    {
        gameObject.SetActive(Room.IsDiscovered);

        button.interactable = canMove && !isCurrent;

        if (isCurrent)
        {
            background.color = currentColor;
        }
        else if (Room.IsVisited)
        {
            background.color = visitedColor;
        }
        else
        {
            background.color = defaultColor;
        }
    }

    private void OnClicked()
    {
        onClick?.Invoke(Room);
    }
}
