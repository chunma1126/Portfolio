using System.Collections.Generic;
using UnityEngine;
using Data;
using Utils;

public class SpecialNPCDescriptionRepository : IBuild
{
    private const int MAX_CHOICES = 3;

    private readonly Dictionary<string, SpecialNPCDescriptionData> byId = new();
            
    private DataboxFacade databox;
    
    private static DescriptionData CreateContent(string key, string localTable)
    {
        if (string.IsNullOrEmpty(key))
            return null;

        DescriptionData content = ScriptableObject.CreateInstance<DescriptionData>();
        content.SetKey(key, localTable);
        return content;
    }

    private static Sprite LoadImage(string path)
    {
        if (string.IsNullOrEmpty(path))
            return null;

        return Resources.Load<Sprite>(path);
    }

    private string Field(DataboxFacade databox, string idx, string column)
    {
        return databox.GetDataString(Table.SPECIAL_NPC_DESCRIPTION_TABLE, Sheet.SPECIAL_NPC_DESCRIPTION, idx, column);
    }

    private SpecialNPCSelectData[] ReadChoices(DataboxFacade databox, string idx, List<(SpecialNPCSelectData select, string nextId)> links)
    {
        var selects = new List<SpecialNPCSelectData>();

        for (int slot = 1; slot <= MAX_CHOICES; slot++)
        {
            string playerKey = Field(databox, idx, string.Format(Column.SPECIAL_CHOICE_KEY, slot));
            string nextId = Field(databox, idx, string.Format(Column.SPECIAL_CHOICE_NEXT_ID, slot));
            if (string.IsNullOrEmpty(playerKey) && string.IsNullOrEmpty(nextId))
                continue;

            var select = new SpecialNPCSelectData
            {
                playerContent = CreateContent(playerKey, Local.SPECIAL_PLAYER_DESCRIPTION_TABLE),
                eventId = Field(databox, idx, string.Format(Column.SPECIAL_CHOICE_EVENT_ID, slot))
            };

            if (string.IsNullOrEmpty(nextId) == false)
                links.Add((select, nextId));

            selects.Add(select);
        }

        return selects.ToArray();
    }

    public void Build(DataboxFacade databox)
    {
        this.databox = databox;
        byId.Clear();

        var links = new List<(SpecialNPCSelectData select, string nextId)>();

        foreach (string idx in databox.GetAllIdxes(Table.SPECIAL_NPC_DESCRIPTION_TABLE, Sheet.SPECIAL_NPC_DESCRIPTION))
        {
            SpecialNPCDescriptionData node = new SpecialNPCDescriptionData
            {
                npcContent = CreateContent(Field(databox, idx, Column.NPC_KEY_COLUMN), Local.SPECIAL_NPC_DESCRIPTION_TABLE),
                playerSelectDataList = ReadChoices(databox, idx, links),
                npcImage = LoadImage(Field(databox, idx, Column.SPECIAL_NPC_IMAGE_PATH))
            };
            byId[idx] = node;
        }

        foreach ((SpecialNPCSelectData select, string nextId) in links)
        {
            if (byId.TryGetValue(nextId, out SpecialNPCDescriptionData next))
                select.next = next;
        }

        ColorLog.LogSuccess($"[{nameof(SpecialNPCDescriptionRepository)}] [{byId.Count}]개 로드");
    }

    public void Apply(NPCDialogueData dialogueData, string normalID, string introID, string submitItemID)
    {
        if (!string.IsNullOrEmpty(normalID))
        {
            foreach (string inquiry in DescriptionKey.ALL)
            {
                string key = databox.GetDataString(Table.SPECIAL_NPC_NORMAL_DESCRIPTION_TABLE, Sheet.SPECIAL_NPC_NORMAL_DESCRIPTION, normalID, inquiry);
                if (!string.IsNullOrEmpty(key) && byId.TryGetValue(key, out SpecialNPCDescriptionData node))
                {
                    dialogueData.SetNode(inquiry, node);
                    continue;
                }

                DescriptionData content = CreateContent(key, Local.SPECIAL_NPC_DESCRIPTION_TABLE);
                if (content != null)
                    dialogueData.Set(inquiry, content);
            }
        }

        if (!string.IsNullOrEmpty(introID) && byId.TryGetValue(introID, out SpecialNPCDescriptionData intro))
            dialogueData.Intro = intro;

        if (!string.IsNullOrEmpty(submitItemID) && byId.TryGetValue(submitItemID, out SpecialNPCDescriptionData submitItem))
            dialogueData.SubmitItem = submitItem;
    }
}