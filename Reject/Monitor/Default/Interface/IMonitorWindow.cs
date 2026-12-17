using UnityEngine;
using System;

public interface IMonitorWindow : IVisible, IRectTransform
{
    public bool CanClose { get; }
    public bool IsMinimized { get; }
    public string WindowName { get; }

    public float ShowDuration { get; }
    public float HideDuration { get; }

    public event Action<bool> OnMinimizedChanged;
    public event Action OnFocused;
    
    void Init(RectTransform parent, MonitorWindowShortcutButton shortcutButton);
    void Focus();
    void Minimize();
    void Restore();
}