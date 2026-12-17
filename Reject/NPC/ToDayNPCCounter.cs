using System.Collections.Generic;

public class ToDayNPCCounter : Counter
{
    private Dictionary<JudgmentType, Counter> judgmentCounterList;
    
    private int toDayNpcCount;
    public bool IsToDayNpcEnd => Count >= toDayNpcCount;
        
    public ToDayNPCCounter()
    {
        judgmentCounterList = new Dictionary<JudgmentType, Counter>(3);
        judgmentCounterList.Add(JudgmentType.Approve,new Counter());
        judgmentCounterList.Add(JudgmentType.Deny,new Counter());
        judgmentCounterList.Add(JudgmentType.Kill,new Counter());
    }
    
    public Counter GetCounter(JudgmentType type)
    {
        return judgmentCounterList[type];
    }
    
    public void Init(int npcCount)
    {
        toDayNpcCount = npcCount;
        Clear();

        foreach (var item in judgmentCounterList.Values)
            item.Clear();
    }
}