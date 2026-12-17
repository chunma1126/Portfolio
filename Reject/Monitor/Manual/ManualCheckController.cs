using System.Collections.Generic;
using System.Collections;
using Cysharp.Text;
using UnityEngine;

public class ManualCheckController : IEnumerable<ManualCheckData>
{
    private List<ManualCheckData> list;

    public void Clear() => list.Clear();
    public IEnumerator<ManualCheckData> GetEnumerator() => list.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public ManualCheckController()
    {
        list = new List<ManualCheckData>(10);
    }

    public ManualCheckData[] GetManualList() => list.ToArray();

    public void Add(ManualCheckData data)
    {
        if (list.Contains(data))
            return;
                
        list.Add(data);
    }
    
    public void Remove(ManualCheckData data)
    {
        if (!list.Contains(data))
            return;
        
        list.Remove(data);
    }

    public bool IsCanImpound(ItemFieldSO itemFieldSo, NPCData npcData)
    {
        foreach (var manual in list)
        {
            if (manual.CompareTo(itemFieldSo, npcData, out _) != CheckResult.Correct)
                continue;

            if (manual.TryGetJudgment(npcData, out var judgment) && judgment != JudgmentType.Approve)
                return true;
        }

        return false;
    }
        
    public void Print()
    {
        Utf8ValueStringBuilder stringBuilder = ZString.CreateUtf8StringBuilder();
        stringBuilder.Append("등록된 매뉴얼 갯수 : ");
        stringBuilder.Append(list.Count);
        stringBuilder.Append("개");
        stringBuilder.AppendLine();
        
        for (var index = 0; index < list.Count; index++)
        {
            var item = list[index];
            stringBuilder.Append(index + 1);
            stringBuilder.Append(": ");
            stringBuilder.Append(item.manualDescription);
            stringBuilder.AppendLine();
        }
                
        Debug.Log(stringBuilder.ToString());
    }
}