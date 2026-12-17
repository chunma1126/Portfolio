using System.Collections.Generic;
using Cysharp.Text;
using UnityEngine;
using Data;

public class SoundRepository : IBuild
{
    private const string RESOURCE_PATH = "Sound/";
    
    private Dictionary<string,AudioClip> clipList;
    
    public void Build(DataboxFacade dataBox)
    {
        clipList = new  Dictionary<string, AudioClip>(30);
        
        foreach (var index in dataBox.GetAllIdxes(Table.SOUND_TABLE,Sheet.SOUND_DATA))
        {
            string soundName = dataBox.GetDataString(Table.SOUND_TABLE,Sheet.SOUND_DATA,index,Column.SOUND_NAME);
            string soundPath = ZString.Concat(RESOURCE_PATH,
                dataBox.GetDataString(Table.SOUND_TABLE, Sheet.SOUND_DATA, index, Column.SOUND_PATH_NAME));
            AudioClip newAudioClip = Resources.Load<AudioClip>(soundPath);
            clipList.Add(soundName, newAudioClip);
        }
    }

    public IReadOnlyDictionary<string, AudioClip> GetData()
    {
        return clipList;        
    }
}