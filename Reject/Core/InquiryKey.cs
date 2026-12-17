using System;

// 키 = NPCDescription 시트 컬럼명 = PlayerDescription 시트 Type 값. 동작 + 대상 조합으로 만든다.
// ponytail: 클릭/로드 단위 할당이라 캐시 없음. 프레임 단위로 바뀌면 그때 캐시
public static class InquiryKey
{
    public const string WRONG = "Wrong";
    public const string REQUIRE = "Require";
    public const string HAS_NO = "HasNo";
    public const string NO_ENTRY = "NoEntry";
    public const string REJECT = "Reject";
    public const string REBUT = "Rebut";

    public const string ASK_VISIT_PURPOSE = "AskVisitPurpose";
        
    public static readonly InspectionCategory[] CATEGORIES = (InspectionCategory[])Enum.GetValues(typeof(InspectionCategory));
    public static readonly DocumentType[] DOCUMENTS = (DocumentType[])Enum.GetValues(typeof(DocumentType));

    public static string Wrong(InspectionCategory category) => WRONG + category;
    public static string Require(DocumentType document) => REQUIRE + document;
    public static string HasNo(DocumentType document) => HAS_NO + document;
    public static string NoEntry(DocumentType document) => NO_ENTRY + document;
    public static string Reject(DocumentType document) => REJECT + document;
    public static string Rebut(string key) => REBUT + key;
    public static string Document(DocumentType document, bool hasDocument) => hasDocument ? Require(document) : HasNo(document);

    public static bool TryGetDocument(string key, string verb, out DocumentType document)
    {
        foreach (DocumentType candidate in DOCUMENTS)
        {
            if (candidate != DocumentType.None && key == verb + candidate)
            {
                document = candidate;
                return true;
            }
        }

        document = DocumentType.None;
        return false;
    }
}