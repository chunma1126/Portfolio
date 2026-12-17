using System;
using MessagePipe;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class ScrollRectLocker : MonoBehaviour
{
    private IDisposable scaSubscription;
    private ScrollRect scrollRect;
        
    [Inject]
    private void Configure(ISubscriber<BooleanEventType,bool> subscriber)
    {
        scaSubscription = subscriber.Subscribe(BooleanEventType.Scan,HandleScan);
    }

    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
    }

    private void OnDestroy()
    {
        scaSubscription?.Dispose();
    }

    private void HandleScan(bool isScan)
    {
        if(scrollRect == null)
            scrollRect = GetComponent<ScrollRect>();
        
        scrollRect.velocity = Vector2.zero;
        scrollRect.enabled = isScan;
    }
}