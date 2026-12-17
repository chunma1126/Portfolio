using VContainer;

public class NoTrustEndingChecker : EndingChecker
{
    [Inject] private ToDayScoreCounter toDayScoreCounter;
    
    protected override string EndingName => "NoTrustEnding";
    public override bool IsGameOver => false;        
    public override bool IsTriggered()
    {
        return toDayScoreCounter.TrustScore <= 0;
    }
}