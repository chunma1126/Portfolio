using Unity.Cinemachine;
using UnityEngine;
using DG.Tweening;
using MessagePipe;
using VContainer;
using System;

public class Displaystand : MonoBehaviour,IUseable
{
    private float originFOV;
    
    private Light lamp;
    private Tween lockTargetTween;
    private UseableProbFocus useableProbFocus;
    private Sequence lightSequence;
    private CinemachineCamera cinemachineCamera;
    private IDisposable lookTargetSubscription;
    
    [Inject] private ScreenWindowManager screenWindowManager;

    [SerializeField] private InputReader inputReader;
    [Space] 
    [Header("Camera info")]
    [SerializeField] private float zoomDuration;
    [SerializeField] private float zoomFOV;
        
    [Header("Light info")]
    [SerializeField] private Transform originLookTarget;
    [SerializeField] private float lightDuration;
    [SerializeField] [Range(0, 1)] private float lightDelay;
    [SerializeField] private Vector2 lightIntensity;
        
    public bool CanUse => true;

    [Inject]
    private void Configure(ISubscriber<LookTargetEvent> subscriber)
    {
        lookTargetSubscription = subscriber.Subscribe(HandleLookTarget);
    }
    
    private void Awake()
    {
        useableProbFocus = GetComponent<UseableProbFocus>();
        lamp = GetComponentInChildren<Light>();
        cinemachineCamera = GetComponentInChildren<CinemachineCamera>();
    }
    
    private void Start()
    {
        lamp.intensity = lightIntensity.x;
        originFOV = cinemachineCamera.Lens.FieldOfView;
        HandleLookTarget(default);
    }

    private void OnDestroy()
    {
        lookTargetSubscription?.Dispose();
    }
    
    public void Use()
    {
        useableProbFocus.Enter();

        SetLight(lightDelay,true);
        inputReader.ResetAimPosition();
    }

    public void Cancel()
    {
        useableProbFocus.Exit();

        SetLight(0,false);
        screenWindowManager.Close(WindowType.Displaystand);
    }
        
    private void SetLight(float delay,bool on)
    {
        float targetIntensity = on ? lightIntensity.y : lightIntensity.x;
        inputReader.SetScreenLock(on);
        
        lightSequence?.Kill();
        lightSequence = DOTween.Sequence();
        lightSequence.AppendInterval(delay);
        lightSequence.Append(DOVirtual.Float(lamp.intensity, targetIntensity, lightDuration, x => lamp.intensity = x));
        lightSequence.SetLink(gameObject);
    }
    
    private void HandleLookTarget(LookTargetEvent e)
    {
        Transform obj = e.target;
        cinemachineCamera.Follow = (obj == null) ? originLookTarget : obj;
        float fov = (obj == null) ? originFOV : zoomFOV;
                
        lockTargetTween?.Kill();
        lockTargetTween = DOVirtual.Float(cinemachineCamera.Lens.FieldOfView , fov, zoomDuration, x => cinemachineCamera.Lens.FieldOfView = x).SetLink(gameObject);
    }
}