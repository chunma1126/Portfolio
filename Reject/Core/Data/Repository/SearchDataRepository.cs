using System.Collections.Generic;
using System;
using Data;

public struct SearchLineInfo
{
    public InspectionCategory category;
    public int openDay;
}

public class SearchDataRepository : IBuild
{
    private Dictionary<string,Dictionary<string,List<SearchLineInfo>>> dictionary;
    
    public void Build(DataboxFacade dataBox)
    {
        dictionary = new Dictionary<string,Dictionary<string,List<SearchLineInfo>>>(20);
        foreach (var idx in dataBox.GetAllIdxes(Table.SEARCH_TABLE,Sheet.SEARCH_DATA))
        {
            string windowName = dataBox.GetDataString(Table.SEARCH_TABLE, Sheet.SEARCH_DATA, idx, Column.SEARCH_WINDOW_NAME_KEY);
            string tabName = dataBox.GetDataString(Table.SEARCH_TABLE, Sheet.SEARCH_DATA, idx, Column.SEARCH_TAB_KEY);
            string category = dataBox.GetDataString(Table.SEARCH_TABLE, Sheet.SEARCH_DATA, idx, Column.SEARCH_CATEGORY_KEY);
            int openDay = dataBox.GetDataInt(Table.SEARCH_TABLE, Sheet.SEARCH_DATA, idx, Column.SEARCH_OPEN_DAY_KEY);
            
            SearchLineInfo newLine = new SearchLineInfo
            {
                category = Enum.Parse<InspectionCategory>(category),
                openDay = openDay
            };
            
            if (!dictionary.ContainsKey(windowName))
                dictionary.Add(windowName, new Dictionary<string, List<SearchLineInfo>>());
            
            if (!dictionary[windowName].ContainsKey(tabName))
                dictionary[windowName].Add(tabName,new List<SearchLineInfo>());
            
            dictionary[windowName][tabName].Add(newLine);
        }
    }

    public IReadOnlyDictionary<string, Dictionary<string,List<SearchLineInfo>>> GetData()
    {
        return dictionary;
    }
}