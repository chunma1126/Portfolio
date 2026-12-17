using UnityEngine.EventSystems;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class DragHandler : MonoBehaviour,IDragHandler,IBeginDragHandler,IRectTransform
{
    private bool canDrag = true;
    private RectTransform rectTransform;
    private RectTransform parentRectTransform;
    private Canvas canvas;

    private WindowMonitorBase monitorWindow;
    private IDisposable scanSubscription;

    public RectTransform RectTransform
    {
        get
        {
            rectTransform ??= transform as RectTransform;
            return rectTransform;
        }
    }

    [Inject]
    private void Configure(ISubscriber<BooleanEventType,bool> subscriber)
    {
        scanSubscription = subscriber.Subscribe(BooleanEventType.Scan, HandleSetCanDrag);
    }
    
    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        monitorWindow = GetComponent<WindowMonitorBase>();
    }

    private void OnDestroy()
    {
        scanSubscription.Dispose();
    }
    
    private void HandleSetCanDrag(bool obj)
    {
        canDrag = obj;
    }
    
    private Vector2 ClampToParent(Vector2 anchoredPosition)
    {
        if (parentRectTransform == null)
            return anchoredPosition;

        Vector2 size = RectTransform.rect.size;
        Vector2 parentSize = parentRectTransform.rect.size;
        Vector2 pivot = RectTransform.pivot;
        Vector2 parentPivot = parentRectTransform.pivot;

        float minX = -parentSize.x * parentPivot.x + size.x * pivot.x;
        float maxX = parentSize.x * (1f - parentPivot.x) - size.x * (1f - pivot.x);
        float minY = -parentSize.y * parentPivot.y + size.y * pivot.y;
        float maxY = parentSize.y * (1f - parentPivot.y) - size.y * (1f - pivot.y);

        anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, minX, maxX);
        anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, minY, maxY);

        return anchoredPosition;
    }
    
    public void Init(RectTransform parent)
    {
        parentRectTransform = parent;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (!canDrag)
            return;
        
        float scaleFactor = canvas != null ? canvas.scaleFactor : 1f;
        Vector2 delta = eventData.delta / scaleFactor;
        RectTransform.anchoredPosition = ClampToParent(RectTransform.anchoredPosition + delta);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!canDrag)
            return;

        monitorWindow.Focus();
    }
}
