using System.Collections.Generic;
using Random = UnityEngine.Random;
using UnityEngine;
using System;
using Data;

public enum NPCDescriptionType
{
    None,
    Kind,
    Angry,
    Scared,
    Rule,
    Chatty,
    Dry,
    Bold,
    Bossy,
    Cynical,
    Calm,
}

public class NPCDescriptionRepository : IBuild
{
    private const string NPC_DEFAULT_DESCRIPTION_KEY = "NPC_DEFAULT";

    private static readonly Dictionary<VisitPurposeType,string> VISIT_COLUMN_BY_PURPOSE = new Dictionary<VisitPurposeType,string>
    {
        { VisitPurposeType.Tour, DescriptionKey.VISIT_TOUR },
        { VisitPurposeType.Meet, DescriptionKey.VISIT_MEET },
        { VisitPurposeType.Deal, DescriptionKey.VISIT_DEAL },
        { VisitPurposeType.Inspect, DescriptionKey.VISIT_INSPECT },
        { VisitPurposeType.Deliver, DescriptionKey.VISIT_DELIVER },
        { VisitPurposeType.Worship, DescriptionKey.VISIT_WORSHIP },
    };

    private Dictionary<(NPCDescriptionType type,string column),List<string>> descriptions;

    private void AddDescription(NPCDescriptionType type, string column, string value)
    {
        if (string.IsNullOrEmpty(value))
            return;

        if (!descriptions.TryGetValue((type, column), out var list))
        {
            list = new List<string>();
            descriptions[(type, column)] = list;
        }

        list.Add(value);
    }

    private string GetRandomDescription(NPCDescriptionType type, string column)
    {
        if (!descriptions.TryGetValue((type, column), out List<string> list) || list.Count == 0)
        {
            Debug.LogWarning($"[NPCDescriptionRepository] NPCDescription 시트에 '({type}, {column})' 대사가 없습니다. 기본 대사로 대체합니다.");
            return NPC_DEFAULT_DESCRIPTION_KEY;
        }
        return list[Random.Range(0, list.Count)];
    }

    private DescriptionData CreateDescription(string key)
    {
        DescriptionData descriptionData = ScriptableObject.CreateInstance<DescriptionData>();
        descriptionData.SetKey(key);
        return descriptionData;
    }

    private DescriptionData CreateDescription(NPCDescriptionType type, string column)
    {
        return CreateDescription(GetRandomDescription(type, column));
    }

    private DescriptionData CreateDocumentDescription(NPCDescriptionType type, NPCData npcData,DocumentType documentType)
    {
        bool isDispatchInstead = documentType == DocumentType.BoatTicket && !npcData.npcDocumentInventory.HasDocument(DocumentType.BoatTicket) && npcData.npcDocumentInventory.HasDocument(DocumentType.DispatchOrder);
        if (isDispatchInstead)
            return CreateDescription(type, DescriptionKey.DISPATCH_ORDER_INSTEAD);

        bool hasDocument = npcData.HasDocument(documentType);
        return CreateDescription(type, InquiryKey.Document(documentType, hasDocument));
    }

    public void Build(DataboxFacade databox)
    {
        descriptions = new Dictionary<(NPCDescriptionType,string),List<string>>();

        foreach (var idx in databox.GetAllIdxes(Table.NPC_DESCRIPTION_TABLE, Sheet.NPC_DESCRIPTION))
        {
            var type = databox.GetDataNPCDescriptionType(Table.NPC_DESCRIPTION_TABLE, Sheet.NPC_DESCRIPTION, idx, Column.NPC_DESCRIPTION_TYPE);

            foreach (var column in DescriptionKey.ALL)
            {
                if (column == DescriptionKey.TYPE)
                    continue;

                AddDescription(type, column, databox.GetDataString(Table.NPC_DESCRIPTION_TABLE, Sheet.NPC_DESCRIPTION, idx, column));
            }
        }
    }

    public NPCDialogueData GetDescription(NPCData npcData, bool isFine, bool isPay)
    {
        NPCDescriptionType type = npcData.npcDialogueInfo.descriptionType;
        NPCDialogueData dialogueData = new NPCDialogueData(CreateDescription(NPC_DEFAULT_DESCRIPTION_KEY));

        foreach (string key in DescriptionKey.ALL)
        {
            if (descriptions.ContainsKey((type, key)))
                dialogueData.Set(key, CreateDescription(type, key));
        }

        //! 내지인(Origin Native)은 "방문 목적"이 어색함 (고향인데 여행/교역?). 내지인 전용 대사(귀향 등)로 분리 필요.
        VisitPurposeType visitPurpose = npcData.visitPurpose;
        dialogueData.SetVisit(CreateDescription(type, VISIT_COLUMN_BY_PURPOSE[visitPurpose]), visitPurpose);

        foreach (DocumentType document in InquiryKey.DOCUMENTS)
        {
            string requireKey = InquiryKey.Require(document);
            bool hasRequireColumn = Array.IndexOf(DescriptionKey.ALL, requireKey) >= 0;
            if (!hasRequireColumn)
                continue;

            dialogueData.Set(requireKey, CreateDocumentDescription(type, npcData, document));
        }

        if (npcData.npcDialogueInfo.rebuttableInquiries != null)
        {
            foreach (string inquiry in npcData.npcDialogueInfo.rebuttableInquiries)
                dialogueData.Set(inquiry, CreateDescription(type, InquiryKey.Rebut(inquiry)));
        }

        // if (isFine)
        //     dialogueData.Set(InquiryKey.Wrong(InspectionCategory.BoardingDate), CreateDescription(type, isPay ? DescriptionKey.PAY_FINE : DescriptionKey.REJECT_FINE));

        return dialogueData;
    }
}