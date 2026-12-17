using VContainer;

public class HangerEndingChecker : EndingChecker
{
    [Inject] private PlayerHunger playerHunger;

    protected override string EndingName => "PlayerHangerEnding";
    public override bool IsGameOver => true;
    public override string PlayerMonologueKey => PlayerHunger.MEAL_STARVED_MONOLOGUE;

    public override bool IsTriggered()
    {
        return playerHunger.IsStarved;
    }
}