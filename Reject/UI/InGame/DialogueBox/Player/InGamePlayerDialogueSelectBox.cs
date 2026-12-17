using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;

public class InGamePlayerDialogueSelectBox : InGamePlayerDialogueBox,IPointerClickHandler
{
    private bool isSelectable;
    private Image mainImage;
    private PlayerSelectBoxHover hoverStyleSwitcher;
    
    public event Action<InGamePlayerDialogueSelectBox> OnSelected;
    
    public PlayerSelectBoxHover PlayerSelectBoxHover => hoverStyleSwitcher;

    protected override bool WaitsForInput => false;

    protected override void Awake()
    {
        base.Awake();
        hoverStyleSwitcher = GetComponent<PlayerSelectBoxHover>();
    }
            
    public void SetSelectable(bool value)
    {
        isSelectable = value;
        
        mainImage ??= GetComponent<Image>();
        mainImage.raycastTarget = value;
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isSelectable)
            return;
        
        OnSelected?.Invoke(this);
        hoverStyleSwitcher.OnPointerExit(eventData);
    }
}