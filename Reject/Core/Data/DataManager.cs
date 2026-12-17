using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Reflection;
using UnityEngine;
using System.Linq;
using Data;

public static class DataManager
{
    private static readonly PhoneDataRepository phoneData = new();
    private static readonly RadioDataRepository radioData = new();
    private static readonly InGameDataRepository inGameData = new();
    private static readonly NPCDescriptionRepository npcDescriptionData = new();
    private static readonly PlayerDescriptionRepository playerDescription = new();
    private static readonly GuideDataRepository guideData = new();
    private static readonly EndingDataRepository endingData = new();
    private static readonly SpecialNPCDescriptionRepository specialNpcDescription = new();
    private static readonly ItemDataRepository itemData = new();
    private static readonly ManualDataRepository manualData = new();
    private static readonly SearchDataRepository searchData = new();
    private static readonly SoundRepository soundData = new();
    private static readonly ShoppingDataRepository shoppingData = new();
    
    private static DataboxFacade databox;
    private static AsyncLazy load;

    private static async UniTask LoadAllAsync()
    {
        // InGame은 파일 로드 없이 ResetRuntime으로 초기화하는 런타임 전용이라 제외
        IEnumerable<string> tables = typeof(Table).GetFields().Select(field => (string)field.GetRawConstantValue()).Where(table => table != Table.INGAME_TABLE);
        
        await databox.LoadAsync(tables);
        IEnumerable<IBuild> repositoryList = typeof(DataManager).GetFields(BindingFlags.NonPublic | BindingFlags.Static).Select(field => field.GetValue(null)).OfType<IBuild>();
        foreach (IBuild repository in repositoryList)
        {
            repository.Build(databox);
        }
    }

    public static void Init(DataboxFacade facade)
    {
        databox = facade;
        load = UniTask.Lazy(LoadAllAsync);
        
        load.Task.Forget();
    }
    
    public static async UniTask<PhoneDescriptionData> GetPhoneBriefingAsync(int day, List<string> activeBranches)
    {
        await load;
        phoneData.TryGetForDay(day, activeBranches, out PhoneDescriptionData data);
        return data;
    }

    public static async UniTask<PhoneDescriptionData> GetPhoneCallAsync(string id)
    {
        await load;
        phoneData.TryGetById(id, out PhoneDescriptionData data);
        return data;
    }
            
    public static async UniTask<List<RadioData>> GetRadioData(int day)
    {
        await load;
        radioData.TryGetRadioData(day, out List<RadioData> data);
        return data;
    }

    public static async UniTask<ItemFieldSO> GetItemField(int id)
    {
        await load;
        itemData.TryGetItemField(id, out ItemFieldSO data);
        return data;
    }

    public static async UniTask<ItemFieldSO> GetRandomItemField(ItemInspectionType itemInspectionType, HashSet<ItemFieldSO> excludes = null)
    {
        await load;
        return itemData.GetRandomItemField(itemInspectionType, excludes);
    }

    public static async UniTask<NPCDialogueData> GetNPCDescription(NPCData npcData, bool isFine, bool isPay)
    {
        await load;
        return npcDescriptionData.GetDescription(npcData, isFine, isPay);
    }

    public static async UniTask ApplySpecialNPCDescription(NPCDialogueData dialogueData, string normalID, string introID, string submitItemID)
    {
        await load;
        specialNpcDescription.Apply(dialogueData, normalID, introID, submitItemID);
    }
    
    public static async UniTask<IReadOnlyDictionary<string, List<string>>> GetAllPlayerDescriptionKeys()
    {
        await load;
        return playerDescription.DescriptionKeysByType;
    }
        
    public static async UniTask<ProbGuideData[]> GetGuide(string type)
    {
        await load;
        guideData.TryGetGuideData(type, out ProbGuideData[] data);
        return data;
    }
    
    public static async UniTask<EndingData> GetEndingData(string type)
    {
        await load;
        endingData.TryGetEndingData(type, out EndingData data);
        return data;
    }
    
    public static async UniTask<Dictionary<string, Dictionary<string, List<ManualLine>>>> GetManualData()
    {
        await load;
        return manualData.GetData();
    }
    
    public static async UniTask<IReadOnlyDictionary<string, Dictionary<string,List<SearchLineInfo>>>> GetSearchData()
    {
        await load;
        return searchData.GetData();
    }
    
    public static async UniTask<IReadOnlyDictionary<string, AudioClip>> GetSoundData()
    {
        await load;
        return soundData.GetData();
    }
    
    public static async UniTask<Dictionary<int, ShoppingItemData>> GetAllShoppingData()
    {
        await load;
        return shoppingData.GetAllShoppingData();
    }
    
    #region InGameData
    public static async UniTask SaveInGameData(string column, int value)
    {
        await load;
        inGameData.SaveData(column, value);
    }

    public static async UniTask SaveInGameData(int day, string column, int value)
    {
        await load;
        inGameData.SaveData(day, column, value);
    }

    public static async UniTask AddInGameData(string column, int value)
    {
        await load;
        inGameData.AddData(column, value);
    }

    public static async UniTask SaveInGameData(string column, float value)
    {
        await load;
        inGameData.SaveData(column, value);
    }

    public static async UniTask SaveInGameData(string column, string value)
    {
        await load;
        inGameData.SaveData(column, value);
    }

    public static async UniTask SaveInGameData(string column, bool value)
    {
        await load;
        inGameData.SaveData(column, value);
    }

    public static async UniTask<int> LoadInGameInt(string column, int defaultValue = 0)
    {
        await load;
        return inGameData.LoadInt(column, defaultValue);
    }

    public static async UniTask<int> LoadInGameInt(int day, string column, int defaultValue = 0)
    {
        await load;
        return inGameData.LoadInt(day, column, defaultValue);
    }

    public static async UniTask<float> LoadInGameFloat(string column, float defaultValue = 0f)
    {
        await load;
        return inGameData.LoadFloat(column, defaultValue);
    }

    public static async UniTask<string> LoadInGameString(string column, string defaultValue = "")
    {
        await load;
        return inGameData.LoadString(column, defaultValue);
    }

    public static async UniTask<bool> LoadInGameBool(string column, bool defaultValue = false)
    {
        await load;
        return inGameData.LoadBool(column, defaultValue);
    }
    #endregion
}