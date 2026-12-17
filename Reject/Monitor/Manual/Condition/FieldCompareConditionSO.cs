using UnityEngine;

[CreateAssetMenu(fileName = "FieldCompareCondition", menuName = MenuNameHelper.MANUAL_CONDITION + "/FieldCompareCondition")]
public class FieldCompareConditionSO : ManualConditionSO
{
    [SerializeField] private InspectionFieldSO baseline;
    [SerializeField] private ManualConditionType conditionType;

    private bool IsConditionMet(InspectionFieldSO source)
    {
        return conditionType switch
        {
            ManualConditionType.Equal => baseline.IsSameValue(source),
            ManualConditionType.NotEqual => !baseline.IsSameValue(source),
            _ => IsOrderConditionMet(source)
        };
    }

    private bool IsOrderConditionMet(InspectionFieldSO source)
    {
        if (!TryGetNumericValue(source, out float sourceValue))
            return false;

        if (!TryGetNumericValue(baseline, out float baselineValue))
            return false;

        return conditionType switch
        {
            ManualConditionType.Greater => sourceValue > baselineValue,
            ManualConditionType.GreaterOrEqual => sourceValue >= baselineValue,
            ManualConditionType.Less => sourceValue < baselineValue,
            ManualConditionType.LessOrEqual => sourceValue <= baselineValue,
            _ => false
        };
    }

    private bool TryGetNumericValue(InspectionFieldSO field, out float value)
    {
        switch (field)
        {
            case DateFieldSO dateField:
                value = dateField.Value;
                return true;
            case IntFieldSO intField:
                value = intField.Value;
                return true;
        }

        value = 0;
        return false;
    }

    public override bool IsRelevant(InspectionFieldSO field, NPCData npcData)
    {
        return baseline.IsSameCategory(field);
    }

    public override bool IsSatisfied(NPCData npcData)
    {
        InspectionFieldSO source = npcData.GetData(baseline.Category);
        if (source == null)
            return false;

        return IsConditionMet(source);
    }
}