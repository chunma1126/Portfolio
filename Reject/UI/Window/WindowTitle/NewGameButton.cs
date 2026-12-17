using Cysharp.Threading.Tasks;
using VContainer;

public class NewGameButton : ButtonBase
{
    private bool canClick = true;
    
    [Inject] private PhaseManager phaseManager;
    [Inject] private ScreenWindowManager screenWindowManager;
    
    public override void OnClick()
    {
        if (!canClick)
        {
            return;
        }
        
        canClick = false;
        float waitTime = screenWindowManager.Open<WindowTitle>(WindowType.Title).HideDuration;
        screenWindowManager.Close(WindowType.Title);
        DelayChangePhase(waitTime).Forget();
    }
    
    private async UniTaskVoid DelayChangePhase(float waitTime)
    {
        await UniTask.WaitForSeconds(waitTime);
        phaseManager.ChangePhase(GamePhaseState.Briefing);
    }
}