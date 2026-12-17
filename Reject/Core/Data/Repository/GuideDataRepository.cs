using System.Collections.Generic;
using Data;
using UnityEngine;
using Utils;

public class GuideDataRepository : IBuild
{
    private const string GUIDE_RESOURCES_PATH = "Guide/";
    private const int GUIDE_DATA_COUNT = 5;

    private Dictionary<string, ProbGuideData[]> guideDataMap;

    private bool TryGetData(DataboxFacade databox, string idx, int number, out ProbGuideData data)
    {
        data = null;
        string descriptionKey = databox.GetDataString(Table.GUIDE_TABLE, Sheet.GUIDE_DATA, idx, Column.GUIDE_DESCRIPTION_KEY + number);
        if (string.IsNullOrEmpty(descriptionKey))
            return false;

        string spritePath = databox.GetDataString(Table.GUIDE_TABLE, Sheet.GUIDE_DATA, idx, Column.GUIDE_SPRITE_PATH + number);

        data = new ProbGuideData();
        data.descriptionKey = descriptionKey;
        data.sprite = Resources.Load<Sprite>(GUIDE_RESOURCES_PATH + spritePath);
        return true;
    }
    
    public void Build(DataboxFacade databox)
    {
        guideDataMap = new Dictionary<string, ProbGuideData[]>();
        foreach (var idx in databox.GetAllIdxes(Table.GUIDE_TABLE, Sheet.GUIDE_DATA))
        {
            string guideType = databox.GetDataString(Table.GUIDE_TABLE, Sheet.GUIDE_DATA, idx, Column.GUIDE_TYPE);

            List<ProbGuideData> dataList = new List<ProbGuideData>();
            for (int number = 1; number <= GUIDE_DATA_COUNT; number++)
            {
                if (TryGetData(databox, idx, number, out ProbGuideData data))
                    dataList.Add(data);
            }

            guideDataMap.Add(guideType, dataList.ToArray());
        }
        ColorLog.LogSuccess($"[{nameof(GuideDataRepository)}] [{guideDataMap.Count}]개 로드");
    }
    
    public bool TryGetGuideData(string type, out ProbGuideData[] guideData)
    {
        return guideDataMap.TryGetValue(type, out guideData);
    }
}