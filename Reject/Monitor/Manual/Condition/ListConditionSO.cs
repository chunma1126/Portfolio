using UnityEngine;

[CreateAssetMenu(fileName = "ListCondition", menuName = MenuNameHelper.MANUAL_CONDITION + "/ListCondition")]
public class ListConditionSO : ManualConditionSO
{
    [SerializeField] private InspectionCategory category;
    [SerializeField] private bool isAllowList;
    [SerializeField] private InspectionFieldSO[] entries;

    private bool IsContained(InspectionFieldSO source)
    {
        foreach (var entry in entries)
        {
            if (entry.IsSameValue(source))
                return true;
        }

        return false;
    }

    public override bool IsRelevant(InspectionFieldSO field, NPCData npcData)
    {
        return field.Category == category;
    }

    public override bool IsSatisfied(NPCData npcData)
    {
        InspectionFieldSO source = npcData.GetData(category);
        if (source == null)
            return false;

        return IsContained(source) == isAllowList;
    }
}
