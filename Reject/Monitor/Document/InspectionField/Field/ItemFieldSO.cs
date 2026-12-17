using UnityEngine.Localization.Settings;
using Cysharp.Text;
using UnityEngine;
using System;

[Flags]
public enum ItemInspectionType : byte
{
    None = 0,
    ItemInspection = 1 << 0,   
    BodyInspection = 1 << 1,   
    All = ItemInspection | BodyInspection 
}

public class ItemFieldSO : InspectionFieldSO<NPCItemCategory>
{
    private const string ITEM_CATEGORY_KEY_PREFIX = "ITEM_CATEGORY_";

    public int itemId;
    public string itemName;
    public NPCItemCategory itemCategory;
    public ItemInspectionType inspectionType;
    public Sprite sprite;
    public GameObject prop;
    public int price;
    public bool showOnBoard;
    public bool isStoryItem;
    
    public override string ValueString => itemName;
    public string LocalizedName => LocalizationSettings.StringDatabase.GetLocalizedString(Local.ITEM_TABLE, itemName);
    public string LocalizedCategory => LocalizationSettings.StringDatabase.GetLocalizedString(Local.ITEM_TABLE, ZString.Concat(ITEM_CATEGORY_KEY_PREFIX, Value.ToString().ToUpper()));

    public void Init()
    {
        SetCategory(InspectionCategory.Item);
        SetValue(itemCategory);
    }
    
    public override CheckResult CompareTo(ICheckTarget other, NPCData npcData, out CheckReport report)
    {
        if (other is ItemFieldSO)
        {
            report = default;
            return CheckResult.NoCorrect;
        }

        return base.CompareTo(other, npcData, out report);
    }
    
    public Utf8ValueStringBuilder GetItemInspectionDescription()
    {
        Utf8ValueStringBuilder stringBuilder = ZString.CreateUtf8StringBuilder();
        stringBuilder.Append(LocalizedName);
        stringBuilder.AppendLine();
        stringBuilder.Append(LocalizedCategory);
        stringBuilder.AppendLine();
        /*stringBuilder.Append(ITEM_AMOUNT);
        stringBuilder.AppendLine();*/
        
        //TODO : Test
        stringBuilder.Append(1);
        stringBuilder.AppendLine();
        
        stringBuilder.Append(price);
        stringBuilder.AppendLine();
        stringBuilder.Append('-');
        stringBuilder.AppendLine();

        return stringBuilder;
    }
}