using UnityEngine;

[CreateAssetMenu(fileName = "DocumentMatchCondition", menuName = MenuNameHelper.MANUAL_CONDITION + "/DocumentMatchCondition")]
public class DocumentMatchConditionSO : ManualConditionSO
{
    [SerializeField] private InspectionCategory category;

    public override bool IsRelevant(InspectionFieldSO field, NPCData npcData)
    {
        return field.Category == category;
    }

    public override bool IsSatisfied(NPCData npcData)
    {
        InspectionFieldSO measured = npcData.GetData(category);
        InspectionFieldSO written = npcData.npcDocumentInventory.GetDocumentData(category);
        if (measured == null || written == null)
            return false;

        return measured.IsSameValue(written);
    }
}
