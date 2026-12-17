using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;
using Data;
using Utils;

public class EndingDataRepository : IBuild
{
    private Dictionary<string,EndingData> data = new Dictionary<string,EndingData>();

    public void Build(DataboxFacade databox)
    {
        data = new  Dictionary<string,EndingData>();
        foreach (var idx in databox.GetAllIdxes(Table.ENDING_TABLE, Sheet.ENDING_DATA))
        {
            string type = databox.GetDataString(Table.ENDING_TABLE, Sheet.ENDING_DATA,idx,Column.ENDING_TYPE);
            string spinePath = databox.GetDataString(Table.ENDING_TABLE, Sheet.ENDING_DATA,idx,Column.ENDING_SPINE_PATH);

            data.Add(type,new EndingData(Resources.Load<SkeletonDataAsset>(spinePath)));
        }
        ColorLog.LogSuccess($"[{nameof(EndingDataRepository)}] [{data.Count}]개 로드");
    }

    public bool TryGetEndingData(string type, out EndingData endingData)
    {
        return data.TryGetValue(type, out endingData);
    }
}