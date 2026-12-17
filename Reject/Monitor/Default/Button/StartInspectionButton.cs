using UnityEngine;
using VContainer;

public class StartInspectionButton : UnityEventMonitorButton
{
    [Inject] private ScreenWindowManager windowManager;
    [Header("MainChanel")]
    [SerializeField] private MainChannel mainChannel;
        
    protected override void OnClick()
    {
        base.OnClick();
        if (windowManager.IsAlreadyOpenWindow(WindowType.Monitor))
        {
            windowManager.Open<WindowMonitor>(WindowType.Monitor,WindowLayer.Bottom).ClickDownButton();
        }
        mainChannel.StartInspection();
        gameObject.SetActive(false);
    }
}