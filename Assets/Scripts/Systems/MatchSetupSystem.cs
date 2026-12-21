using System.Collections.Generic;
using UnityEngine;

public class MatchSetupSystem : MonoBehaviour
{
    [SerializeField] private CardSystem cardSystem;
    [SerializeField] private DeckSystem deckSystem;
    [SerializeField] private DungeonSystem dungeonSystem;
    [SerializeField] private MatchResultSystem matchResultSystem;
    [SerializeField] private RewardSystem rewardSystem;

    [SerializeField] private HeroData heroData;
    [SerializeField] private PerkData perkData;

    [SerializeField] private List<EnemyData> enemyDatas;
    [SerializeField] private List<EnemyData> eliteEnemyDatas;

    [SerializeField] private GameObject mapUI;
    public IReadOnlyList<EnemyData> EnemyDatas { get; private set; }

    private void OnEnable()
    {
        dungeonSystem.OnRoomEntered += OnRoomEntered;
        matchResultSystem.OnVictory += OnVictory;
        rewardSystem.OnRewardChanged += OnRewardChanged;
    }
    private void OnDisable()
    {
        dungeonSystem.OnRoomEntered -= OnRoomEntered;
        matchResultSystem.OnVictory -= OnVictory;
        rewardSystem.OnRewardChanged += OnRewardChanged;
    }
    private void Start()
    {
        HeroSystem.Instance.Setup(heroData);

        deckSystem.Setup(heroData.Deck);

        PerkSystem.Instance.AddPerk(new Perk(perkData));

        matchResultSystem.SetCombatUIActive(false);
    }
    private void OnRoomEntered(DungeonRoom room)
    {
        if (room.IsCleared)
            return;

        if (room.RoomType == DungeonRoomType.Combat)
            StartMatch(enemyDatas);
        else if (room.RoomType == DungeonRoomType.Elite)
            StartMatch(eliteEnemyDatas);
    }

    private void StartMatch(List<EnemyData> enemies)
    {
        if (enemies == null || enemies.Count == 0)
            return;

        EnemyDatas = enemies;

        dungeonSystem.SetMovementLocked(true);

        mapUI.SetActive(false);

        matchResultSystem.BeginMatch();

        EnemySystem.Instance.Setup(enemies);
        cardSystem.Setup(deckSystem.OriginalDeck);

        RefillManaGA refillManaGA = new();

        ActionSystem.Instance.Perform(refillManaGA, () =>
        {
            DrawCardGA drawCardGA = new(5);
            ActionSystem.Instance.Perform(drawCardGA);
        });
    }

    private void OnVictory()
    {
        dungeonSystem.CurrentRoom.MarkCleared();
    }
    private void OnRewardChanged()
    {
        if (rewardSystem.CurrentReward != null)
            return;

        dungeonSystem.SetMovementLocked(false);

        mapUI.SetActive(true);
    }
}
