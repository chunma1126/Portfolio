using UnityEngine.UI;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class PlayerAim : MonoBehaviour
{
    private Image image;
    private IDisposable mouseModeSubscription;
    
    [Inject]
    private void Configure(ISubscriber<BooleanEventType,bool> subscriber)
    {
        mouseModeSubscription = subscriber.Subscribe(BooleanEventType.MouseMode,HandleMouseMode);
    }
    
    private void Awake()
    {
        image = GetComponent<Image>();
    }
    
    private void OnDestroy()
    {
        mouseModeSubscription.Dispose();
    }
    
    private void HandleMouseMode(bool active)
    {
        image.color = active ? Color.clear : Color.white;
    }
}
