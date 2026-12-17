using System;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class PlayerInventoryBoxItem : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    private Image slotImage;
    private ItemFieldSO itemField;
    private int itemCount;

    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hoverSprite;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI countText;

    public event Action<ItemFieldSO, int> OnHoverEvent;
    
    private void Awake()
    {
        slotImage = GetComponent<Image>();
        LocalizationSettings.SelectedLocaleChanged += HandleLocaleChanged;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -= HandleLocaleChanged;
    }

    private void HandleLocaleChanged(Locale locale)
    {
        if (itemField == null)
            return;

        nameText.SetText(itemField.LocalizedName);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        slotImage.sprite = hoverSprite;
        OnHoverEvent?.Invoke(itemField, itemCount);
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        slotImage.sprite = normalSprite;
        OnHoverEvent?.Invoke(null, 0);
    }

    public void Set(ItemFieldSO item, int count)
    {
        itemField = item;
        itemCount = count;
        iconImage.sprite = item.sprite;
        nameText.SetText(item.LocalizedName);
        countText.SetText("X {0}", count);
    }
}