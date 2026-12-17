using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;
using Utils;

//TODO : 더 추가 예정. 특정 NPC해금 및 서류 해금 및 그런거.
public partial class EventScheduler : IDisposable
{
    private Day day;
    private MoneyData moneyData;
    private IDisposable subscriptions;

    [Inject] private IPublisher<GameEventType> gameEventPublisher;

    public EventScheduler(Day day, MoneyData moneyData, StoryManager storyManager)
    {
        this.day = day;
        this.moneyData = moneyData;
        this.storyManager = storyManager;
        day.OnEnterDay += HandleEnterDay;
        moneyData.OnInterestMissed += HandleInterestMissed;
        moneyData.OnDebtCleared += HandleDebtCleared;
    }

    [Inject]
    private void Configure(ISubscriber<StringEventType, string> searchTabHoverSubscriber, ISubscriber<GameEventType> gameEventSubscriber)
    {
        var bag = DisposableBag.CreateBuilder();
        searchTabHoverSubscriber.Subscribe(StringEventType.SearchTabHover, HandleSearchTabHover).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.PhoneDialogueEnd, HandlePhoneDialogueEnd).AddTo(bag);
        subscriptions = bag.Build();
    }

    private async UniTaskVoid PublishDayStartPhonesAsync(int currentDay)
    {
        await UniTask.NextFrame();
        await PlaySceneAsync(AFTER_SURVIVAL_SCENES, currentDay - 1);
        await PlaySceneAsync(DAWN_SCENES, currentDay);

        bool isEpilogueDay = currentDay == Day.LAST_DAY && moneyData.NoMoneyCounter.Count < NoMoneyEndingChecker.ENDING_COUNT;
        if (isEpilogueDay)
        {
            await PlayEpilogueAsync();
            return;
        }

        await PublishPhoneCall(currentDay);

        if (!isDebtClearedPending)
            return;

        isDebtClearedPending = false;
        PublishForcedPhoneAsync(DEBT_CLEARED_PHONE).Forget();
    }

    public void Dispose()
    {
        day.OnEnterDay -= HandleEnterDay;
        moneyData.OnInterestMissed -= HandleInterestMissed;
        moneyData.OnDebtCleared -= HandleDebtCleared;
        subscriptions?.Dispose();
    }

    public void HandleEnterDay()
    {
        gameEventPublisher.Publish(GameEventType.PhoneIncomingCancel);
        PublishDayStartPhonesAsync(day.DisplayDay).Forget();
        PublishRadioData(day.DisplayDay).Forget();
    }
}

public partial class EventScheduler
{
    private const string DEBT_CLEARED_PHONE = "80204_1";

    private readonly Dictionary<int, string> INTEREST_MISS_PHONES = new Dictionary<int, string>
    {
        { 1, "80201_1" },
        { 2, "80202_1" },
        { 3, "80203_1" }
    };
    private readonly Dictionary<int, KalexDescriptionData> KALEX_DESCRIPTIONS = new Dictionary<int, KalexDescriptionData>
    {
        { 2, CreateKalexVisitDescription() },
        { 3, CreateKalexDescription("KALEX_80203_4", "StoryImage/Scene/80203_Kalix", true) }
    };
    private readonly HashSet<int> ANNOUNCED_INTEREST_MISSES = new HashSet<int>();

    private bool isDebtClearedPending;

    private static KalexDescriptionData CreateKalexDescription(string key, string imagePath, bool isDeath)
    {
        KalexDescriptionData description = ScriptableObject.CreateInstance<KalexDescriptionData>();
        description.SetKey(key, Local.PHONE_TABLE);
        description.imagePath = imagePath;
        description.isDeath = isDeath;
        return description;
    }

    private static KalexDescriptionData CreateKalexVisitDescription()
    {
        KalexDescriptionData description = CreateKalexDescription("KALEX_80202_4", "StoryImage/Scene/80202_Kalix", false);
        description.warning = CreateKalexDescription("KALEX_80202_5", null, false);
        description.playerReply = ScriptableObject.CreateInstance<DescriptionData>();
        description.playerReply.SetKey("PLAYER_80202_6", Local.PHONE_TABLE);
        return description;
    }

    private void HandleInterestMissed(int missCount)
    {
        if (INTEREST_MISS_PHONES.TryGetValue(missCount, out string phoneId) && ANNOUNCED_INTEREST_MISSES.Add(missCount))
            PublishWaitPhoneAsync(phoneId, KALEX_DESCRIPTIONS.GetValueOrDefault(missCount)).Forget();
    }

    private void HandleDebtCleared()
    {
        isDebtClearedPending = true;
    }
}

public partial class EventScheduler
{
    private const int FIRST_SHOPPING_MONEY = 70;
    public const int FIRST_SHOPPING_DAY = 4;

    private StoryManager storyManager;

    [Inject] private PhoneCallWaiter phoneCallWaiter;
    [Inject] private IPublisher<DialogueChannel, IDialogueContent> dialoguePublisher;

    private async UniTaskVoid PublishWaitPhoneAsync(string phoneId, KalexDescriptionData kalexDescription)
    {
        phoneCallWaiter.Begin(kalexDescription);
        PhoneDescriptionData phoneDescription = await DataManager.GetPhoneCallAsync(phoneId);
        if (phoneDescription == null)
        {
            ColorLog.LogWarning($"[WaitPhone] Id [{phoneId}] 요청 → 없음(NULL)");
            phoneCallWaiter.End();
            return;
        }
        ColorLog.LogSuccess($"[WaitPhone] Id [{phoneId}] 문장 [{phoneDescription.Length}]개 로드");

        dialoguePublisher.Publish(DialogueChannel.PhoneWaitIncoming, phoneDescription);
    }

    private async UniTask<bool> PublishForcedPhoneAsync(string phoneId)
    {
        PhoneDescriptionData phoneDescription = await DataManager.GetPhoneCallAsync(phoneId);
        if (phoneDescription == null)
        {
            ColorLog.LogWarning($"[ForcedPhone] Id [{phoneId}] 요청 → 없음(NULL)");
            return false;
        }
        ColorLog.LogSuccess($"[ForcedPhone] Id [{phoneId}] 문장 [{phoneDescription.Length}]개 로드");

        dialoguePublisher.Publish(DialogueChannel.PhoneForcedIncoming, phoneDescription);
        return true;
    }

    private async UniTask PublishPhoneCall(int currentDay)
    {
        List<string> activeBranches = storyManager.GetActiveBranches();
        string branch = string.Join(",", activeBranches);
        PhoneDescriptionData phoneDescription = await DataManager.GetPhoneBriefingAsync(currentDay, activeBranches);

        if (phoneDescription == null)
        {
            ColorLog.LogWarning($"[PhoneBriefing] Day [{currentDay}] Branch [{branch}] 요청 → 없음(NULL)");
            return;
        }
        ColorLog.LogSuccess($"[PhoneBriefing] Day [{currentDay}] Branch [{branch}] 문장 [{phoneDescription.Length}]개 로드");

        dialoguePublisher.Publish(DialogueChannel.PhoneIncoming, phoneDescription);

        if (currentDay == FIRST_SHOPPING_DAY)
            moneyData.Money += FIRST_SHOPPING_MONEY;
    }
}

public partial class EventScheduler
{
    private const string EPILOGUE_PHONE = "2591_1";

    private readonly Dictionary<int, StoryScene> AFTER_SURVIVAL_SCENES = new Dictionary<int, StoryScene>
    {
        { 6, new StoryScene("StoryImage/Scene/690_Vera_Return", "MONOLOGUE_690") },
        { 9, new StoryScene("StoryImage/Scene/990_Vera_Return", "MONOLOGUE_990") },
        { 14, new StoryScene("StoryImage/Scene/1490_Vera_Return", "MONOLOGUE_1490") },
        { 23, new StoryScene("StoryImage/Scene/2390_Tailor_Return", "MONOLOGUE_2390") }
    };
    private readonly Dictionary<int, StoryScene> DAWN_SCENES = new Dictionary<int, StoryScene>
    {
        { 23, new StoryScene("StoryImage/Scene/2300_Export_Scandal_Newspaper", "MONOLOGUE_2300") },
        { 25, new StoryScene("StoryImage/Scene/2500_Government_Vessels_Approach", "MONOLOGUE_2500") }
    };
    private readonly StoryScene[] EPILOGUE_BEFORE_PHONE =
    {
        new StoryScene(null, "RESCUE_2550_1"),
        new StoryScene(null, "MONOLOGUE_2550"),
        new StoryScene("StoryImage/Scene/2550_Player_Rescue", null),
        new StoryScene("StoryImage/Scene/2590_Vera_Family_Safe", "MONOLOGUE_2590")
    };
    private readonly StoryScene[] EPILOGUE_AFTER_PHONE =
    {
        new StoryScene(null, "MONOLOGUE_2599"),
        new StoryScene("StoryImage/Scene/2599_Empty_Checkpoint", null)
    };

    private UniTaskCompletionSource phoneEndSource;

    [Inject] private StoryScenePlayer storyScenePlayer;
    [Inject] private EndingCheckerContainer endingCheckerContainer;

    private void HandlePhoneDialogueEnd()
    {
        phoneEndSource?.TrySetResult();
    }

    private async UniTask PlayScenesAsync(StoryScene[] scenes)
    {
        foreach (StoryScene scene in scenes)
            await storyScenePlayer.PlayAsync(scene, default);
    }

    private async UniTask PlayEpilogueAsync()
    {
        await PlayScenesAsync(EPILOGUE_BEFORE_PHONE);

        phoneEndSource = new UniTaskCompletionSource();
        if (await PublishForcedPhoneAsync(EPILOGUE_PHONE))
            await phoneEndSource.Task;
        phoneEndSource = null;

        await PlayScenesAsync(EPILOGUE_AFTER_PHONE);

        if (endingCheckerContainer.TryCheckEnding(out EndingChecker endingChecker))
            await endingCheckerContainer.OpenEndingWindowAsync(endingChecker);
    }

    private async UniTask PlaySceneAsync(Dictionary<int, StoryScene> scenes, int targetDay)
    {
        if (scenes.TryGetValue(targetDay, out StoryScene scene))
            await storyScenePlayer.PlayAsync(scene, default);
    }
}

public partial class EventScheduler
{
    [Inject] private IPublisher<RadioSchedule> radioDataPublisher;

    private async UniTaskVoid PublishRadioData(int currentDay)
    {
        List<RadioData> radioDataList = await DataManager.GetRadioData(currentDay);
        
        if (radioDataList == null)
        {
            ColorLog.LogWarning($"[RadioData] Day [{currentDay}] 요청 → 없음(NULL)");
            radioDataList = new List<RadioData>();
        }
        else
            ColorLog.LogSuccess($"[RadioData] Day [{currentDay}] 채널 [{radioDataList.Count}]개 로드");

        radioDataPublisher.Publish(new RadioSchedule { channels = radioDataList });
    }
}

public partial class EventScheduler
{
    private const string ALL_DOCUMENTS_PHONE = "220_1";
    private const int ALL_DOCUMENTS_PHONE_DAY = 2;

    private readonly (DocumentType type, string phoneId)[] FIRST_DOCUMENT_PHONES =
    {
        (DocumentType.IDCard, "80001_1"),
        (DocumentType.WeaponPermit, "80005_1"),
        (DocumentType.EntryPermit, "80006_1"),
        (DocumentType.DispatchOrder, "80007_1")
    };
    private readonly Dictionary<string, string> FIRST_SEARCH_TAB_PHONES = new Dictionary<string, string>
    {
        { "ITEM_01", "80101_1" },
        { "ITEM_02", "80101_1" },
        { "ITEM_03", "80101_1" },
        { "ITEM_05", "80101_1" },
        { "DEPARTURE_02", "80102_1" },
        { "DEPARTURE_06", "80102_1" },
        { "ITEM_04", "80102_1" }
    };
    private readonly HashSet<string> ANNOUNCED_PHONES = new HashSet<string>();
    private readonly HashSet<DocumentType> ANNOUNCED_DOCUMENTS = new HashSet<DocumentType>();

    private void HandleSearchTabHover(string tabKey)
    {
        if (FIRST_SEARCH_TAB_PHONES.TryGetValue(tabKey, out string phoneId) && ANNOUNCED_PHONES.Add(phoneId))
            PublishForcedPhoneAsync(phoneId).Forget();
    }

    public void MarkDocumentAnnounced(NPCData npcData)
    {
        foreach ((DocumentType type, string _) in FIRST_DOCUMENT_PHONES)
        {
            if (npcData.npcDocumentInventory.HasDocument(type))
                ANNOUNCED_DOCUMENTS.Add(type);
        }
    }

    public void HandleDocumentSubmitted(DocumentType documentType)
    {
        foreach ((DocumentType type, string phoneId) in FIRST_DOCUMENT_PHONES)
        {
            if (type == documentType && ANNOUNCED_DOCUMENTS.Add(type))
                PublishForcedPhoneAsync(phoneId).Forget();
        }
    }

    public void HandleAllDocumentsSubmitted()
    {
        if (day.DisplayDay == ALL_DOCUMENTS_PHONE_DAY && ANNOUNCED_PHONES.Add(ALL_DOCUMENTS_PHONE))
            PublishForcedPhoneAsync(ALL_DOCUMENTS_PHONE).Forget();
    }
}