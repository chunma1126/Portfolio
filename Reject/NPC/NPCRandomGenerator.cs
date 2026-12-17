using Random = UnityEngine.Random;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;

public static class NPCRandomGenerator
{
    public class NPCDraft
    {
        public string name;
        public Gender gender;
        public NPCAppearanceSO appearance;
        public int faceSeed;
        public int idFaceSeed;
        public NPCDescriptionType descriptionType;
        public VisitPurposeType visitPurpose;

        public bool hasIDCard = true;
        public Gender idGender;
        public int birthDate;
        public bool isBeliever;
        public OriginType origin;

        public bool hasBoatTicket = true;
        public string ticketName;
        public int boardingDate;
        public int issueDate;
        public bool isWillingToPayFine;

        public bool hasDispatchOrder;
        public DispatchOrderSymbolSO stamp;
        public int dispatchDate;

        public bool hasEntryPermit;
        public string permitName;
        public int expireDate;
        public VisitPurposeType permitVisitPurpose;

        public int bodyItemCount;
        public int itemInspectionItemCount;

        public List<string> rebuttableInquiries = new List<string>();
    }

    public struct Options
    {
        public NPCRandomConfig.NPCTypePreset preset;
        public bool hasError;
        public bool hasRebut;
        public bool hasFine;
    }

    private struct Context
    {
        public NPCRandomConfig config;
        public int today;
        public Options options;
    }

    // inquiry == null 이면 번복 불가 오류
    private struct ErrorOption
    {
        public string inquiry;
        public Action apply;
    }

    private const int DAYS_IN_YEAR = 365;

    private static readonly OriginType[] ALL_ORIGINS = (OriginType[])Enum.GetValues(typeof(OriginType));
    private static readonly VisitPurposeType[] ALL_VISIT_PURPOSES = (VisitPurposeType[])Enum.GetValues(typeof(VisitPurposeType));
    private static readonly NPCItemPosition[] ALL_ITEM_POSITIONS = (NPCItemPosition[])Enum.GetValues(typeof(NPCItemPosition));

    #region Generate

    private static void ApplyPreset(NPCDraft draft, NPCRandomConfig.NPCTypePreset preset)
    {
        if (preset == null)
            return;

        draft.hasIDCard = preset.hasIDCard;
        draft.hasBoatTicket = preset.hasBoatTicket;
        draft.hasDispatchOrder = preset.hasDispatchOrder;
        draft.hasEntryPermit = preset.hasEntryPermit;
    }

    private static void FillIdentity(NPCDraft draft, Context context)
    {
        NPCRandomConfig config = context.config;
        draft.gender = Random.value < 0.5f ? Gender.Male : Gender.Female;
        bool isMale = draft.gender == Gender.Male;
        draft.name = Pick(isMale ? config.maleNames : config.femaleNames);
        draft.faceSeed = RandomInRange(config.faceSeedRange);
        draft.idFaceSeed = draft.faceSeed;
        draft.idGender = draft.gender;
        draft.descriptionType = (NPCDescriptionType)Random.Range(1, Enum.GetValues(typeof(NPCDescriptionType)).Length);
        draft.visitPurpose = Pick(ALL_VISIT_PURPOSES);

        DateTime today = DateTimeController.ToDateTime(context.today);
        DateTime birth = today.AddYears(-RandomInRange(config.ageRange)).AddDays(-Random.Range(0, DAYS_IN_YEAR));
        draft.birthDate = DateTimeController.ToDateInt(birth);
        draft.appearance = PickAppearance(config, isMale, GetAge(birth, today));
        draft.isBeliever = Random.value < config.believerChance;

        NPCRandomConfig.NPCTypePreset preset = context.options.preset;
        draft.origin = preset == null ? Pick(ALL_ORIGINS) : Pick(preset.origins);
    }

    private static void FillDocuments(NPCDraft draft, Context context)
    {
        NPCRandomConfig config = context.config;
        int today = context.today;

        draft.ticketName = draft.name;
        draft.boardingDate = today;
        draft.issueDate = DateTimeController.AddDays(today, -RandomInRange(config.issueDaysBeforeRange));
        draft.isWillingToPayFine = false;
        // if (context.options.hasFine && draft.hasBoatTicket)
        // {
        //     draft.boardingDate = DateTimeController.AddDays(today, RandomSignedOffset(config));
        //     draft.isWillingToPayFine = true;
        // }

        draft.stamp = Pick(config.stamps);
        draft.dispatchDate = today;

        draft.permitName = draft.name;
        draft.expireDate = DateTimeController.AddDays(today, RandomInRange(config.expireDaysAfterRange));
        draft.permitVisitPurpose = draft.visitPurpose;
    }

    private static void FillItems(NPCDraft draft, Context context)
    {
        NPCRandomConfig config = context.config;
        draft.bodyItemCount = Mathf.Min(RandomInRange(config.bodyItemCountRange), ALL_ITEM_POSITIONS.Length);
        draft.itemInspectionItemCount = RandomInRange(config.itemInspectionItemCountRange);
    }

    private static List<ErrorOption> BuildErrorOptions(NPCDraft draft, Context context)
    {
        NPCRandomConfig config = context.config;
        int today = context.today;
        List<ErrorOption> options = new List<ErrorOption>();

        if (draft.hasIDCard)
        {
            options.Add(new ErrorOption { inquiry = InquiryKey.Wrong(InspectionCategory.Face), apply = () => draft.idFaceSeed = DifferentInt(draft.faceSeed, config.faceSeedRange) });
            options.Add(new ErrorOption { inquiry = InquiryKey.Wrong(InspectionCategory.Gender), apply = () => draft.idGender = draft.gender == Gender.Male ? Gender.Female : Gender.Male });
            options.Add(new ErrorOption { inquiry = InquiryKey.Wrong(InspectionCategory.BirthDate), apply = () => draft.birthDate = DateTimeController.AddDays(today, RandomInRange(config.wrongDateOffsetRange)) });
        }

        if (draft.hasBoatTicket)
        {
            options.Add(new ErrorOption { inquiry = InquiryKey.Wrong(InspectionCategory.Name), apply = () => draft.ticketName = DifferentName(config, draft.gender, draft.name) });
            if (!context.options.hasFine)
                options.Add(new ErrorOption { inquiry = null, apply = () => ApplyUnpaidBoardingDateError(draft, context) });
        }

        if (draft.hasDispatchOrder)
        {
            options.Add(new ErrorOption { inquiry = InquiryKey.Wrong(InspectionCategory.DispatchDate), apply = () => draft.dispatchDate = DateTimeController.AddDays(today, RandomSignedOffset(config)) });
            if (config.forgedStamp != null)
                options.Add(new ErrorOption { inquiry = null, apply = () => draft.stamp = config.forgedStamp });
        }

        if (draft.hasEntryPermit)
        {
            options.Add(new ErrorOption { inquiry = InquiryKey.Wrong(InspectionCategory.Name), apply = () => draft.permitName = DifferentName(config, draft.gender, draft.name) });
            options.Add(new ErrorOption { inquiry = null, apply = () => draft.expireDate = DateTimeController.AddDays(today, -RandomInRange(config.expiredDaysRange)) });
            options.Add(new ErrorOption { inquiry = null, apply = () => draft.permitVisitPurpose = DifferentVisitPurpose(draft.visitPurpose) });
        }

        return options;
    }

    // 탑승일 어긋남은 벌금으로 처리되므로 번복 대상이 아님. 벌금을 안 내야 진짜 오류
    private static void ApplyUnpaidBoardingDateError(NPCDraft draft, Context context)
    {
        draft.boardingDate = DateTimeController.AddDays(context.today, RandomSignedOffset(context.config));
        draft.isWillingToPayFine = false;
    }

    // 번복 가능한 오류(inquiry != null)만 번복 대상. 오류+번복이면 번복 안 되는 진짜 오류를 하나 더 얹어 불합격 유지
    private static void ApplyErrors(NPCDraft draft, Context context)
    {
        draft.rebuttableInquiries.Clear();
        List<ErrorOption> options = BuildErrorOptions(draft, context);

        if (context.options.hasRebut)
        {
            ErrorOption rebutTarget = Pick(options.Where(option => option.inquiry != null).ToList());
            if (rebutTarget.apply != null)
            {
                rebutTarget.apply();
                draft.rebuttableInquiries.Add(rebutTarget.inquiry);
            }
        }

        if (!context.options.hasError)
            return;

        ErrorOption error = Pick(options.Where(option => !draft.rebuttableInquiries.Contains(option.inquiry)).ToList());
        error.apply?.Invoke();
    }

    private static VisitPurposeType DifferentVisitPurpose(VisitPurposeType current)
    {
        VisitPurposeType[] candidates = ALL_VISIT_PURPOSES.Where(purpose => purpose != current).ToArray();
        return candidates.Length == 0 ? current : Pick(candidates);
    }

    private static NPCAppearanceSO PickAppearance(NPCRandomConfig config, bool isMale, int age)
    {
        bool isOld = age >= config.oldAgeThreshold;
        if (isMale)
            return isOld ? config.maleOldAppearance : config.maleYoungAppearance;

        return isOld ? config.femaleOldAppearance : config.femaleYoungAppearance;
    }

    private static int GetAge(DateTime birth, DateTime today)
    {
        int age = today.Year - birth.Year;
        if (birth > today.AddYears(-age))
            age--;

        return age;
    }

    private static int RandomSignedOffset(NPCRandomConfig config)
    {
        int offset = RandomInRange(config.wrongDateOffsetRange);
        return Random.value < 0.5f ? -offset : offset;
    }

    private static string DifferentName(NPCRandomConfig config, Gender gender, string current)
    {
        string[] pool = gender == Gender.Male ? config.maleNames : config.femaleNames;
        string[] candidates = pool.Where(name => name != current).ToArray();
        return candidates.Length == 0 ? current + "2" : Pick(candidates);
    }

    private static int DifferentInt(int current, Vector2Int range)
    {
        int value = RandomInRange(range);
        if (value != current)
            return value;

        return value == range.y ? range.x : value + 1;
    }

    private static int RandomInRange(Vector2Int range)
    {
        return Random.Range(range.x, range.y + 1);
    }

    private static T Pick<T>(IReadOnlyList<T> pool)
    {
        if (pool == null || pool.Count == 0)
        {
            Debug.LogWarning("[NPCRandomGenerator] 풀이 비어 있습니다. NPCRandomConfig를 확인하세요.");
            return default;
        }

        return pool[Random.Range(0, pool.Count)];
    }
    
    #endregion

    #region Build (런타임 메모리 SO)

    private static T CreateRuntime<T>(string name) where T : ScriptableObject
    {
        T instance = ScriptableObject.CreateInstance<T>();
        instance.name = name;
        instance.hideFlags = HideFlags.DontSave;
        return instance;
    }

    private static TField CreateField<TField, TValue>(InspectionCategory category, TValue value) where TField : InspectionFieldSO<TValue>
    {
        TField field = CreateRuntime<TField>(category.ToString());
        field.SetCategory(category);
        field.SetValue(value);
        return field;
    }

    private static IDCardData BuildIDCard(NPCDraft draft)
    {
        IDCardData idCard = CreateRuntime<IDCardData>($"{draft.name}_IDCard");
        idCard.faceSeed = CreateField<IntFieldSO, int>(InspectionCategory.Face, draft.idFaceSeed);
        idCard.npcName = CreateField<StringFieldSO, string>(InspectionCategory.Name, draft.name);
        idCard.gender = CreateField<GenderFieldSO, Gender>(InspectionCategory.Gender, draft.idGender);
        idCard.birthDate = CreateField<DateFieldSO, int>(InspectionCategory.BirthDate, draft.birthDate);
        idCard.isBeliever = CreateField<BooleanFieldSO, bool>(InspectionCategory.Believer, draft.isBeliever);
        idCard.origin = CreateField<OriginFieldSO, OriginType>(InspectionCategory.Origin, draft.origin);
        return idCard;
    }

    private static BoatTicketData BuildBoatTicket(NPCDraft draft)
    {
        BoatTicketData ticket = CreateRuntime<BoatTicketData>($"{draft.name}_BoatTicket");
        ticket.npcName = CreateField<StringFieldSO, string>(InspectionCategory.Name, draft.ticketName);
        ticket.boardingDate = CreateField<DateFieldSO, int>(InspectionCategory.BoardingDate, draft.boardingDate);
        ticket.issueDate = CreateField<DateFieldSO, int>(InspectionCategory.IssueDate, draft.issueDate);
        ticket.IsWillingToPayFine = draft.isWillingToPayFine;
        return ticket;
    }

    private static DispatchOrderData BuildDispatchOrder(NPCDraft draft)
    {
        DispatchOrderData dispatchOrder = CreateRuntime<DispatchOrderData>($"{draft.name}_DispatchOrder");
        dispatchOrder.dispatchOrderStamp = draft.stamp;
        //dispatchOrder.dispatchDate = CreateField<DateFieldSO, int>(InspectionCategory.DispatchDate, draft.dispatchDate);
        return dispatchOrder;
    }

    private static EntryPermitData BuildEntryPermit(NPCDraft draft)
    {
        EntryPermitData entryPermit = CreateRuntime<EntryPermitData>($"{draft.name}_EntryPermit");
        entryPermit.npcName = CreateField<StringFieldSO, string>(InspectionCategory.Name, draft.permitName);
        entryPermit.expireDate = CreateField<ExpireDateFieldSO, int>(InspectionCategory.ExpiryDate, draft.expireDate);
        entryPermit.visitPurpose = CreateField<VisitTypeFieldSO, VisitPurposeType>(InspectionCategory.VisitPurpose, draft.permitVisitPurpose);
        return entryPermit;
    }

    #endregion

    public static NPCDraft Generate(NPCRandomConfig config, int today, Options options)
    {
        Context context = new Context { config = config, today = today, options = options };
        NPCDraft draft = new NPCDraft();

        ApplyPreset(draft, options.preset);
        FillIdentity(draft, context);
        FillDocuments(draft, context);
        FillItems(draft, context);
        ApplyErrors(draft, context);
        return draft;
    }

    public static List<NPCItemPosition> RandomItemPositions(int count)
    {
        NPCItemPosition[] pool = (NPCItemPosition[])ALL_ITEM_POSITIONS.Clone();
        count = Mathf.Clamp(count, 0, pool.Length);
        for (int i = 0; i < count; i++)
        {
            int swap = Random.Range(i, pool.Length);
            (pool[i], pool[swap]) = (pool[swap], pool[i]);
        }

        return new List<NPCItemPosition>(new ArraySegment<NPCItemPosition>(pool, 0, count));
    }

    public static Options RandomOptions(NPCRandomConfig config)
    {
        return new Options
        {
            preset = Pick(config.presets),
            hasError = Random.value < config.errorChance,
            hasRebut = Random.value < config.rebutChance,
            hasFine = Random.value < config.fineChance,
        };
    }

    public static NPCData Build(NPCDraft draft)
    {
        NPCData npcData = CreateRuntime<NPCData>(draft.name);
        npcData.appearance = draft.appearance;
        npcData.faceSeed = CreateField<IntFieldSO, int>(InspectionCategory.Face, draft.faceSeed);
        npcData.realGender = CreateField<GenderFieldSO, Gender>(InspectionCategory.Gender, draft.gender);
        npcData.lookGender = npcData.realGender;
        npcData.visitPurpose = draft.visitPurpose;
        npcData.npcDialogueInfo.descriptionType = draft.descriptionType;
        npcData.npcDialogueInfo.rebuttableInquiries = new List<string>(draft.rebuttableInquiries);
        npcData.npcDialogueInfo.specialNPCDialogueID = string.Empty;
        npcData.npcDialogueInfo.specialNPCSpecialDialogueID = string.Empty;
        npcData.npcDocumentInventory.idCard = draft.hasIDCard ? BuildIDCard(draft) : null;
        npcData.npcDocumentInventory.boatTicket = draft.hasBoatTicket ? BuildBoatTicket(draft) : null;
        npcData.npcDocumentInventory.dispatchOrder = draft.hasDispatchOrder ? BuildDispatchOrder(draft) : null;
        npcData.npcDocumentInventory.entryPermit = draft.hasEntryPermit ? BuildEntryPermit(draft) : null;
        npcData.npcItemInventory.SetRandomItems(RandomItemPositions(draft.bodyItemCount), draft.itemInspectionItemCount);
        return npcData;
    }
}