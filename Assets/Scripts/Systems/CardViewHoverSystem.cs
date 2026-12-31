using UnityEngine;
using DG.Tweening;

public class CardViewHoverSystem : Singleton<CardViewHoverSystem>
{
    [SerializeField] private CardView cardViewHover;
    [SerializeField] private Transform targetingPoint;
    [SerializeField] private float time = 0.15f;
    public static CardViewHoverSystem Instance { get; private set; }
    public Vector3 TargetingPosition => targetingPoint.position;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Show(Card card, Vector3 pos)
    {
        cardViewHover.gameObject.SetActive(true);
        cardViewHover.Setup(card);
        cardViewHover.transform.position = pos;
    }

    public void Hide()
    {
        cardViewHover.transform.DOKill();
        cardViewHover.gameObject.SetActive(false);
    }

    public Transform ShowTargeting(Card card, Vector3 startPos)
    {
        Show(card, startPos);

        Transform hoverTransform = cardViewHover.transform;

        hoverTransform.DOMove(targetingPoint.position, time).SetEase(Ease.OutCubic);

        return hoverTransform;
    }
}
