using Object = UnityEngine.Object;
using System.Collections.Generic;
using VContainer.Unity;
using UnityEngine;
using VContainer;
using System;
using System.Linq;
using Utils;

public enum WindowLayer
{
    Bottom,
    Top
}

public class ScreenWindowManager : IDisposable
{
    private readonly Dictionary<WindowType, WindowBase> PREFABS;
    private readonly Dictionary<WindowType, WindowBase> ACTIVE_WINDOWS;
    private readonly Dictionary<WindowLayer,Transform>  WINDOW_PARENT_LAYERS;
        
    private readonly IObjectResolver RESOLVER;
    
    public ScreenWindowManager(WindowBase[] windowBases, Dictionary<WindowLayer,Transform> parent, IObjectResolver resolver)
    {
        WINDOW_PARENT_LAYERS = parent;
        RESOLVER = resolver;
        ACTIVE_WINDOWS = new Dictionary<WindowType, WindowBase>();
        
        PREFABS = new Dictionary<WindowType, WindowBase>();
        foreach (var item in windowBases)
        {
            PREFABS.Add(item.GetWindowType(), item);
        }
        
        CheckingRegisterWindow();
    }
    
    private void CheckingRegisterWindow()
    {
        bool isRegisterAllWindow = true;
        foreach (WindowType item in Enum.GetValues(typeof(WindowType)))
        {
            if (item == WindowType.None)
                continue;
            
            if (!PREFABS.ContainsKey(item))
            {
                isRegisterAllWindow = false;
                ColorLog.LogWarning($"[{nameof(UIManager)}] {item}이 UI Manager에 등록 되지 않았습니다!");
            }
        }
        if(isRegisterAllWindow)
            ColorLog.LogSuccess($"[{nameof(UIManager)}] 모든 Window가 UI Manager에 등록 됐습니다!");
    }
    
    private void SortingWindow()
    {
        var windowList = ACTIVE_WINDOWS.Values.ToList();
        for (int i = 0; i < windowList.Count - 1; i++)
        {
            for (int j = 0; j < windowList.Count - 1 - i; j++)
            {
                if (windowList[j].SortingOrder > windowList[j + 1].SortingOrder)
                {
                    var temp = windowList[j];
                    windowList[j] = windowList[j + 1];
                    windowList[j + 1] = temp;
                }
            }
        }
        
        for (int i = 0; i < windowList.Count; i++)
        {
            windowList[i].transform.SetSiblingIndex(i);
        }
    }
            
    public WindowBase Open(WindowType windowType,WindowLayer layer =  WindowLayer.Top)
    {
        if (ACTIVE_WINDOWS.TryGetValue(windowType, out var window))
        {
            return window;
        }
        
        if (PREFABS.TryGetValue(windowType, out WindowBase prefab))
        {
            WindowBase instance = Object.Instantiate(prefab, WINDOW_PARENT_LAYERS[layer]);
            RESOLVER.InjectGameObject(instance.gameObject);
            ACTIVE_WINDOWS[windowType] = instance;
            SortingWindow();
            
            instance.Init();
            instance.gameObject.SetActive(true);
            instance.Show();
                            
            return instance;
        }
        Debug.LogError("[ScreenWindowManager] : windowType is null");
        return null;
    }
    
    public T Open<T>(WindowType windowType,WindowLayer layer = WindowLayer.Top) where T : WindowBase
    {
        return Open(windowType,layer) as T;
    }
    
    public void Close(WindowType windowType)
    {
        if (!ACTIVE_WINDOWS.Remove(windowType, out WindowBase window))
            return;

        window.Hide();
    }
    
    public bool IsAlreadyOpenWindow(WindowType windowType)
    {
        return ACTIVE_WINDOWS.ContainsKey(windowType);
    }
    
    public void Dispose()
    {
        PREFABS.Clear();
        ACTIVE_WINDOWS.Clear();
    }
}