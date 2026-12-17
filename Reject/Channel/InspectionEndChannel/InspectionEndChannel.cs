using Cysharp.Threading.Tasks;
using System.Threading;
using MessagePipe;
using UnityEngine;
using VContainer;

public class InspectionEndChannel : Channel
{
    private CancellationTokenSource cts;
    
    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    [Inject] private IPublisher<BooleanEventType, bool> monitorSwitchPublisher;
    [Inject] private PlayerHandController playerHandController;
    
    [SerializeField] [Range(0,10)] private float duration = 1.5f;
    [SerializeField] [Range(0,10)] private float autoMonitorCancelDelay = 1.5f;

    [SerializeField] private InputReader inputReader;
     
    private void Awake()
    {
        inputReader.OnCancelEvent += HandleCancel;
    }

    private void OnDestroy()
    {
        inputReader.OnCancelEvent -= HandleCancel;
        cts?.Cancel();
        cts?.Dispose();
    }

    private void HandleCancel()
    {
        if (cts != null)
        {
            cts.Cancel();
            cts = null;
        }
    }
    
    private async UniTaskVoid AutoMonitorCancel()
    {
        await UniTask.WaitForSeconds(duration + autoMonitorCancelDelay, cancellationToken:cts.Token).SuppressCancellationThrow();
        if (this == null)
            return;

        monitorSwitchPublisher.Publish(BooleanEventType.MonitorSwitch,false);
        
#if UNITY_EDITOR
        if (playerHandController.UseableItem is CRTMonitorCameraController)
        {
            gameEventPublisher.Publish(GameEventType.MonitorCancel);
            gameEventPublisher.Publish(GameEventType.FocusBoard);
        }
#else
        gameEventPublisher.Publish(GameEventType.MonitorCancel);
        gameEventPublisher.Publish(GameEventType.FocusBoard);
#endif
        
    }
    
    public override void OnComplete()
    {
        cts?.Dispose();
        cts = new CancellationTokenSource();
        
        foreach (var item in GetComponentsInChildren<IInspectionEndPlayable>())
        {
            if (item is InspectionEndButton inspectionEndButton)
                inspectionEndButton.SetCancellation(cts);
            if(item is InspectionEndStateText inspectionEndStateText)
                inspectionEndStateText.SetAutoDelayTime(autoMonitorCancelDelay);
            
            item.Play(duration).Forget();
        }
        
        AutoMonitorCancel().Forget();
    }
}