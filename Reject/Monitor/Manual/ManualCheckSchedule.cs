using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ManualCheckSchedule", menuName = MenuNameHelper.Manual + "/ManualCheckSchedule")]
public class ManualCheckSchedule : ScriptableObject
{
    [System.Serializable]
    private class ManualCheckInfoData
    {
        public int startDay;
        public int endDay;
        public ManualCheckData manualData;

        // ponytail: endDay 0 이하면 영구. 당일 규정은 startDay == endDay로 둔다.
        public bool IsActive(int displayDay)
        {
            if (displayDay < startDay)
                return false;

            return endDay <= 0 || displayDay <= endDay;
        }
    }

    [SerializeField] private ManualCheckInfoData[] manualDataList;

    public IEnumerable<ManualCheckData> GetActive(int displayDay)
    {
        foreach (var t in manualDataList)
        {
            if (t.IsActive(displayDay))
                yield return t.manualData;
        }
    }
}