using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

public class CRTMonitorCameraController : MonoBehaviour,IUseable
{
    private const float CAMERA_ON_DELAY = 1.15f;
    
    private UseableProbFocus useableProbFocus;
    private CRTMonitor crtMonitor;
    private Outline outline;
    private Screen screen;
    [Inject] private PhaseManager phaseManager;

    public bool CanUse => crtMonitor.IsOn && phaseManager.IsPhaseActive(GamePhaseState.Inspection);
    
    private void Awake()
    {
        useableProbFocus = GetComponent<UseableProbFocus>();
        outline = GetComponent<Outline>();
        crtMonitor = GetComponent<CRTMonitor>();

        screen = GetComponentInChildren<Screen>();
    }

    private void Start()
    {
        screen.enabled = false;
    }

    private async UniTaskVoid DelayPlayOnTv()
    {
        await UniTask.WaitForSeconds(CAMERA_ON_DELAY,cancellationToken: destroyCancellationToken);
        crtMonitor.PlayOnTv();
    }

    public void Use()
    {
        useableProbFocus.Enter();
        outline.SetHidden(true);
        outline.SetOutline(false);
        screen.enabled = true;

        DelayPlayOnTv().Forget();
    }

    public void Cancel()
    {
        useableProbFocus.Exit(true);
        outline.SetHidden(false);
        screen.enabled = false;
    }
}
