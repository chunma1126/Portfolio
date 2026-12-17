using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;
using TMPro;
using VContainer;

public class WindowIntro : WindowBase
{
    private readonly UniTaskCompletionSource COMPLETION_SOURCE = new UniTaskCompletionSource();

    private int currentIndex = 0;
    private Tween typingTween;
    
    [Inject] private ScreenWindowManager screenWindowManager;
    
    [SerializeField] private IntroData introData;

    [SerializeField] private Image background;
    [SerializeField] private Image mainImage;
    [SerializeField] private TextMeshProUGUI mainText;
    [SerializeField] private float textInternal;
    
    public UniTask WaitForFinish => COMPLETION_SOURCE.Task;

    public override void Init()
    {
        canvasGroup = GetComponentInChildren<CanvasGroup>();
        
        currentIndex = 0;
        SetData(currentIndex);
    }
        
    private void SetData(int index)
    {
        mainImage.sprite = introData.GetSprite(index);
        mainText.SetText(introData.GetDescription(index));
        typingTween = mainText.DOTyping(textInternal).SetLink(gameObject);
    }

    public void Next()
    {
        if (typingTween.IsActive())
        {
            typingTween.Complete();
            return;
        }
        
        currentIndex++;
        if (currentIndex >= introData.Length)
        {
            screenWindowManager.Close(GetWindowType());
            return;
        }
        SetData(currentIndex);
    }
    
    public override void Hide()
    {
        isShow = false;
        fadeTween?.Kill();

        fadeTween = DOTween.Sequence()
            .Append(canvasGroup.DOFade(0f, hideFadeDuration))
            .AppendInterval(hideDelay)
            .AppendCallback(()=>COMPLETION_SOURCE.TrySetResult())
            .OnComplete(DestroySelf)
            .SetLink(gameObject);
    }
}