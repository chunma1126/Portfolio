using Cysharp.Threading.Tasks;
using Unity.Cinemachine;
using System.Threading;
using MessagePipe;
using UnityEngine;
using VContainer;
using Utils;

public class MonitorFocus : UseableProbFocus
{
    private int inspectionDay = -1;
    private CancellationTokenSource focusCts;
    
    [Inject] private Day day;
    [Inject] private Scanner scanner;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    
    [SerializeField] private CinemachineCamera monitorCamera;
    [SerializeField] private CinemachineCamera deskCamera;
    [SerializeField] private float buttonActiveDelay = 0.5f;
    [SerializeField] private SFXPlayer scanSound;
        
    [Space]
    [SerializeField] private MainChannel mainChannel;
        
    protected override void Awake()
    {
        base.Awake();
        cinemachineCamera = monitorCamera;
    }
    
    private async UniTaskVoid OpenWindow(CancellationToken token)
    {
        await UniTask.WaitForSeconds(buttonActiveDelay, cancellationToken: token);
        var windowMonitor = screenWindowManager.Open<WindowMonitor>(WindowType.Monitor,WindowLayer.Bottom);
        windowMonitor.SetData(ChangeDeskCamera,ChangeMonitorCamera);
        
        if (inspectionDay == day.CurrentDay)
            return;
        
        ChangeDeskCamera();
        inspectionDay = day.CurrentDay;
        windowMonitor.ClickDownButton();
        gameEventPublisher.Publish(GameEventType.InspectionStart);
    }
    
    
    private void HandleScan()
    {
        scanSound.Play();
        scanner.Scan();
    }

    private void ChangeDeskCamera()
    {
        cinemachineCamera = deskCamera;
        CameraControl.Focus(cinemachineCamera);
        CameraControl.FocusOut(monitorCamera);
    }
        
    private void ChangeMonitorCamera()
    {
        cinemachineCamera = monitorCamera;
        CameraControl.Focus(cinemachineCamera);
        CameraControl.FocusOut(deskCamera);
    }

    public override void Enter()
    {
        base.Enter();
        focusCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        OpenWindow(focusCts.Token).Forget();
        
        inputReader.OnScanEvent += HandleScan;
    }

    public override void Exit(bool isGoToOrigin = false)
    {
        focusCts?.Cancel();
        focusCts?.Dispose();
        focusCts = null;
        base.Exit(isGoToOrigin);
        cinemachineCamera = monitorCamera;
        CameraControl.FocusOut(monitorCamera);
        CameraControl.FocusOut(deskCamera);
        screenWindowManager.Close(WindowType.Monitor);
        
        inputReader.OnScanEvent -= HandleScan;
    }
}