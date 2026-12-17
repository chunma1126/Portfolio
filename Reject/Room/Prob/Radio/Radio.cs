using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;
using Utils;

public class Radio : MonoBehaviour, IUseable
{
    private float lastMouseAngle;
    private float currentAngle;
    private bool isActive;
    private bool isGrabbed;
    private bool isDisabled;

    private UseableProbFocus useableProbFocus;
    private RadioTextController radioTextController;
    private RadioScreenController radioScreenController;
    private Camera renderCamera;
    private List<RadioData> radioData;
    
    private IDisposable radioDataSubscription;
    
    [Inject] private PhaseManager phaseManager;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private BriefingPhase briefingPhase;
    [Inject] private InspectionPhase inspectionPhase;

    [Space]
    [SerializeField] private Transform handle;
    [SerializeField] private Collider handleCollider;
    [SerializeField] private float rotationSpeed = 1f;
    [SerializeField] private SFXPlayer dialSound;
    [SerializeField] private LocalizedString disabledText;


    public bool CanUse => !isDisabled && (phaseManager.IsPhaseActive(GamePhaseState.Briefing) ||phaseManager.IsPhaseActive(GamePhaseState.Inspection));
    
    [Inject]
    private void Configure(ISubscriber<RadioSchedule> subscriber,ISubscriber<GameEventType> gameEventSubscriber)
    {
        var bag = DisposableBag.CreateBuilder();
        subscriber.Subscribe(HandleSetRadioData).AddTo(bag);
        //gameEventSubscriber.Subscribe(GameEventType.RadioFirstPlay, HandleFirstRadioPlay).AddTo(bag);
        radioDataSubscription = bag.Build();
    }
    
    private void Awake()
    {
        useableProbFocus = GetComponent<UseableProbFocus>();
        radioTextController = GetComponent<RadioTextController>();
        radioScreenController = GetComponent<RadioScreenController>();

        //briefingPhase.SetDayFirstUseable(this);
        
        renderCamera = Camera.main;
        
        radioTextController.GetCurrentHandleAngle += ()=> currentAngle;
        radioTextController.OnRevealStart += HandleRevealStart;
        radioTextController.OnRevealEnd += HandleRevealEnd;
    }
    
    private void Start()
    {
        radioTextController.Hide();
        isActive = false;
        isGrabbed = false;
    }

    private void OnDestroy()
    {
        radioDataSubscription.Dispose();
    }

    private void Update()
    {
        if (!isActive)
            return;

        bool isMousePressed = Mouse.current.leftButton.isPressed;

        if (!isMousePressed)
            isGrabbed = false;
        else if (!isGrabbed)
            TryGrabHandle();
        
        if (isGrabbed)
            RotateHandle();
    }

    private void HandleSetRadioData(RadioSchedule schedule)
    {
        radioData = schedule.channels;
        ResetSolved();
        if (isDisabled)
            isDisabled = radioData.Count <= 0;
    }
        
    private void TryGrabHandle()
    {
        Vector2 mousePos = Pointer.current.position.ReadValue();
        Ray ray = renderCamera.ScreenPointToRay(mousePos);
        
        bool isHandleHit = handleCollider.Raycast(ray, out _, Mathf.Infinity);
        if (!isHandleHit)
            return;
        
        lastMouseAngle = GetMouseAngleAroundHandle(mousePos);
        isGrabbed = true;
        dialSound.Play();
    }
    
    private void RotateHandle()
    {
        Vector2 mousePos = Pointer.current.position.ReadValue();
        float mouseAngle = GetMouseAngleAroundHandle(mousePos);
        float dAngle = Mathf.DeltaAngle(lastMouseAngle, mouseAngle);
        lastMouseAngle = mouseAngle;
        
        currentAngle = (currentAngle - dAngle * rotationSpeed) % 360f;
        if (currentAngle < 0f)
            currentAngle += 360f;
        
        handle.localRotation = Quaternion.AngleAxis(currentAngle, Vector3.forward);
    }
    
    private float GetMouseAngleAroundHandle(Vector2 mouseScreenPos)
    {
        Vector2 screenPos = renderCamera.WorldToScreenPoint(handle.position);
        Vector2 dir = mouseScreenPos - screenPos;
        return Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    }
    
    private void HandleRevealStart()
    {
        isActive = false;
        isGrabbed = false;
        CursorControl.Request(this, false);
    }

    private void HandleRevealEnd()
    {
        CursorControl.Release(this);
        isActive = true;
    }
    
    private void HandleFirstRadioPlay()
    {
        RadioData forced = null;
        foreach (var item in radioData)
        {
            if (Mathf.Approximately(item.targetAngle, -1f))
            {
                forced = item;
                break;
            }
        }

        if (forced == null)
        {
            print("오늘은 라디오가 비어있습니다!");
            return;
        }
        
        radioScreenController.On();
        radioTextController.ForcePlay(forced);
    }
    
    public void Use()
    {
        if (!CanUse)
            return;
        useableProbFocus.Enter();
        radioTextController.Show(radioData);
        isActive = true;

        bool hasNoChannel = radioData == null || radioTextController.AllSolved();
        if (hasNoChannel)
        {
            isDisabled = true;
            var window = screenWindowManager.Open<WindowPopup>(WindowType.Popup);
            window.Play(disabledText.GetLocalizedString());
        }
    }
        
    public void ResetSolved()
    {
        foreach (var data in radioData)
            data.isSolved = false;
    }
    
    public void Cancel()
    {
        useableProbFocus.Exit();
        radioTextController.Hide();

        isActive = false;
        isGrabbed = false;
    }
}