using UnityEngine.Events;
using MessagePipe;
using VContainer;

public class WindowMonitor : WindowBase
{
    private UnityAction upButton;
    private UnityAction downButton;

    [Inject] private IPublisher<BooleanEventType, bool> monitorFocusPublisher;

    public void SetData(UnityAction goDeskCallback, UnityAction goMonitorCallback)
    {
        downButton = goDeskCallback;
        upButton = goMonitorCallback;
    }
    
    private void OnDestroy()
    {
        downButton = null;
        upButton = null;
    }

    public override void Show()
    {
        base.Show();
        monitorFocusPublisher.Publish(BooleanEventType.MonitorFocus, true);
    }

    public override void Hide()
    {
        monitorFocusPublisher.Publish(BooleanEventType.MonitorFocus, false);
        base.Hide();
    }

    public void ClickUpButton()
    {
        upButton.Invoke();
    }
    
    public void ClickDownButton()
    {
        downButton.Invoke();
    }
}