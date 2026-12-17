using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using Cysharp.Text;
using UnityEngine;
using VContainer;
using TMPro;

public class ShoppingItemBuyButton : ButtonBase
{
    private ShoppingItemData data;
    
    [Inject] private InGamePlayerDialogueController playerDialogueController;
    
    [Inject] private MoneyData moneyData;
    [Inject] private PlayerInventory playerInventory;
    [Inject] private TodayShoppingList todayShoppingList;
    
    [SerializeField] private LocalizeStringEvent itemNameText;
    [SerializeField] private TextMeshProUGUI itemPriceText;
    [SerializeField] private Image itemIconImage;
    
    public void SetData(ShoppingItemData data)
    {
        this.data = data;
        
        itemNameText.StringReference.SetReference(Local.ITEM_TABLE,data.itemField.itemName); 
        itemPriceText.SetText(data.itemPrice);
        itemIconImage.sprite = data.itemField.sprite;
    }
     
    public override void OnClick()
    {
        bool canOrder = !todayShoppingList.HasOrdered && moneyData.Money >= data.itemPrice;
        if (!canOrder)
            return;

        moneyData.Money -= data.itemPrice;
        todayShoppingList.Add(data);
        PlayOrderAsync().Forget();
    }
    
    private async UniTaskVoid PlayOrderAsync()
    {
        var windowPhone = GetComponentInParent<WindowPhone>();
        await GetComponentInParent<WindowPhoneChoiceController>().ClearAsync();
        
        var playerLine = LocalizationSettings.StringDatabase.GetLocalizedString(Local.PHONE_TABLE, data.playerOrderDescriptionKey);
        await playerDialogueController.Play(new DialogueContentWrapper(new[] { playerLine }), playerDialogueController.destroyCancellationToken);
            
        var npcLine = LocalizationSettings.StringDatabase.GetLocalizedString(Local.PHONE_TABLE, data.npcReactDescriptionKey);
        windowPhone.PlayDasmas(npcLine, windowPhone.EndConversation);
    }
}