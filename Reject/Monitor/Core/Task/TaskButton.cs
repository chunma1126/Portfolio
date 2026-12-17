using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine;
using System;
using TMPro;

public class TaskButton : MonitorButton,IVisible
{
    private IMonitorWindow monitorWindow;
    private Action OnAllHide;
    private float baseWidth;
    private LocalizedString windowName;

    [SerializeField] private Image buttonImage;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite pressedSprite;

    [SerializeField] private float maxWidth;
    
    public bool IsShow { get; private set; }
    public event Action<bool> OnShowChanged;
    public event Action OnDestroyed;

    protected override void OnDestroy()
    {
        OnDestroyed?.Invoke();
        if (windowName != null)
            windowName.StringChanged -= SetButtonSize;
        base.OnDestroy();
    }

    protected override void OnClick()
    {
        if (monitorWindow.IsMinimized)
        {
            monitorWindow.Restore();
            return;
        }

        if (IsShow)
            monitorWindow.Minimize();
        else
            monitorWindow.Focus();
    }

    private void HandleMinimizedChanged(bool minimized)
    {
        if (minimized)
            Hide();
        else
            Show();
    }
    
    private void SetButtonSize(string buttonName)
    {
        var text = GetComponentInChildren<TextMeshProUGUI>();
        text.text = buttonName;
        text.ForceMeshUpdate();
        RectTransform rect = (transform as RectTransform);
        rect.sizeDelta = new Vector2(Mathf.Min(baseWidth + Mathf.Min(maxWidth,text.preferredWidth), maxWidth), rect.sizeDelta.y);
    }

    public void Click()
    {
        OnClick();
    }

    public void Init(IMonitorWindow window,Action onAllHide)
    {
        monitorWindow = window;
        OnAllHide = onAllHide;

        monitorWindow.OnMinimizedChanged += HandleMinimizedChanged;
        monitorWindow.OnFocused += Show;

        baseWidth = ((RectTransform)transform).sizeDelta.x;
        windowName = new LocalizedString(Local.MONITOR_CANVAS_TABLE, window.WindowName);
        windowName.StringChanged += SetButtonSize;
        Show();
    }

    public void Show()
    {
        OnAllHide?.Invoke();

        IsShow = true;
        buttonImage.sprite = pressedSprite;
        monitorWindow.RectTransform.SetAsLastSibling();
        OnShowChanged?.Invoke(true);
    }

    public void Hide()
    {
        IsShow = false;
        buttonImage.sprite = defaultSprite;
        OnShowChanged?.Invoke(false);
    }
}
