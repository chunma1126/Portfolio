public struct Program
{
    public IMonitorWindow MonitorWindow { get; }
    public MonitorWindowShortcutButton MonitorWindowShortcutButton { get; }
    public TaskButton TaskButton { get; }
    
    public Program(IMonitorWindow monitorWindow, MonitorWindowShortcutButton monitorWindowShortcutButton, TaskButton taskButton)
    {
        MonitorWindow = monitorWindow;
        MonitorWindowShortcutButton = monitorWindowShortcutButton;
        TaskButton = taskButton;
    }
}