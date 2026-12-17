using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class ScreenUI : MonoBehaviour
{
    private static readonly Comparison<RaycastResult> RaycastComparison = CompareRaycast;

    private readonly List<RaycastResult> raycastResults = new();
    private readonly List<GraphicRaycaster> raycasterBuffer = new();

    private PointerEventData pointerEventData;
    private GameObject currentHover;
    private GameObject dragTarget;
    private Vector2 lastDragPos;
    private BaseRaycaster screenCanvasRaycaster;
    private Camera screenCamera;
    private IDisposable pointerSubscriptions;

    [SerializeField] private GraphicRaycaster[] raycaster;
    [SerializeField] private EventSystem eventSystem;

    [Inject]
    private void Configure(ISubscriber<PointerEventType, PointerScreenEvent> subscriber)
    {
        var bag = DisposableBag.CreateBuilder();
        subscriber.Subscribe(PointerEventType.Hover, e => HandleHover(e.pixelPos), IsMyScreen).AddTo(bag);
        subscriber.Subscribe(PointerEventType.Click, e => HandleClick(e.pixelPos), IsMyScreen).AddTo(bag);
        subscriber.Subscribe(PointerEventType.Exit, e => HandleExit(e.pixelPos), IsMyScreen).AddTo(bag);
        subscriber.Subscribe(PointerEventType.BeginDrag, e => HandleBeginDrag(e.pixelPos), IsMyScreen).AddTo(bag);
        subscriber.Subscribe(PointerEventType.Drag, e => HandleDrag(e.pixelPos), IsMyScreen).AddTo(bag);
        subscriber.Subscribe(PointerEventType.EndDrag, e => HandleEndDrag(e.pixelPos), IsMyScreen).AddTo(bag);
        subscriber.Subscribe(PointerEventType.Down, e => HandleDown(e.pixelPos), IsMyScreen).AddTo(bag);
        subscriber.Subscribe(PointerEventType.Up, e => HandleUp(e.pixelPos), IsMyScreen).AddTo(bag);
        pointerSubscriptions = bag.Build();
    }

    private bool IsMyScreen(PointerScreenEvent e)
    {
        return screenCamera != null && e.screenRT == screenCamera.targetTexture;
    }

    private void Awake()
    {
        pointerEventData = new PointerEventData(eventSystem);

        foreach (var r in raycaster)
        {
            if (r.eventCamera != null)
            {
                screenCanvasRaycaster = r;
                screenCamera = r.eventCamera;
                break;
            }
        }
    }

    private void OnDestroy()
    {
        pointerSubscriptions?.Dispose();
    }
    
    private PointerEventData CreatePointerEventData(Vector2 pixelPos)
    {
        RaycastResult raycast = new RaycastResult { module = screenCanvasRaycaster, screenPosition = pixelPos };
        pointerEventData.Reset();
        pointerEventData.position = pixelPos;
        pointerEventData.delta = Vector2.zero;
        pointerEventData.pointerPressRaycast = raycast;
        pointerEventData.pointerCurrentRaycast = raycast;
        return pointerEventData;
    }

    private void HandleHover(Vector2 pixelPos)
    {
        GameObject target = Raycast(pixelPos);

        if (target != null)
            ExecuteEvents.ExecuteHierarchy(target, CreatePointerEventData(pixelPos), ExecuteEvents.pointerMoveHandler);

        if (target == currentHover) return;

        PointerEventData ped = CreatePointerEventData(pixelPos);

        Transform commonRoot = FindCommonRoot(currentHover, target);

        Transform exitCursor = currentHover != null ? currentHover.transform : null;
        for (; exitCursor != null && exitCursor != commonRoot; exitCursor = exitCursor.parent)
            ExecuteEvents.Execute(exitCursor.gameObject, ped, ExecuteEvents.pointerExitHandler);

        Transform enterCursor = target != null ? target.transform : null;
        for (; enterCursor != null && enterCursor != commonRoot; enterCursor = enterCursor.parent)
            ExecuteEvents.Execute(enterCursor.gameObject, ped, ExecuteEvents.pointerEnterHandler);

        currentHover = target;
    }

    private void HandleClick(Vector2 pixelPos)
    {
        GameObject target = Raycast(pixelPos);
        if (target == null) return;

        PointerEventData ped = CreatePointerEventData(pixelPos);
        ExecuteEvents.ExecuteHierarchy(target, ped, ExecuteEvents.pointerClickHandler);
    }
    
    private void HandleExit(Vector2 _)
    {
        if (currentHover == null) return;

        PointerEventData ped = new PointerEventData(eventSystem);

        for (Transform t = currentHover.transform; t != null; t = t.parent)
            ExecuteEvents.Execute(t.gameObject, ped, ExecuteEvents.pointerExitHandler);

        currentHover = null;
    }

    private void HandleBeginDrag(Vector2 pixelPos)
    {
        dragTarget = Raycast(pixelPos);
        if (dragTarget == null) return;

        lastDragPos = pixelPos;
        PointerEventData ped = CreatePointerEventData(pixelPos);
        ExecuteEvents.ExecuteHierarchy(dragTarget, ped, ExecuteEvents.beginDragHandler);
    }

    private void HandleDrag(Vector2 pixelPos)
    {
        if (dragTarget == null) return;

        Vector2 delta = pixelPos - lastDragPos;
        lastDragPos = pixelPos;

        PointerEventData ped = CreatePointerEventData(pixelPos);
        ped.delta = delta;
        ExecuteEvents.ExecuteHierarchy(dragTarget, ped, ExecuteEvents.dragHandler);
    }

    private void HandleEndDrag(Vector2 pixelPos)
    {
        if (dragTarget == null) return;

        PointerEventData ped = CreatePointerEventData(pixelPos);
        ExecuteEvents.ExecuteHierarchy(dragTarget, ped, ExecuteEvents.endDragHandler);
        dragTarget = null;
    }
    
    private void HandleDown(Vector2 pixelPos)
    {
        GameObject target = Raycast(pixelPos);
        if (target == null) return;
        
        PointerEventData ped = CreatePointerEventData(pixelPos);
        ExecuteEvents.ExecuteHierarchy(target, ped, ExecuteEvents.pointerDownHandler);
    }
    
    private void HandleUp(Vector2 pixelPos)
    {
        GameObject target = Raycast(pixelPos);
        if (target == null) return;
        
        PointerEventData ped = CreatePointerEventData(pixelPos);
        ExecuteEvents.ExecuteHierarchy(target, ped, ExecuteEvents.pointerUpHandler);
    }
        
    private GameObject Raycast(Vector2 pixelPos)
    {
        PointerEventData ped = CreatePointerEventData(pixelPos);
        raycastResults.Clear();

        GetComponentsInChildren(false, raycasterBuffer);
        foreach (var caster in raycasterBuffer)
        {
            Canvas canvas = caster.GetComponent<Canvas>();
            if (canvas.worldCamera == null)
                canvas.worldCamera = screenCamera;

            caster.Raycast(ped, raycastResults);
        }

        if (raycastResults.Count == 0) return null;

        raycastResults.Sort(RaycastComparison);
        return raycastResults[0].gameObject;
    }

    private static Transform FindCommonRoot(GameObject a, GameObject b)
    {
        if (a == null || b == null) return null;

        for (Transform ta = a.transform; ta != null; ta = ta.parent)
        {
            for (Transform tb = b.transform; tb != null; tb = tb.parent)
            {
                if (ta == tb)
                    return ta;
            }
        }
        return null;
    }

    private static int CompareRaycast(RaycastResult a, RaycastResult b)
    {
        if (a.sortingOrder != b.sortingOrder)
            return b.sortingOrder.CompareTo(a.sortingOrder);
        return b.depth.CompareTo(a.depth);
    }
}