using DG.Tweening;
using UnityEngine;
using TMPro;

public class SettingTabButton : ButtonBase,IVisible
{
    private Tween sizeTween;
    private Tween colorTween;
    private TextMeshProUGUI text;
    
    [SerializeField] private bool isDefault = false;
    
    [Header("Origin")]
    [SerializeField] private float originTextSize;
    [SerializeField] private Color originTextColor;
    [Header("Focus")]
    [SerializeField] private float focusTextSize;
    [SerializeField] private Color focusTextColor;
    [SerializeField] [Range(0,1)] private float duration;
    
    [Space]
    [SerializeField] private GameObject tab;
    [SerializeField] private GameObject titleBar;
    
    public bool IsShow { get; private set; } = false;

    protected override void Awake()
    {
        base.Awake();
        text = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        if (isDefault)
        {
            text.fontSize = focusTextSize; 
            text.color = focusTextColor;
            button.onClick.Invoke();
            return;
        }
        text.fontSize = originTextSize;
        text.color = originTextColor;
    }

    private void PlayTween(float targetSize, Color targetColor)
    {
        sizeTween?.Kill();
        colorTween?.Kill();
        sizeTween = DOVirtual.Float(text.fontSize, targetSize, duration, x => text.fontSize = x).SetLink(gameObject);
        colorTween = text.DOColor(targetColor, duration).SetLink(gameObject);
    }

    public override void OnClick()
    {
        Show();
    }
        
    public void Show()
    {
        IsShow = true;
        tab.SetActive(true);
        titleBar.SetActive(true);

        PlayTween(focusTextSize, focusTextColor);
    }

    public void Hide()
    {
        IsShow = false;
        tab.SetActive(false);
        titleBar.SetActive(false);

        PlayTween(originTextSize, originTextColor);
    }
}