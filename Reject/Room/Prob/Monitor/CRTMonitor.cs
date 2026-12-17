using DG.Tweening;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class CRTMonitor : MonoBehaviour
{
    private bool isOn;
    
    private Light monitorLight;
    private Tween switchTween;
        
    private IDisposable monitorSwitchSubscription;
    private IPublisher<GameEventType> gameEventPublisher;
    private CRTMonitorMaterialController crtMonitorMaterialController;
    
    [SerializeField] private float lightIntensity = 1f;
    [SerializeField] [Range(0,0.5f)] private float switchDuration = 0.3f;
    [SerializeField] private SFXPlayer activateSound;
    [SerializeField] private SFXPlayer deactivateSound;
    [SerializeField] private SFXPlayer humSound;

    public bool IsOn => isOn;
    
    [Inject]
    private void Configure(ISubscriber<BooleanEventType,bool> subscriber, IPublisher<GameEventType> publisher)
    {
        monitorSwitchSubscription = subscriber.Subscribe(BooleanEventType.MonitorSwitch,HandleSetActiveMonitor);
        gameEventPublisher = publisher;
    }
    
    private void Awake()
    {
        monitorLight = GetComponentInChildren<Light>();
        crtMonitorMaterialController = GetComponent<CRTMonitorMaterialController>();
    }
    
    private void Start()
    {
        crtMonitorMaterialController.SetProgress(0);
        monitorLight.intensity = 0f;
        humSound.Play();
    }

    private void OnDestroy()
    {
        monitorSwitchSubscription?.Dispose();
    }
    
    private void HandleSetActiveMonitor(bool active)
    {
        SetActiveMonitor(active ? 1 : 0);
    }
    
    private void SetActiveMonitor(float target)
    {
        bool wasOn = isOn;
        isOn = target > 0.5f;

        if (wasOn != isOn)
        {
            if (isOn)
                activateSound.Play();
            else
                deactivateSound.Play();
        }

        if (!isOn)
            gameEventPublisher.Publish(GameEventType.NpcClear);
                
        switchTween?.Kill();
            
        float materialStart = crtMonitorMaterialController.GetProgress();
        float lightStart = monitorLight.intensity;
        float lightTarget = target > 0f ? lightIntensity : 0f;
        
        switchTween = DOVirtual.Float(0f, 1f, switchDuration, t =>
        {
            crtMonitorMaterialController.SetProgress(Mathf.Lerp(materialStart, target, t));
            monitorLight.intensity = Mathf.Lerp(lightStart, lightTarget, t);
        }).SetEase(Ease.OutQuad).SetLink(gameObject);
    }
    
    public void PlayOnTv()
    {
        if (isOn)
            return;
        
        SetActiveMonitor(1);
    }
}