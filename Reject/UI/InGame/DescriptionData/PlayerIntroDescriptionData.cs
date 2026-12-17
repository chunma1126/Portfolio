public class PlayerIntroDescriptionData : DescriptionData
{
    public CheckReport checkReport;

    public void Init(CheckReport checkReport)
    {
        this.checkReport = checkReport;
    }
}