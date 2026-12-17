using UnityEngine.InputSystem;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class PlayerHandController : MonoBehaviour
{
    private bool isMouseMode;
        
    private GameObject lookedObject;
    private Outline lookedOutline;
    private IUseable lookedUseable;
    private IGrabAble lookedGrabable;
    private UseableHandler useableHandler = new UseableHandler();
    private GrabableHandler grabAbleHandler = new GrabableHandler();
    
    private PlayerAnimatorController playerAnimatorController;
    private Camera cam;
    
    private IDisposable playerEventSubscriptions;
    
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Transform hand;

    public IGrabAble HeldItem => grabAbleHandler.HeldItem;
    public IUseable UseableItem => useableHandler.Top;
        
    [Inject]
    private void Configure(ISubscriber<BooleanEventType,bool> mouseModeSubscriber, ISubscriber<GameEventType> gameEventSubscriber)
    {
        // RegisterComponentInHierarchy + autoInjectGameObjects(PF_RoomStructure)로 두 번 주입되므로 이전 구독을 해제한다
        playerEventSubscriptions?.Dispose();

        var bag = DisposableBag.CreateBuilder();
        mouseModeSubscriber.Subscribe(BooleanEventType.MouseMode, HandleMouseMode).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.ItemUnGrab, HandleUnGrab).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.ItemBeforePush, useableHandler.CancelIfNested).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.MonitorCancel, HandleMonitorCancelEvent).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.PlayerHandClear, HandleUseableHandlerClearEvent).AddTo(bag);
        playerEventSubscriptions = bag.Build();
    }

    private void Awake()
    {
        playerAnimatorController = GetComponent<PlayerAnimatorController>();
        cam = GetComponentInChildren<Camera>();

        inputReader.OnGrabEvent += HandleGrab;
        inputReader.OnUnGrabEvent += HandleUnGrab;
        inputReader.OnUseEvent += HandleOnUse;
        inputReader.OnCancelEvent += useableHandler.Cancel;
    }

    private void Start()
    {
        ClearLookedObject();
    }

    private void OnDestroy()
    {
        playerEventSubscriptions?.Dispose();

        inputReader.OnGrabEvent -= HandleGrab;
        inputReader.OnUnGrabEvent -= HandleUnGrab;
        inputReader.OnUseEvent -= HandleOnUse;
        inputReader.OnCancelEvent -= useableHandler.Cancel;
    }
    
    private void Update()
    {
        if (grabAbleHandler.IsHeldItemAlive && grabAbleHandler.HeldItem is Phone)
        {
            ClearLookedObject();
            return;
        }

        Ray ray = isMouseMode ? cam.ScreenPointToRay(Mouse.current.position.ReadValue()) : new Ray(cam.transform.position, cam.transform.forward);
        
        if (Physics.Raycast(ray, out RaycastHit hit,5,inputReader.whatIsObject))
        {
            GameObject newObject = hit.transform.gameObject;
            bool isSameAsHeldItem = grabAbleHandler.IsHeldItemAlive && grabAbleHandler.HeldItem.transform.gameObject == newObject;
            bool isNewObject = lookedObject != newObject;
            if (!isSameAsHeldItem && isNewObject)
            {
                SetLookedObject(newObject);
                
                void SetLookedObject(GameObject newObject)
                {
                    ClearLookedObject();

                    lookedObject = newObject;
                    lookedObject.TryGetComponent(out lookedUseable);
                    lookedObject.TryGetComponent(out lookedGrabable);
                    if (lookedObject.TryGetComponent(out lookedOutline))
                        lookedOutline.SetOutline(true);
                }
            }
        }
        else
        {
            ClearLookedObject();
        }
    }
    
    private void ClearLookedObject()
    {
        if (lookedOutline != null)
            lookedOutline.SetOutline(false);
        if (lookedUseable != null && useableHandler.Top == lookedUseable 
            && lookedObject.TryGetComponent<IAutoCanceler>(out var autoCanceler) && autoCanceler.IsTrigger())
            useableHandler.Clear();
        
        lookedObject = null;
        lookedOutline = null;
        lookedUseable = null;
        lookedGrabable = null;
    }
    
    private void UseInMouseMode()
    {
        if (lookedUseable != null && lookedUseable.CanUse)
        {
            useableHandler.Push(lookedUseable);

            lookedUseable.Use();
            ClearLookedObject();
        }
    }

    private void UseInNormalMode()
    {
        if (lookedObject == null)
        {
            if (grabAbleHandler.IsHeldItemAlive && grabAbleHandler.HeldItem is IUseable useable && useable.CanUse)
            {
                if (grabAbleHandler.HeldItem is Item)
                    playerAnimatorController.StartAnimation();
                useable.Use();
            }

            return;
        }

        if (lookedUseable == null || !lookedUseable.CanUse)
            return;
        
        useableHandler.Push(lookedUseable);
        lookedUseable.Use();
        ClearLookedObject();
    }
    
    private void HandleMouseMode(bool value)
    {
        isMouseMode = value;
        ClearLookedObject();
    }

    private void HandleGrab()
    {
        if (isMouseMode || lookedGrabable == null || !lookedGrabable.CanGrab) 
            return;
        
        IGrabAble grabTarget = lookedGrabable;
        grabAbleHandler.Grab(grabTarget, hand);
        ClearLookedObject();
    }

    private void HandleUnGrab()
    {
        if (grabAbleHandler.IsHeldItemAlive && !grabAbleHandler.HeldItem.CanUnGrab)
            return;

        grabAbleHandler.UnGrab();
    }

    private void HandleOnUse()
    {
        if (grabAbleHandler.IsGrabbedThisFrame) 
            return;
        
        if (isMouseMode)
            UseInMouseMode();
        else
            UseInNormalMode();
    }
    
    private void HandleUseableHandlerClearEvent()
    {
        useableHandler.Clear();
        grabAbleHandler.UnGrab();
    }
    
    private void HandleMonitorCancelEvent()
    {
        if (useableHandler.Top is Checker)
        {
            useableHandler.Cancel();
        }

        if (useableHandler.Top is CRTMonitorCameraController)
        {
            useableHandler.Cancel();
        }
    }
    
    public void Grab(IGrabAble target)
    {
        grabAbleHandler.Grab(target, hand);
    }
    
    public void Use(IUseable useable)
    {
        useableHandler.Push(useable);
        useable.Use();
    }

    public void CancelUseable(IUseable useable)
    {
        if (useableHandler.Top == useable)
            useableHandler.Cancel();
    }

    public void Print()
    {
        useableHandler.Print();   
        grabAbleHandler.Print();   
    }
}