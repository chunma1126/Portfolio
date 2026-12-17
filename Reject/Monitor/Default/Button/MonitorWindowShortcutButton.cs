using UnityEngine;
using VContainer;

public abstract class MonitorWindowShortcutButton : MonitorButton, IVisible
{
    protected bool isShow;

    public bool IsShow => isShow;
    public Vector2 LastWindowPosition = new Vector2(0,0);

    public abstract void Show();
    public virtual void Hide() { }

    public abstract void Hide(IMonitorWindow window);
    public abstract void NotifyClosed();
    
    public virtual void Init(WindowMonitorBase window)
    {

    }
}

public class MonitorWindowShortcutButton<T> : MonitorWindowShortcutButton where T : Component, IMonitorWindow
{
    protected MonitorWindowManager windowManager;
    protected T currentWindow;
        
    [SerializeField] protected T monitorWindow;

    [Inject]
    private void Configure(MonitorWindowManager manager)
    {
        windowManager = manager;
    }

    protected override void OnClick()
    {
        bool shouldShow = !isShow || currentWindow == null;

        if (shouldShow)
        {
            Show();
            return;
        }

        if (currentWindow.IsMinimized)
        {
            currentWindow.Restore();
            return;
        }

        Hide(currentWindow);
    }

    public override void Show()
    {
        bool isAlreadyOpen = isShow && currentWindow != null;
        if (isAlreadyOpen)
        {
            if (currentWindow.IsMinimized)
                currentWindow.Restore();
            return;
        }

        isShow = true;
        currentWindow = windowManager.Open(monitorWindow,this);
    }

    public override void Hide(IMonitorWindow window)
    {
        if (window != null)
            windowManager.Close(window);
    }
    
    public override void NotifyClosed()
    {
        if (currentWindow != null)
            LastWindowPosition = currentWindow.RectTransform.anchoredPosition;

        isShow = false;
        currentWindow = null;
    }
}