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

        roomTypeText.color = Color.white;
        roomTypeText.raycastTarget = false;
        roomTypeText.enableAutoSizing = true;
        roomTypeText.fontSizeMin = 7f;
        roomTypeText.fontSizeMax = 18f;

        RectTransform label = roomTypeText.rectTransform;
        label.anchorMin = Vector2.zero;
        label.anchorMax = Vector2.one;
        label.offsetMin = new Vector2(2f, 2f);
        label.offsetMax = new Vector2(-2f, -2f);
    }

    public void UpdateRoom(bool isCurrent, bool canMove)
    {
        roomTypeText.text = Room.IsDiscovered ? Room.RoomType.ToString() : "?";
        button.interactable = canMove;

        if (isCurrent)
            background.color = currentColor;
        else if (canMove)
            background.color = new Color32(65, 108, 101, 255);
        else if (Room.IsVisited)
            background.color = visitedColor;
        else
            background.color = defaultColor;
    }

    private void OnClicked()
    {
        onClick?.Invoke(Room);
    }
}
