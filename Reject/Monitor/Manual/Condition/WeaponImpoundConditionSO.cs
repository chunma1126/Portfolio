using System;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponImpoundCondition", menuName = MenuNameHelper.MANUAL_CONDITION + "/WeaponImpoundCondition")]
public class WeaponImpoundConditionSO : ManualConditionSO
{
    [SerializeField] private int[] gunItemIDs;

    private bool IsAuthorizedGun(ItemFieldSO item, NPCData npcData)
    {
        if (Array.IndexOf(gunItemIDs, item.itemId) < 0)
            return false;

        if (npcData.npcSearchInfo.isGunRequired)
            return true;

        return npcData.HasDocument(DocumentType.WeaponPermit)
               && !npcData.npcDialogueInfo.CheckShouldRejectDocument(DocumentType.WeaponPermit);
    }

    public override bool IsRelevant(InspectionFieldSO field, NPCData npcData)
    {
        return field is ItemFieldSO item && item.Value == NPCItemCategory.Weapon && !IsAuthorizedGun(item, npcData);
    }

    public override bool IsSatisfied(NPCData npcData)
    {
        return npcData.npcItemInventory.HasItem(NPCItemCategory.Weapon);
    }
}
