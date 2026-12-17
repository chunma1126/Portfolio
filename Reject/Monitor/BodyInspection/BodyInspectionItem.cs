using UnityEngine.Localization.Components;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;
using System;

public class BodyInspectionItem : MonoBehaviour,IPointerClickHandler,IVisible
{
    private const string SELECTED_KEY = "SELECTED";
    private const string SUBMITTED_KEY = "SUBMITTED";

    private Tween filterTween;
    private event Action OnHideOtherButtonCallback;
    private event Action OnPublishItemEventCallback;
    
    [Header("FilterImage info")]
    [SerializeField] private Image filterImage;
    [SerializeField] private float filterTransparent;
    [SerializeField] private float filterDuration;
    
    [Header("State info")]
    [SerializeField] private Image itemStateImage;
    [SerializeField] private Sprite confiscateSprite;
    [SerializeField] private LocalizeStringEvent stateText;
    
    [Header("Item info")]
    [SerializeField] private Image itemImage;
    [SerializeField] private LocalizeStringEvent itemNameText;
        
    public bool IsShow { get; set; }
    public bool IsConfiscate { get; set; }
        
    private void OnDestroy()
    {
        OnHideOtherButtonCallback = null;
        OnPublishItemEventCallback = null;
    }

    private void SetStateText(string key)
    {
        stateText.StringReference.SetReference(Local.BODY_INSPECTION_WINDOW_TABLE, key);
        stateText.gameObject.SetActive(true);
    }

    public void Init(string itemName, Sprite itemSprite,Action hideOtherButtonCallback ,Action itemEventCallback)
    {
        itemNameText.StringReference.SetReference(Local.ITEM_TABLE, itemName);
        itemImage.sprite = itemSprite;
        OnHideOtherButtonCallback += hideOtherButtonCallback;
        OnPublishItemEventCallback += itemEventCallback;
        
        OnPointerClick(null);
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Show();
        OnPublishItemEventCallback.Invoke();
    }
    
    public void Show()
    {
        OnHideOtherButtonCallback.Invoke();
        IsShow = true;
        filterTween?.Kill();
        filterTween = filterImage.DOFade(0,filterDuration).SetLink(gameObject);
        
        if(!IsConfiscate)
            SetStateText(SELECTED_KEY);
    }
    
    public void Hide()
    {
        IsShow = false;
        filterTween?.Kill();
        filterTween = filterImage.DOFade(filterTransparent,filterDuration).SetLink(gameObject);
        
        if(!IsConfiscate)
            stateText.gameObject.SetActive(false);
    }
    
    public void Confiscate()
    {
        IsConfiscate = true;
        itemStateImage.sprite = confiscateSprite;
        SetStateText(SUBMITTED_KEY);
    }
}