using VContainer;

public class DefaultEndingChecker : EndingChecker
{
    [Inject] private Day day;
    
    protected override string EndingName => "NormalEnding";
    public override bool IsGameOver => false;       
    public override bool IsTriggered()
    {
        return day.IsLastDay;
    }
}