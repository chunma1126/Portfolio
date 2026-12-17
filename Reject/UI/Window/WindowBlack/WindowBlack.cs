using Cysharp.Threading.Tasks;
using VContainer;

public class WindowBlack : WindowBase
{
    [Inject] private ScreenWindowManager screenWindowManager;
            
    public float ShowDuration => showFadeDuration;
    
    public override void Show()
    {
        base.Show();
        
        AutoHide().Forget();
    }

    private async UniTaskVoid AutoHide()
    {
        await UniTask.WaitForSeconds(showFadeDuration);
        GetComponent<SoundPlayer>().Play();
        screenWindowManager.Close(WindowType.Black);
    }
}