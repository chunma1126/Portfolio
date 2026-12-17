using UnityEngine;

[CreateAssetMenu(fileName = "ManualCheckData", menuName = MenuNameHelper.Manual + "/ManualCheckData")]
public class ManualCheckData : ScriptableObject, ICheckTarget
{
    [SerializeField] private JudgmentType judgmentType;
    [SerializeField] private string reportInquiry;
    [SerializeField] private ManualConditionSO[] targetConditions;
    [SerializeField] private ManualConditionSO[] requiredConditions;
        
    [TextArea] public string manualDescription;
    
    private bool IsTarget(NPCData npcData)
    {
        foreach (var condition in targetConditions)
        {
            if (!condition.IsSatisfied(npcData))
                return false;
        }

        return true;
    }

    private bool IsViolated(NPCData npcData)
    {
        if (!IsTarget(npcData))
            return false;

        foreach (var condition in requiredConditions)
        {
            if (!condition.IsSatisfied(npcData))
                return true;
        }

        return false;
    }

    private static bool IsRelevantTo(ManualConditionSO[] conditions, InspectionFieldSO field, NPCData npcData)
    {
        foreach (var condition in conditions)
        {
            if (condition.IsRelevant(field, npcData))
                return true;
        }

        return false;
    }

    public string GetDescription() => manualDescription;

    public bool TryGetJudgment(NPCData npcData, out JudgmentType judgment)
    {
        judgment = default;

        if (!IsViolated(npcData))
            return false;

        judgment = judgmentType;
        return true;
    }

    public CheckResult CompareTo(ICheckTarget other, NPCData npcData, out CheckReport report)
    {
        report = default;

        if (other is ManualCheckData)
            return CheckResult.NoCorrect;

        var field = other as InspectionFieldSO;
        if (field == null || npcData == null)
            return CheckResult.NoCorrect;

        // 대상 조건 필드(출신 등)는 룰 적용 여부만, 필수 조건 필드(미소지 등)는 위반 여부를 본다
        bool isTargetField = IsRelevantTo(targetConditions, field, npcData);
        bool isRequiredField = IsRelevantTo(requiredConditions, field, npcData);
        if (!isTargetField && !isRequiredField)
            return CheckResult.NoCorrect;

        bool isMatched = isTargetField ? IsTarget(npcData) : IsViolated(npcData);
        if (!isMatched)
            return CheckResult.SameCategory;

        string inquiry = reportInquiry;
        if (field is DocumentFieldSO documentField && !documentField.Value)
            inquiry = InquiryKey.NoEntry(documentField.DocumentType);

        report = new CheckReport
        {
            inquiry = inquiry,
        };
        return CheckResult.Correct;
    }
}