using UnityEngine.Localization.Components;
using DG.Tweening;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;

public class RadioText : BaseText<RadioData>, IVisible
{
    private Tween fadeTween;
    private Tween typeTween;
    private Color originColor;
    private LocalizeStringEvent localizeEvent;

    private bool isShow;
    
    [Header("FadeTime")]
    [SerializeField] [Range(0,2)] private float fadeInDuration = 1.5f;
    [SerializeField] [Range(0,2)] private float fadeOutDuration = 1.5f;
    [Space]
    [SerializeField] private float charInterval = 0.05f;
    
    public bool IsShow => isShow;
    
    protected override void Awake()
    {
        base.Awake();
        originColor = text.color;
        localizeEvent = text.GetComponent<LocalizeStringEvent>();
        localizeEvent.OnUpdateString.AddListener(Display);
    }

    private void OnDestroy()
    {
        localizeEvent.OnUpdateString.RemoveListener(Display);
    }

    protected override string Format(RadioData data)
    {
        return data.messageKey;
    }

    public override void SetText(RadioData data)
    {
        localizeEvent.StringReference.SetReference(Local.RADIO_TABLE, Format(data));
    }

    public async UniTask Play(RadioData data, CancellationToken cancellationToken)
    {
        fadeTween?.Kill();
        typeTween?.Kill();

        isShow = true;
        gameObject.SetActive(true);
        text.color = originColor;

        SetText(data);
        text.ForceMeshUpdate();
        text.maxVisibleCharacters = 0;

        int overflowStartIndex = text.firstOverflowCharacterIndex;
        int visibleCount = overflowStartIndex >= 0 ? overflowStartIndex : text.textInfo.characterCount;

        Tween tween = text.DOTyping(charInterval, 0, visibleCount);
        typeTween = tween;

        await UniTask.WaitWhile(() => tween.IsActive(), cancellationToken: cancellationToken);
    }
    
    public void Show()
    {
        fadeTween?.Kill();
        typeTween?.Kill();
        isShow = true;
        gameObject.SetActive(true);
        text.maxVisibleCharacters = int.MaxValue;
        fadeTween = text.DOColor(originColor, fadeInDuration).SetLink(gameObject);
    }

    public void Hide()
    {
        fadeTween?.Kill();
        typeTween?.Kill();
        isShow = false;
        fadeTween = text.DOColor(Color.clear, fadeOutDuration).OnComplete(() => gameObject.SetActive(false)).SetLink(gameObject);
    }
}
