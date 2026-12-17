using UnityEngine;

[CreateAssetMenu(fileName = "DocumentRequiredCondition", menuName = MenuNameHelper.MANUAL_CONDITION + "/DocumentRequiredCondition")]
public class DocumentRequiredConditionSO : ManualConditionSO
{
    [SerializeField] private DocumentType documentType;
    [SerializeField] private DocumentType[] substitutes;

    private bool IsAccepted(DocumentType type)
    {
        if (type == documentType)
            return true;

        foreach (var substitute in substitutes)
        {
            if (substitute == type)
                return true;
        }

        return false;
    }

    public override bool IsRelevant(InspectionFieldSO field, NPCData npcData)
    {
        return field is DocumentFieldSO documentField && IsAccepted(documentField.DocumentType);
    }

    // 제시를 거부 중인 문서는 미소지로 간주한다
    private static bool IsPresented(NPCData npcData, DocumentType type)
    {
        return npcData.HasDocument(type)
               && !npcData.npcDialogueInfo.CheckShouldRejectDocument(type);
    }

    public override bool IsSatisfied(NPCData npcData)
    {
        if (IsPresented(npcData, documentType))
            return true;

        foreach (var substitute in substitutes)
        {
            if (IsPresented(npcData, substitute))
                return true;
        }

        return false;
    }
}
