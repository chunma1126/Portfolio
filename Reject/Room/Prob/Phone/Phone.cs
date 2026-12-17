using MessagePipe;
using UnityEngine;
using VContainer;

public class Phone : MonoBehaviour, IGrabAble, IUseable
{
    private const int FREE_USE_UNLOCK_DAY = 4;

    private bool isTransitioning;
    private bool isGrabbed;
    
    private PhoneAnimator phoneAnimator;
    private PhoneIncomingCallHandler incomingHandler;
    private IPublisher<GameEventType> gameEventPublisher;
    
    [Inject] private Day day;
    [Inject] private PhaseManager phaseManager;
    [Inject] private BriefingPhase briefingPhase;
    [Inject] private InspectionPhase inspectionPhase;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private TodayShoppingList todayShoppingList;
    [Inject] private PlayerHandController playerHandController;
    
    [SerializeField] private InputReader inputReader;

    [Space]
    [SerializeField] private ControlGuide controlGuide;

    [Header("Sound")]
    [SerializeField] private SFXPlayer pickupSound;
    [SerializeField] private SFXPlayer hangupSound;

    private bool IsFreeUseUnlocked => day.DisplayDay > FREE_USE_UNLOCK_DAY || (day.DisplayDay == FREE_USE_UNLOCK_DAY && !phaseManager.IsPhaseActive(GamePhaseState.Briefing));
    private bool CanFreeUse => IsFreeUseUnlocked && !todayShoppingList.HasOrdered && (phaseManager.IsPhaseActive(GamePhaseState.Briefing) || phaseManager.IsPhaseActive(GamePhaseState.Inspection));

    public bool CanGrab => isTransitioning == false && (CanFreeUse || incomingHandler.HasIncomingCall);
    public bool CanUnGrab => !(isGrabbed && incomingHandler.HasIncomingCall);
    public bool CanUse => isGrabbed;
    public bool IsTransitioning => isTransitioning;
    public InputReader InputReader => inputReader;
    
    [Inject]
    private void Configure(IPublisher<GameEventType> publisher,IObjectResolver resolver)
    {
        gameEventPublisher = publisher;
        resolver.Inject(controlGuide);
    }

    private void Awake()
    {
        phoneAnimator = GetComponent<PhoneAnimator>();
        incomingHandler = GetComponent<PhoneIncomingCallHandler>();
    }
    
    public void Grab(Transform hand)
    {
        isTransitioning = true;
        pickupSound.Play();
        incomingHandler.StopRing();
        inputReader.ResetAimPosition();
        inputReader.SetScreenLock(true);
        phoneAnimator.SetPhoneHeadParent(hand);
        
        var window = screenWindowManager.Open<WindowPhone>(WindowType.Phone);
        bool isMonitorHold = incomingHandler.IsForcedCallRunning && playerHandController.UseableItem is CRTMonitorCameraController;
        window.SetMonitorHold(isMonitorHold);
        phoneAnimator.PlayGrabAnimation(isMonitorHold, () =>
        {
            isTransitioning = false;
            isGrabbed = true;
            
            if (incomingHandler.HasIncomingCall)
                incomingHandler.OnGrabCompleted();
            else
            {
                window.SpawnShoppingItem();
            }
                        
            controlGuide.Apply();
        });
        inputReader.OnUseEvent += Use;
        inputReader.OnEnterEvent += Use;
    }
    
    public void UnGrab()
    {
        isGrabbed = false;
        isTransitioning = true;
        
        phoneAnimator.SetPhoneHeadOriginalParent();
        phoneAnimator.PlayUnGrabAnimation(() =>
        {
            hangupSound.Play();
            inputReader.SetScreenLock(false);
            isTransitioning = false;
            incomingHandler.OnUnGrabCompleted();
        });
        controlGuide.UnApply();
           
        screenWindowManager.Close(WindowType.Phone);
        inputReader.OnUseEvent -= Use;
        inputReader.OnEnterEvent -= Use;
    }

    public void Use()
    {
        gameEventPublisher.Publish(GameEventType.PhoneSkip);
    }

    public void Cancel()
    {
        
    }
}