using UnityEngine.Localization;
using System.Collections.Generic;
using UnityEngine;
using System;
using Utils;
using Data;

public class PhoneDataRepository : IBuild
{
    private const int MAX_CHOICES = 3;
    
    private readonly Dictionary<int, Dictionary<string, PhoneDescriptionData>> byDay = new();
    private readonly Dictionary<string, PhoneDescriptionData> byId = new();

    private void BuildSheet(DataboxFacade databox, string sheet, string localTable, Dictionary<string, PhoneDescriptionData> nodes)
    {
        var links = new List<(PlayerPhoneSelectData select, string nextId)>();

        foreach (string idx in databox.GetAllIdxes(Table.PHONE_TABLE, sheet))
        {
            PhoneDescriptionData node = new PhoneDescriptionData();
            node.SetRuntimeData(ReadSentences(databox, sheet, localTable, idx), ReadChoices(databox, sheet, localTable, idx, links));
            node.image = LoadImage(Field(databox, sheet, idx, Column.PHONE_IMAGE_PATH));
            node.tutorialImageKeys = ReadTutorialImageKeys(databox, sheet, idx);
            node.caller = ParseEnum<PhoneCaller>(Field(databox, sheet, idx, Column.PHONE_CALLER));
            nodes[idx] = node;
        }

        LinkResponses(nodes, links);
    }

    private LocalizedString ReadSentences(DataboxFacade databox, string sheet, string localTable, string idx)
    {
        string npcKey = Field(databox, sheet, idx, Column.NPC_KEY_COLUMN);
        if (string.IsNullOrEmpty(npcKey))
            return null;

        return new LocalizedString(localTable, npcKey);
    }

    private PlayerPhoneSelectData[] ReadChoices(DataboxFacade databox, string sheet, string localTable, string idx, List<(PlayerPhoneSelectData select, string nextId)> links)
    {
        var selects = new List<PlayerPhoneSelectData>();

        for (int slot = 1; slot <= MAX_CHOICES; slot++)
        {
            string typeText = Field(databox, sheet, idx, string.Format(Column.PHONE_CHOICE_TYPE, slot));
            if (string.IsNullOrEmpty(typeText))
                continue;

            var select = new PlayerPhoneSelectData
            {
                selectType = ParseEnum<PhoneSelectType>(typeText),
                playerContent = CreateContent(localTable, Field(databox, sheet, idx, string.Format(Column.PHONE_CHOICE_DESC_KEY, slot))),
                //TODO : Game Event를 어떻게 google sheet랑 연결할지..
                //gameEvent = ParseEnum<GameEventType>(Field(databox, sheet, idx, $"C{slot}_Event"))
            };

            string nextId = Field(databox, sheet, idx, string.Format(Column.PHONE_CHOICE_NEXT_ID, slot));
            if (string.IsNullOrEmpty(nextId) == false)
                links.Add((select, nextId));

            selects.Add(select);
        }

        return selects.ToArray();
    }

    private void LinkResponses(Dictionary<string, PhoneDescriptionData> nodes, List<(PlayerPhoneSelectData select, string nextId)> links)
    {
        foreach ((PlayerPhoneSelectData select, string nextId) in links)
        {
            if (nodes.TryGetValue(nextId, out PhoneDescriptionData response))
                select.response = response;
        }
    }

    private Sprite LoadImage(string path)
    {
        if (string.IsNullOrEmpty(path))
            return null;

        return Resources.Load<Sprite>(path);
    }

    private List<string> ReadTutorialImageKeys(DataboxFacade databox, string sheet, string idx)
    {
        var keys = new List<string>();
        string keyText = Field(databox, sheet, idx, Column.PHONE_TUTORIAL_IMAGE_PATH);
        if (string.IsNullOrEmpty(keyText))
            return keys;

        foreach (string key in keyText.Split(PhoneDescriptionData.SENTENCE_SEPARATOR))
        {
            string trimmed = key.Trim();
            if (string.IsNullOrEmpty(trimmed) == false)
                keys.Add(trimmed);
        }

        return keys;
    }

    private string Field(DataboxFacade databox, string sheet, string idx, string column)
    {
        return databox.GetDataString(Table.PHONE_TABLE, sheet, idx, column);
    }

    private DescriptionData CreateContent(string table, string key)
    {
        if (string.IsNullOrEmpty(key))
            return null;

        DescriptionData content = ScriptableObject.CreateInstance<DescriptionData>();
        content.SetKey(key, table);
        return content;
    }

    private T ParseEnum<T>(string value) where T : struct
    {
        return Enum.TryParse(value, true, out T result) ? result : default;
    }

    public void Build(DataboxFacade databox)
    {
        byDay.Clear();
        byId.Clear();

        var briefingNodes = new Dictionary<string, PhoneDescriptionData>();
        BuildSheet(databox, Sheet.PHONE_BRIEFING_DATA, Local.PHONE_BRIEFING_TABLE, briefingNodes);

        foreach (KeyValuePair<string, PhoneDescriptionData> pair in briefingNodes)
        {
            int day = databox.GetDataInt(Table.PHONE_TABLE, Sheet.PHONE_BRIEFING_DATA, pair.Key, Column.DAY_COLUMN);
            if (day <= 0)
                continue;

            pair.Value.dayAnimationLine = databox.GetDataInt(Table.PHONE_TABLE, Sheet.PHONE_BRIEFING_DATA, pair.Key, Column.DAY_ANIMATION_INDEX_KEY);
            if (byDay.TryGetValue(day, out Dictionary<string, PhoneDescriptionData> branches) == false)
            {
                branches = new Dictionary<string, PhoneDescriptionData>();
                byDay[day] = branches;
            }

            string branch = Field(databox, Sheet.PHONE_BRIEFING_DATA, pair.Key, Column.BRANCH_COLUMN);
            branches[branch] = pair.Value;
        }

        BuildSheet(databox, Sheet.PHONE_DATA, Local.PHONE_TABLE, byId);
        
        ColorLog.LogSuccess($"[{nameof(PhoneDataRepository)}] Day [{string.Join(",", byDay.Keys)}] 브리핑 [{briefingNodes.Count}]개, 전화 [{byId.Count}]개 로드");
    }

    public bool TryGetForDay(int day, List<string> activeBranches, out PhoneDescriptionData data)
    {
        data = null;
        if (byDay.TryGetValue(day, out Dictionary<string, PhoneDescriptionData> branches) == false)
            return false;

        foreach (string branch in activeBranches)
        {
            if (branches.TryGetValue(branch, out data))
                return true;
        }

        return branches.TryGetValue(StoryBranch.DEFAULT, out data);
    }

    public bool TryGetById(string id, out PhoneDescriptionData data)
    {
        return byId.TryGetValue(id, out data);
    }
}