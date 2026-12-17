using Object = UnityEngine.Object;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using VContainer.Unity;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;
using Utils;

public class MonitorWindowManager : IDisposable
{
    private readonly Dictionary<Type,Program> PROGRAM_DICTIONARY;
    
    private readonly IDisposable JUDGMENT_SUBSCRIPTION;
    private readonly IDisposable MONITOR_WINDOW_SUBSCRIPTION;
    private readonly IObjectResolver RESOLVER;
    
    private readonly TaskList TASK_LIST;
    private readonly InputReader INPUT_READER;
    private readonly Dictionary<WindowLayer, RectTransform> WINDOW_PARENT;
        
    private IMonitorWindow focusedWindow;
    
    public MonitorWindowManager(ISubscriber<WindowMonitorBase> monitorWindowSubscriber, ISubscriber<JudgmentType> judgmentSubscriber, Dictionary<WindowLayer,RectTransform> windowParent, TaskList taskList, IObjectResolver resolver,InputReader inputReader)
    {
        WINDOW_PARENT = windowParent;
        TASK_LIST = taskList;
        RESOLVER = resolver;
        INPUT_READER = inputReader;
        MONITOR_WINDOW_SUBSCRIPTION = monitorWindowSubscriber.Subscribe(Close);
        JUDGMENT_SUBSCRIPTION = judgmentSubscriber.Subscribe(HandleCloseAll);
        INPUT_READER.OnMonitorWindowCloseEvent += CloseFocused;
        
        PROGRAM_DICTIONARY = new Dictionary<Type, Program>(5);
    }
    
    //버튼을 눌렀을때 바로 hide all하기 위해서 어쩔수 없이 매개변수를 받아야 함. judgementEvent에 등록을 하기 위해서..
    private void HandleCloseAll(JudgmentType type)
    {
        CloseAll();
    }

    private void CloseFocused()
    {
        if (focusedWindow == null || !focusedWindow.CanClose)
            return;
        
        Close(focusedWindow);
    }
    
    private void CloseProgram(Program program,bool forceClose = false)
    {
        if (!forceClose && !program.MonitorWindow.CanClose)
            return;
        
        if (program.MonitorWindowShortcutButton != null)
            program.MonitorWindowShortcutButton.NotifyClosed();
        
        Object.Destroy(program.TaskButton.gameObject);
        
        bool isWindowAlive = (program.MonitorWindow as Object) != null;
        if (isWindowAlive)
            program.MonitorWindow.Hide();
    }

    private async UniTaskVoid FocusTopWindow(float delay = 0)
    {
        await UniTask.WaitForSeconds(delay);
        
        if (PROGRAM_DICTIONARY.Values.Count <= 0)
            return;
        
        IMonitorWindow topWindow = null;
        int topSiblingIndex = -1;
                
        foreach (var program in PROGRAM_DICTIONARY.Values)
        {
            bool isAlive = (program.MonitorWindow as UnityEngine.Object) != null;
            if (!isAlive || program.MonitorWindow.IsMinimized)
                continue;
                        
            int siblingIndex = program.MonitorWindow.RectTransform.GetSiblingIndex();
            if (siblingIndex > topSiblingIndex)
            {
                topSiblingIndex = siblingIndex;
                topWindow = program.MonitorWindow;
            }
        }

        topWindow?.Focus();
    }

    public void CloseAll()
    {
        focusedWindow = null;
        var programs = new List<Program>(PROGRAM_DICTIONARY.Values);
        PROGRAM_DICTIONARY.Clear();
        
        foreach (var program in programs)
        {
            CloseProgram(program,true);
        }
    }
    
    public T Open<T>(T prefab,MonitorWindowShortcutButton shortcutButton, Action<T> init = null,WindowLayer windowLayer = WindowLayer.Bottom) where T : Component, IMonitorWindow
    {
        if (PROGRAM_DICTIONARY.TryGetValue(prefab.GetType(), out var openedProgram))
        {
            if(openedProgram.MonitorWindow.CanClose)
                Close(openedProgram.MonitorWindow);
            return null;
        }
        
        T window = GameObject.Instantiate(prefab, WINDOW_PARENT[windowLayer]);
        RESOLVER.InjectGameObject(window.gameObject);
        window.transform.SetAsLastSibling();
        window.Init(WINDOW_PARENT[windowLayer], shortcutButton);
        init?.Invoke(window);
        window.Show();
        window.OnFocused += () => focusedWindow = window;
        focusedWindow = window;

        TaskButton taskButton = TASK_LIST.CreateTaskButton(window);
        PROGRAM_DICTIONARY.Add(prefab.GetType(), new Program(window, shortcutButton, taskButton));

        return window;
    }

    public void Close(IMonitorWindow window)
    {
        Type windowType = window.GetType();
        bool isRegistered = PROGRAM_DICTIONARY.TryGetValue(windowType, out var program) && program.MonitorWindow == window;
        if (!isRegistered)
            return;
        
        PROGRAM_DICTIONARY.Remove(windowType);

        if (focusedWindow == window)
        {
            focusedWindow = null;
        }
        CloseProgram(program);
        FocusTopWindow(window.HideDuration).Forget();
    }
    
    public void Dispose()
    {
        MONITOR_WINDOW_SUBSCRIPTION.Dispose();
        JUDGMENT_SUBSCRIPTION.Dispose();
        INPUT_READER.OnMonitorWindowCloseEvent -= CloseFocused;
    }
}