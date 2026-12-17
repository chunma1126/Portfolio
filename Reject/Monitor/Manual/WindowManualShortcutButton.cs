using System;
using MessagePipe;
using UnityEngine;
using VContainer;

public class WindowManualShortcutButton : MonitorWindowShortcutButton<WindowManual>
{
    private IDisposable npcDataSubscription;

    [Inject]
    private void Configure(ISubscriber<NPCData> npcDataSubscriber)
    {
        npcDataSubscription = npcDataSubscriber.Subscribe(HandleNpcData);
    }

    protected override void OnDestroy()
    {
        npcDataSubscription?.Dispose();
        base.OnDestroy();
    }

    private void HandleNpcData(NPCData npcData)
    {
        LastWindowPosition = Vector2.zero;
    }

    public override void Init(WindowMonitorBase window)
    {
        window.SetPosition(LastWindowPosition);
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
        currentWindow = windowManager.Open(monitorWindow,this,w=>w.Init().Forget());
    }
} 