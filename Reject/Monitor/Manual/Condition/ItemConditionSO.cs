using UnityEngine;

[CreateAssetMenu(fileName = "ItemCondition", menuName = MenuNameHelper.MANUAL_CONDITION + "/ItemCondition")]
public class ItemConditionSO : ManualConditionSO
{
    [SerializeField] private NPCItemCategory itemType;
    [SerializeField] private bool isProhibited;

    public override bool IsRelevant(InspectionFieldSO field, NPCData npcData)
    {
        return field is ItemFieldSO itemField && itemField.Value == itemType;
    }

    public override bool IsSatisfied(NPCData npcData)
    {
        return npcData.npcItemInventory.HasItem(itemType) != isProhibited;
    }
}
