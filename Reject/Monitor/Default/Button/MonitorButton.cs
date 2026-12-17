using UnityEngine.EventSystems;
using VContainer.Unity;
using UnityEngine.UI;
using UnityEngine;
using MessagePipe;
using VContainer;
using System;

public abstract class MonitorButton : MonoBehaviour,IPointerClickHandler,IPostInitializable
{
    private IDisposable scanSubscription;
    
    protected Image image;
    protected virtual bool CanClick => canClick;
    
    [SerializeField] protected bool canClick = false;
    
    public void PostInitialize()
    {
        image = GetComponent<Image>();
        image.raycastTarget = true;
    }
    
    [Inject]
    private void Configure(ISubscriber<BooleanEventType,bool> subscriber)
    {
        scanSubscription = subscriber.Subscribe(BooleanEventType.Scan, HandleClickEvent);
    }
    
    protected virtual void OnDestroy()
    {
        scanSubscription?.Dispose();
    }
    
    protected abstract void OnClick();
            
    private void HandleClickEvent(bool obj)
    {
        canClick = obj;
    }
    
    public virtual void OnPointerClick(PointerEventData eventData)
    {
        if (CanClick)
            OnClick();
    }
}