using System.Collections.Generic;

public abstract class SearchList
{
    protected Dictionary<string, NPCData> list;
    
    public SearchList(NPCGroupTable table)
    {
        list = new Dictionary<string, NPCData>(50);
    }

    public NPCData GetSearch(string id) => list.GetValueOrDefault(id);
}
