using UnityEngine.Localization.Settings;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class WindowPhoneOpenShoppingButton : ButtonBase
{
    private readonly string[] NPC_DESCRIPTION_KEY_LIST = { "DISMAS_INTRO_001","DISMAS_INTRO_002","DISMAS_INTRO_003"};
    
    [Header("Shopping info")] 
    [SerializeField] private WindowPhoneChoiceHoverHandler shoppingPrefab;
    
    public override void OnClick()
    {
        PlayIntro().Forget();
    }
    
    private string GetRandomIntro()
    {
        return NPC_DESCRIPTION_KEY_LIST[Random.Range(0, NPC_DESCRIPTION_KEY_LIST.Length)];
    }
    
    private async UniTaskVoid PlayIntro()
    {
        var line = LocalizationSettings.StringDatabase.GetLocalizedString(Local.PHONE_TABLE, GetRandomIntro());
        
        var buttonController = GetComponentInParent<WindowPhoneChoiceController>();
        await buttonController.ClearAsync();
        
        var data = await DataManager.GetAllShoppingData();
        GetComponentInParent<WindowPhone>().PlayDasmas(line,()=>
        {
            buttonController.CreateButton(shoppingPrefab,data).Forget();
        });
    }
}