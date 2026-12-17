using System.Collections.Generic;

public class NPCDialogueData
{
    private readonly DescriptionData defaultDescription;
    private readonly Dictionary<string, DescriptionData> map = new Dictionary<string, DescriptionData>();
    private readonly Dictionary<string, SpecialNPCDescriptionData> nodeMap = new Dictionary<string, SpecialNPCDescriptionData>();

    public VisitPurposeType VisitPurpose { get; private set; }
    public SpecialNPCDescriptionData Intro { get; set; }
    public SpecialNPCDescriptionData SubmitItem { get; set; }

    public NPCDialogueData(DescriptionData defaultDescription)
    {
        this.defaultDescription = defaultDescription;
    }

    private static string GetJudgmentKey(JudgmentType judgment) => judgment switch
    {
        JudgmentType.Approve => DescriptionKey.APPROVE,
        JudgmentType.Deny => DescriptionKey.DENY,
        JudgmentType.Kill => DescriptionKey.KILL,
        _ => null
    };

    public NPCDialogueData SetNode(string key, SpecialNPCDescriptionData node)
    {
        nodeMap[key] = node;
        return this;
    }

    public NPCDialogueData Set(string key, DescriptionData data)
    {
        map[key] = data;
        return this;
    }

    public NPCDialogueData SetVisit(DescriptionData data, VisitPurposeType visitPurpose)
    {
        VisitPurpose = visitPurpose;
        return Set(InquiryKey.ASK_VISIT_PURPOSE, data);
    }

    public bool TryGet(string key, out DescriptionData data)
    {
        data = null;
        bool hasData = key != null && map.TryGetValue(key, out data) && data != null;
        if (!hasData)
            data = defaultDescription;
        return hasData;
    }

    public bool TryGetNode(string key, out SpecialNPCDescriptionData node)
    {
        node = null;
        return key != null && nodeMap.TryGetValue(key, out node);
    }

    public bool TryGetJudgment(JudgmentType judgment, out DescriptionData data)
    {
        return TryGet(GetJudgmentKey(judgment), out data);
    }

    public bool TryGetJudgmentNode(JudgmentType judgment, out SpecialNPCDescriptionData node)
    {
        node = null;
        string key = GetJudgmentKey(judgment);
        return key != null && nodeMap.TryGetValue(key, out node);
    }
}
