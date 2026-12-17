using VContainer;

public class WindowTitle : WindowBase
{
    [Inject] private PlayerCameraController playerCameraController;
        
    public float HideDuration => hideFadeDuration;
    
    public override void Init()
    {
        base.Init();
        playerCameraController.SetTitleRotation();
    }

    public override void Show()
    {
        GetComponent<BGMPlayer>().Play();
        base.Show();
    }
}