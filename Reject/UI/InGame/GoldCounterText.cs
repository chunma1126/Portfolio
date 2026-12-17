using Cysharp.Text;
using DG.Tweening;
using UnityEngine;
using VContainer;
using TMPro;

public class GoldCounterText : MonoBehaviour
{
    private const string MONEY_FORMAT = "{0:N0}";

    private float decreaseTextPositionY;
    private TextMeshProUGUI text;
    private Sequence decreaseSequence;

    [Inject] private MoneyData moneyData;
    [Inject] private TitlePhase titlePhase;

    [SerializeField] private TextMeshProUGUI moneyText;

    [Header("Decrease effect")]
    [SerializeField] private TextMeshProUGUI decreaseText;
    [SerializeField] private float decreaseMoveDistance = 5f;
    [SerializeField] [Range(0,2)] private float decreaseShowDuration = 0.15f;
    [SerializeField] [Range(0,2)] private float decreaseHoldDuration = 1.1f;
    [SerializeField] [Range(0,2)] private float decreaseHideDuration = 0.3f;

    private void Awake()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
        decreaseTextPositionY = decreaseText.rectTransform.anchoredPosition.y;
        decreaseText.alpha = 0;
        titlePhase.OnStateChanged += HandleTitleStateChanged;
    }

    private void Start()
    {
        moneyData.OnChanged += HandleOnChanged;
        moneyData.OnDecreased += HandleOnDecreased;
        HandleOnChanged();
    }

    private void OnDestroy()
    {
        moneyData.OnChanged -= HandleOnChanged;
        moneyData.OnDecreased -= HandleOnDecreased;
        titlePhase.OnStateChanged -= HandleTitleStateChanged;
    }

    private void HandleOnChanged()
    {
        text.SetTextFormat(MONEY_FORMAT, moneyData.NetWorth);
        moneyText.SetTextFormat(MONEY_FORMAT, moneyData.Money);
        moneyText.gameObject.SetActive(moneyData.Money > 0);
    }

    private void HandleOnDecreased(int amount)
    {
        RectTransform decreaseTrm = decreaseText.rectTransform;
        float hidePositionY = decreaseTextPositionY - decreaseMoveDistance;

        decreaseSequence?.Kill();
        decreaseText.SetTextFormat(MONEY_FORMAT, -amount);
        decreaseText.alpha = 0;
        decreaseTrm.anchoredPosition = new Vector2(decreaseTrm.anchoredPosition.x, hidePositionY);

        decreaseSequence = DOTween.Sequence();
        decreaseSequence.Append(decreaseText.DOFade(1, decreaseShowDuration));
        decreaseSequence.Join(decreaseTrm.DOAnchorPosY(decreaseTextPositionY, decreaseShowDuration));
        decreaseSequence.AppendInterval(decreaseHoldDuration);
        decreaseSequence.Append(decreaseText.DOFade(0, decreaseHideDuration));
        decreaseSequence.Join(decreaseTrm.DOAnchorPosY(hidePositionY, decreaseHideDuration));
        decreaseSequence.SetLink(gameObject);
    }

    private void HandleTitleStateChanged(bool isTitle)
    {
        gameObject.SetActive(!isTitle);
    }
}