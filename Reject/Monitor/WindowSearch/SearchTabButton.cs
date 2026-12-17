using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.Localization.Components;
using UnityEngine.EventSystems;

public class SearchTabButton : MonitorButton,IVisible,IPointerEnterHandler
{
    private string tabKey;
    private Sprite tabButtonOriginSprite;
    private WindowSearchContentPanel contentPanel;
    private List<SearchLineInfo> lineInfos;
        
    [SerializeField] private LocalizeStringEvent tabText;
    [SerializeField] private Image tabButtonImage;
    [SerializeField] private Sprite tabButtonPressSprite;
    
    public event Action OnOtherButtonHideEvent;
    public event Action<string> OnHoverEvent;
    public bool IsShow { get; private set; }
    
    private void Awake()
    {
        tabButtonOriginSprite = tabButtonImage.sprite;
    }
        
    protected override void OnClick()
    {
        OnOtherButtonHideEvent?.Invoke();
        Show();
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        OnHoverEvent?.Invoke(tabKey);
    }

    public void Init(string key, List<SearchLineInfo> lines, WindowSearchContentPanel panel)
    {
        tabKey = key;
        lineInfos = lines;
        contentPanel = panel;
        tabText.SetEntry(key);
    }
    
    public void Show()
    {
        IsShow = true;
        tabButtonImage.sprite = tabButtonPressSprite;
        
        contentPanel.ShowTab(tabKey, lineInfos);
    }
    
    public void Hide()
    {
        IsShow = false;
        tabButtonImage.sprite = tabButtonOriginSprite;
    }
}