public struct CheckReport
{
    public string inquiry;

    public static CheckReport FromCategory(InspectionCategory category)
    {
        return new CheckReport
        {
            inquiry = InquiryKey.Wrong(category),
        };
    }
}
