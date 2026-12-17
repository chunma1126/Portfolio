using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;

public class BodyInspectionTooltip : BaseText<NPCItemPosition>
{
    private Sprite originBackgroundSprite;
    private Color originBackgroundColor;
    private Color originTextColor;

    [SerializeField] private float padding = 10;

    [Header("State")]
    [SerializeField] private Image background;
    [SerializeField] private Sprite selectedSprite;
    [SerializeField] private Color selectedTextColor = Color.yellow;
    [SerializeField] private Color submittedTextColor = Color.gray;

    protected override void Awake()
    {
        base.Awake();
        originBackgroundSprite = background.sprite;
        originBackgroundColor = background.color;
        originTextColor = text.color;
    }

    protected override string Format(NPCItemPosition data)
    {
        var localString = LocalizationSettings.StringDatabase.GetLocalizedString(Local.BODY_INSPECTION_WINDOW_TABLE,data.ToString().ToUpper());
        return localString;
    }
    
    protected override void Display(string value)
    {
        base.Display(value);
        RectTransform rectTransform = (RectTransform)transform;
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, text.GetPreferredValues(value).x + padding * 2);
    }
    
    public void SetText(ItemFieldSO itemFieldSo)
    {
        Display(itemFieldSo.LocalizedName);
    }

    public void SetState(bool isSelected, bool isSubmitted)
    {
        bool isSelectedLook = isSelected && !isSubmitted;
        background.sprite = isSelectedLook ? selectedSprite : originBackgroundSprite;
        background.color = isSelectedLook ? Color.white : originBackgroundColor;

        if (isSubmitted)
            text.color = submittedTextColor;
        else
            text.color = isSelectedLook ? selectedTextColor : originTextColor;
    }
}