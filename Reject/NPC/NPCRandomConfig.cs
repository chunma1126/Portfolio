using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NPCRandomConfig", menuName = MenuNameHelper.NPC + "/NPCRandomConfig")]
public class NPCRandomConfig : ScriptableObject
{
    [Serializable]
    public class NPCTypePreset
    {
        public string name;
        public bool hasIDCard = true;
        public bool hasBoatTicket;
        public bool hasDispatchOrder;
        public bool hasEntryPermit;
        public OriginType[] origins;
    }

    [Header("기준 (yyyyMMdd)")]
    public int today = 20881111;

    [Header("런타임 자동 생성 확률 (NPCGroupTable 빈 슬롯)")]
    [Range(0f, 1f)] public float errorChance = 0.3f;
    [Range(0f, 1f)] public float rebutChance = 0.2f;
    [Range(0f, 1f)] public float fineChance = 0.2f;

    [Header("NPC 유형 (소지 서류 · 출신)")]
    public NPCTypePreset[] presets =
    {
        new NPCTypePreset { name = "내지인", hasBoatTicket = true, origins = new[] { OriginType.Native } },
        new NPCTypePreset { name = "외지인", hasBoatTicket = true, hasEntryPermit = true, origins = new[] { OriginType.OutlandA, OriginType.OutlandB, OriginType.OutlandC } },
        new NPCTypePreset { name = "외교관", hasDispatchOrder = true, hasEntryPermit = true, origins = new[] { OriginType.OutlandA, OriginType.OutlandB, OriginType.OutlandC } },
    };

    [Header("공통")]
    public string[] maleNames =
    {
        "david", "ryan", "tomas", "colten", "simson", "arlo", "bram", "caleb", "dorian", "elias",
        "felix", "gideon", "hugo", "ivar", "jonas", "kaspar", "leon", "matthias", "nico", "oskar",
        "pavel", "quentin", "rufus", "silas", "theo", "ulric", "viktor", "wendel", "yannick", "zeno",
    };
    public string[] femaleNames =
    {
        "dori", "oli", "timy", "jejus", "benny", "ada", "britta", "clara", "delia", "elke",
        "freya", "greta", "hanna", "ilse", "jana", "katja", "lena", "mira", "nadia", "odette",
        "petra", "rosa", "sigrid", "tilda", "una", "vera", "wilma", "ylva", "zelda", "marit",
    };
    public int oldAgeThreshold = 40;
    public NPCAppearanceSO maleYoungAppearance;
    public NPCAppearanceSO maleOldAppearance;
    public NPCAppearanceSO femaleYoungAppearance;
    public NPCAppearanceSO femaleOldAppearance;
    public Vector2Int faceSeedRange = new Vector2Int(0, 9999);

    [Header("신분증")]
    public Vector2Int ageRange = new Vector2Int(20, 60);
    [Range(0f, 1f)] public float believerChance = 0.5f;

    [Header("배표 (탑승일은 today 고정)")]
    public Vector2Int issueDaysBeforeRange = new Vector2Int(1, 10);

    [Header("파견 증명서 (파견일은 today 고정)")]
    public DispatchOrderSymbolSO[] stamps;
    public DispatchOrderSymbolSO forgedStamp;

    [Header("입항 허가서")]
    public Vector2Int expireDaysAfterRange = new Vector2Int(1, 365);

    [Header("아이템 (개수, 실제 아이템은 런타임 랜덤)")]
    public Vector2Int bodyItemCountRange = new Vector2Int(2, 3);
    public Vector2Int itemInspectionItemCountRange = new Vector2Int(5, 7);

    [Header("오류 (일수)")]
    public Vector2Int wrongDateOffsetRange = new Vector2Int(1, 30);
    public Vector2Int expiredDaysRange = new Vector2Int(1, 30);
}
