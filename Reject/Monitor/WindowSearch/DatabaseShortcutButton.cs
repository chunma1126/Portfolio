using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UnityEngine;
using VContainer;

public class DatabaseShortcutButton : MonitorWindowShortcutButton
{
    private readonly WindowSearch[] WINDOW_LIST = new WindowSearch[3];
    private readonly bool[] isUnlocked = new bool[3];
    private Dictionary<Type,Vector2> lastWindowPositions = new Dictionary<Type, Vector2>();
    private InspectionPhase inspectionPhase;
    private IDisposable npcDataSubscription;

    [Inject] private MonitorWindowManager windowManager;
    [Inject] private Day day;

    [SerializeField] private WindowSearch[] windowSearches;

    [Inject]
    private void Configure(InspectionPhase phase, ISubscriber<NPCData> npcDataSubscriber)
    {
        inspectionPhase = phase;
        inspectionPhase.OnWindowCreatorEvent += Show;
        npcDataSubscription = npcDataSubscriber.Subscribe(HandleNpcData);
    }

    protected override void OnDestroy()
    {
        inspectionPhase.OnWindowCreatorEvent -= Show;
        npcDataSubscription?.Dispose();
        base.OnDestroy();
    }

    private void HandleNpcData(NPCData npcData)
    {
        if (npcData == null)
            return;

        lastWindowPositions.Clear();
        Show();
    }

    private bool IsClosed(IMonitorWindow window) => (window as WindowMonitorBase) == null || !window.IsShow;
    
    private bool IsUnlocked(Dictionary<string, List<SearchLineInfo>> tabs) => tabs.Values.SelectMany(lines => lines).Any(line => line.openDay <= day.CurrentDay);

    private bool IsAllVisible()
    {
        for (int index = 0; index < WINDOW_LIST.Length; index++)
        {
            if (!isUnlocked[index])
                continue;

            if (IsClosed(WINDOW_LIST[index]) || WINDOW_LIST[index].IsMinimized)
                return false;
        }

        return true;
    }

    private async UniTaskVoid ShowAsync()
    {
        var data = await DataManager.GetSearchData();

        for (int index = 0; index < windowSearches.Length; index++)
        {
            isUnlocked[index] = IsUnlocked(data[windowSearches[index].SearchWindowType]);
            if (!isUnlocked[index])
                continue;

            if (IsClosed(WINDOW_LIST[index]))
            {
                Vector2 position = lastWindowPositions.GetValueOrDefault(windowSearches[index].GetType());
                WINDOW_LIST[index] = windowManager.Open(windowSearches[index],this,w=>w.Init(position));
            }
            else if (WINDOW_LIST[index].IsMinimized)
                WINDOW_LIST[index].Restore();
        }
    }

    protected override void OnClick()
    {
        if (IsAllVisible())
            Hide();
        else
            Show();
    }
    
    public override void Show()
    {
        ShowAsync().Forget();
    }
    
    public override void Hide(IMonitorWindow window)
    {
        if (!IsClosed(window))
        {
            lastWindowPositions[window.GetType()] = ((WindowSearch)window).GetPosition();
            windowManager.Close(window);
        }
    }
    
    public override void Hide()
    {
        foreach (var item in WINDOW_LIST)
        {
            if (!IsClosed(item))
            {
                lastWindowPositions[item.GetType()] = item.GetPosition();
                windowManager.Close(item);
            }
        }
    }
    
    public override void NotifyClosed()
    {

    }
}