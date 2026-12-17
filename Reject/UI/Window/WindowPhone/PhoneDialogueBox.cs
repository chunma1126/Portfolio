using Cysharp.Threading.Tasks;
using System.Threading;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class PhoneDialogueBox : MonoBehaviour,IRectTransform
{
    private RectTransform rectTransform;
    
    private TextMeshProUGUI text;
    private CanvasGroup canvasGroup;
    private TextShakeAnimation shake;
    
    private Tween expandTween;
    private Tween typingTween;
    private Tween fadeTween;

    private float baseHeight;
    private float fadeWidth;

    [Header("Expand")]
    [SerializeField] private float expandDuration = 0.5f;
    [SerializeField] private Ease expandEase = Ease.OutQuad;
    
    [Header("Fade")]
    [SerializeField] private float fadeDuration = 0.3f;
    
    [Header("Text")]
    [SerializeField] private float typingWait = 0.05f;
    [SerializeField] private float padding = 15;

    [Header("Sound")]
    [SerializeField] private SFXPlayer showTextSound;
    
    public RectTransform RectTransform
    {
        get
        {
            return rectTransform ??= transform as RectTransform;
        }
    }
    
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        text = GetComponentInChildren<TextMeshProUGUI>();
        shake = text.GetComponent<TextShakeAnimation>();
        baseHeight = RectTransform.sizeDelta.y;

        Image image = GetComponent<Image>();
        fadeWidth = image.sprite.border.z / image.pixelsPerUnit;

        text.rectTransform.offsetMin = new Vector2(padding, text.rectTransform.offsetMin.y);
        text.rectTransform.offsetMax = new Vector2(-padding, text.rectTransform.offsetMax.y);
    }
    
    private void Start()
    {
        canvasGroup.alpha = 0;
        ResetBox();
    }
                
    private Vector2 CalculateTargetSize(string message)
    {
        text.SetText(message);
        text.ForceMeshUpdate();
        Vector2 preferred = text.GetPreferredValues();
        text.SetText(string.Empty);
        text.ForceMeshUpdate();

        return new Vector2(preferred.x + padding + fadeWidth,Mathf.Max(baseHeight, preferred.y - text.rectTransform.sizeDelta.y));
    }
    
    private void KillTween()
    {
        expandTween?.Kill();
        typingTween?.Kill();
        fadeTween?.Kill();
        showTextSound.Stop();
    }
            
    public void ResetBox()
    {
        KillTween();
        shake.SetActive(false);
        
        RectTransform.sizeDelta = new Vector2(0, baseHeight);
        text.SetText(string.Empty);
    }
    
    public async UniTask PlayAsync(string sentence, CancellationToken token)
    {
        canvasGroup.alpha = 1;
        ResetBox();
        
        Vector2 targetSize = CalculateTargetSize(sentence);
        expandTween = RectTransform.DOSizeDelta(targetSize, expandDuration).SetEase(expandEase).SetLink(gameObject);
        await expandTween.ToUniTask(cancellationToken: token);
        
        shake.SetActive(true);
        showTextSound.Play();
        text.SetText(sentence);
        typingTween = text.DOTyping(typingWait).SetLink(gameObject);
        await typingTween.ToUniTask(cancellationToken: token);
        showTextSound.Stop();
    }
    
    public void Complete()
    {
        if (expandTween != null && expandTween.IsActive())
            expandTween.Complete();
        
        if (typingTween != null && typingTween.IsActive())
            typingTween.Complete();
    }

    public async UniTask HideAsync(CancellationToken token)
    {
        shake.SetActive(false);
        
        fadeTween = canvasGroup.DOFade(0f, fadeDuration).SetLink(gameObject);
        await fadeTween.ToUniTask(cancellationToken: token);
    }

    public void Hide()
    {
        if (!gameObject.activeSelf)
            return;
        
        KillTween();
        shake.SetActive(false);
    }
}