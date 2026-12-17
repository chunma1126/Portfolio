using VContainer;

public class NoMoneyEndingChecker : EndingChecker
{
    public const int ENDING_COUNT = 3;
    
    [Inject] private MoneyData moneyData;
    protected override string EndingName => "NormalEnding";
    public override bool IsGameOver => false;
    public override bool IsTriggered()
    {
        return moneyData.NoMoneyCounter.Count >= ENDING_COUNT;
    }
}