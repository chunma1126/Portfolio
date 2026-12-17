using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class PlayerInventoryBoxPanel : MonoBehaviour
{
    private ItemFieldSO currentItem;

    [SerializeField] private Image itemImage;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private LocalizeStringEvent itemCountText;
    [SerializeField] private TextMeshProUGUI itemDescriptionText;

    private void Awake()
    {
        LocalizationSettings.SelectedLocaleChanged += HandleLocaleChanged;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -= HandleLocaleChanged;
    }

    private void HandleLocaleChanged(Locale locale)
    {
        if (currentItem == null)
            return;

        itemNameText.SetText(currentItem.LocalizedName);
    }

    private void SetIcon(Sprite itemIcon)
    {
        itemImage.sprite = itemIcon;
        itemImage.color = itemIcon == null ? Color.clear : Color.white;
    }
    
    private void SetCount(int count)
    {
        itemCountText.StringReference.Arguments = new object[] { count };
        itemCountText.RefreshString();
        itemCountText.gameObject.SetActive(count > 0);
    }
    
    public void SetPanel(Sprite itemIcon, string itemName, int itemCount, string itemDescription)
    {
        SetIcon(itemIcon);
        itemNameText.SetText(itemName);
        SetCount(itemCount);
        itemDescriptionText.SetText(itemDescription);
    }
    
    public void SetPanel(ItemFieldSO item, int count)
    {
        currentItem = item;
        if (item == null)
        {
            SetPanel(null, string.Empty, 0, string.Empty);
            return;
        }
            
        SetPanel(item.sprite,item.LocalizedName,count,string.Empty);
    }
}