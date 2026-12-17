using System.Collections.Generic;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
using System;
using Utils;

public class ManualFolder : MonitorButton,IRectTransform,IVisible
{
    private float originHeight;
    
    private Sprite originFolderSprite;
    private Tween scaleTween;
    private RectTransform rectTransform;
    private RectTransform verticalLayoutGroupRectTransform;
    private List<ManualSubFolder> subFolders;
    
    private Counter noContentCounter;
    private SFXPlayer selectSound;

    [SerializeField] private float activeDuration;
    
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private LocalizeStringEvent folderNameLocal;
    
    [SerializeField] private Sprite activeFolderSprite;

    [Header("Sub Folders")]
    [SerializeField] private ManualSubFolder subFolderPrefab;
    [SerializeField] private RectTransform subFolderParent;
    
    public RectTransform RectTransform
    {
        get
        {
            rectTransform ??= transform.parent as RectTransform;
            return rectTransform;
        }
    }
    public bool IsShow { get; private set; }
    public event Action OnShowEvent;
    
    private void Awake()
    {
        originHeight = RectTransform.sizeDelta.y;
        originFolderSprite = iconImage.sprite;
        verticalLayoutGroupRectTransform = GetComponentInParent<VerticalLayoutGroup>().transform as RectTransform;
    }

    protected override void OnDestroy()
    {
        foreach (var subFolder in subFolders)
        {
            subFolder.OnShowEvent -= HandleOtherSubFoldrHide;
        }
        base.OnDestroy();
    }
    
    private void HandleOtherSubFoldrHide()
    {
        foreach (var item in subFolders)
            item.Hide();
    }
            
    protected override void OnClick()
    {
        IsShow = !IsShow;
        if (IsShow)
        {
            OnShowEvent?.Invoke();
            Show();
        }
        else
        {
            selectSound.Play();
            Hide();
        }
    }
        
    public void Init(string folderName,int day,Dictionary<string,List<ManualLine>> folders,ISetManualLineList setManualLine,SFXPlayer selectSound)
    {
        this.selectSound = selectSound;
        folderNameLocal.StringReference.SetReference(Local.MANUAL_TABLE, folderName);
        subFolders = new List<ManualSubFolder>();
        noContentCounter = new Counter();
        foreach (var item in folders)
        {
            var newSubFoldr = Instantiate(subFolderPrefab, subFolderParent);
            newSubFoldr.Init(folderName,item.Key,day,item.Value,setManualLine, noContentCounter.Increase,selectSound);
            newSubFoldr.OnShowEvent += HandleOtherSubFoldrHide;
            
            subFolders.Add(newSubFoldr);
        }
        
        if (noContentCounter.Count >= subFolders.Count)
            RectTransform.gameObject.SetActive(false);
    }
    
    public void Show()
    {
        foreach (var item in subFolders)
        {
            if (item.gameObject.activeSelf)
            {
                item.OnPointerClick(null);
                break;
            }
        }
        
        backgroundImage.color = backgroundImage.color.CreateAlpha1Color();
        iconImage.sprite = activeFolderSprite;
        
        scaleTween?.Kill();
        scaleTween = RectTransform.DOSizeDelta(new Vector2(RectTransform.sizeDelta.x,originHeight + subFolderParent.sizeDelta.y), activeDuration)
            .OnUpdate(()=> LayoutRebuilder.MarkLayoutForRebuild(verticalLayoutGroupRectTransform)).SetLink(gameObject);
    }
    
    public void Hide()
    {
        HandleOtherSubFoldrHide();
        
        backgroundImage.color = backgroundImage.color.CreateAlpha0Color();
        iconImage.sprite = originFolderSprite;
        
        scaleTween?.Kill();
        scaleTween = RectTransform.DOSizeDelta(new Vector2(RectTransform.sizeDelta.x,originHeight), activeDuration)
            .OnUpdate(()=> LayoutRebuilder.MarkLayoutForRebuild(verticalLayoutGroupRectTransform)).SetLink(gameObject);
    }
}