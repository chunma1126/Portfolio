using System.Collections.Generic;
using Data;

public struct ManualLine
{
    public string descriptionKey;
    public int openDay;
    public bool isToDayOpen;
    public int lineId;
}

public class ManualDataRepository : IBuild
{
    private readonly Dictionary<string, Dictionary<string, List<ManualLine>>> DICTIONARY = new Dictionary<string, Dictionary<string, List<ManualLine>>>(200);
    
    public void Build(DataboxFacade dataBox)
    {
        DICTIONARY.Clear();
        foreach (var idx in dataBox.GetAllIdxes(Table.MANUAL_TABLE, Sheet.MANUAL_DATA))
        {
            string folderName = dataBox.GetDataString(Table.MANUAL_TABLE, Sheet.MANUAL_DATA, idx, Column.MANUAL_FOLDER_KEY);
            string subFolderName = dataBox.GetDataString(Table.MANUAL_TABLE, Sheet.MANUAL_DATA, idx, Column.MANUAL_SUB_FOLDER_KEY);
            
            string manualDescriptionKey = dataBox.GetDataString(Table.MANUAL_TABLE, Sheet.MANUAL_DATA, idx, Column.MANUAL_DESCRIPTION_KEY);
            int openDay = dataBox.GetDataInt(Table.MANUAL_TABLE, Sheet.MANUAL_DATA, idx, Column.MANUAL_DAY_KEY);
            int lineId = dataBox.GetDataInt(Table.MANUAL_TABLE, Sheet.MANUAL_DATA, idx, Column.MANUAL_ID_KEY);
                
            ManualLine newLine = new ManualLine
            {
                descriptionKey = manualDescriptionKey,
                openDay = openDay,
                lineId = lineId
            };
            
            if (!DICTIONARY.ContainsKey(folderName))
                DICTIONARY.Add(folderName, new Dictionary<string, List<ManualLine>>());
            
            if (!DICTIONARY[folderName].ContainsKey(subFolderName))
                DICTIONARY[folderName].Add(subFolderName,new List<ManualLine>());
            
            DICTIONARY[folderName][subFolderName].Add(newLine);
        }
    }
    
    public Dictionary<string, Dictionary<string, List<ManualLine>>> GetData()
    {
        return DICTIONARY;
    }
}