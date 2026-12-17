using UnityEngine.Events;
using UnityEngine;

public class UnityEventMonitorButton : MonitorButton
{
    public UnityEvent unityEvent;

    [SerializeField] private SFXPlayer clickSound;

    protected override void OnClick()
    {
        clickSound.Play();
        unityEvent?.Invoke();
    }
    
    protected override void OnDestroy()
    {
        unityEvent.RemoveAllListeners();
        base.OnDestroy();
    }
}