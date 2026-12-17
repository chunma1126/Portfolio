using System.Collections.Generic;
using Cysharp.Text;
using UnityEngine;
using Data;
using Utils;

public class RadioDataRepository : IBuild
{
    private const string RADIO_RESOURCES_PATH = "Radio/";
    
    private Dictionary<int, List<RadioData>> dictionary;
    
    public void Build(DataboxFacade databox)
    {
        dictionary = new Dictionary<int,List<RadioData>>();

        Utf8ValueStringBuilder path = ZString.CreateUtf8StringBuilder();
        foreach (var idx in databox.GetAllIdxes(Table.RADIO_TABLE, Sheet.RADIO_DATA))
        {
            RadioData data = new RadioData();
            data.targetAngle = databox.GetDataFloat(Table.RADIO_TABLE, Sheet.RADIO_DATA, idx, Column.RADIO_TARGET_ANGLE);
                        
            string spritePath = databox.GetDataString(Table.RADIO_TABLE, Sheet.RADIO_DATA, idx, Column.RADIO_SPRITE_PATH);
            path.Append(RADIO_RESOURCES_PATH);
            path.Append(spritePath);
            data.radioAnimation = new RadioAnimation(Resources.LoadAll<Sprite>(path.ToString()));
            path.Clear();
            
            string descriptionKey = databox.GetDataString(Table.RADIO_TABLE, Sheet.RADIO_DATA, idx, Column.RADIO_DESCRIPTION_KEY);
            data.messageKey = descriptionKey;
            
            int day = databox.GetDataInt(Table.RADIO_TABLE,Sheet.RADIO_DATA, idx, Column.DAY_COLUMN);
            if (!dictionary.ContainsKey(day))
                dictionary[day] = new List<RadioData>();
            dictionary[day].Add(data);
        }
        ColorLog.LogSuccess($"[{nameof(RadioDataRepository)}] Day [{string.Join(",", dictionary.Keys)}] [{dictionary.Count}]일치 로드");
    }
        
    public bool TryGetRadioData(int day, out List<RadioData> data)
    {
        data = null;
        if (dictionary.TryGetValue(day, out var list))
        {
            data = list;
            return true;
        }
        
        return false;
    }
}