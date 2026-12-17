using System.Collections.Generic;
using Data;
using Utils;

public class PlayerDescriptionRepository : IBuild
{
    private Dictionary<string,List<string>> playerDescription;

    public IReadOnlyDictionary<string, List<string>> DescriptionKeysByType => playerDescription;

    public void Build(DataboxFacade databox)
    {
        playerDescription = new();
        
        foreach (var idx in databox.GetAllIdxes(Table.PLAYER_DESCRIPTION_TABLE, Sheet.PLAYER_DESCRIPTION))
        {
            string type = databox.GetDataString(Table.PLAYER_DESCRIPTION_TABLE,Sheet.PLAYER_DESCRIPTION,idx,Column.PLAYER_DESCRIPTION_TYPE);
            string descriptionKey = databox.GetDataString(Table.PLAYER_DESCRIPTION_TABLE,Sheet.PLAYER_DESCRIPTION,idx,Column.PLAYER_DESCRIPTION_DESCRIPTION_KEY);
            
            if(!playerDescription.ContainsKey(type))
                playerDescription.Add(type, new List<string>());
            
            playerDescription[type].Add(descriptionKey);
        }
        ColorLog.LogSuccess($"[{nameof(PlayerDescriptionRepository)}] 타입 [{playerDescription.Count}]개 로드");
    }
    
    public bool TryGetMicroPhoneLabel(string key,out string buttonLabel)
    {
        buttonLabel = string.Empty;
        if (!playerDescription.ContainsKey(key))
        {
            return false;
        }

        string descriptionKey = playerDescription[key][0];
        buttonLabel = descriptionKey[..descriptionKey.LastIndexOf('_')] + "_LABEL";
        return true;
    }
}