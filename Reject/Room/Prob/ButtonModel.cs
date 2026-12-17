using UnityEngine.Events;
using UnityEngine;
using DG.Tweening;
using VContainer;

public class ButtonModel : MonoBehaviour,IUseable,IUnStackUsable
{
    private bool canUse;
    private bool isLocked;
    private Vector3 headStartPos;
    private Collider buttonCollider;
    
    [Inject] private PhaseManager phaseManager;
    [Inject] private InspectionPhase inspectionPhase;
    [Inject] private ScreenWindowManager screenWindowManager;
    
    [SerializeField] private Transform head;
    [SerializeField] private Vector3 pressDirection = Vector3.down;
    [SerializeField, Range(0f,0.1f)] private float press;
    [SerializeField, Range(0.01f, 1f)] private float pressDuration;
    [SerializeField, Range(0f, 1f)] private float holdDuration;
    [SerializeField, Range(0.01f, 2f)] private float returnDuration;
    [SerializeField, Range(1f, 5f)] private float returnOvershoot;
    
    [SerializeField] private UnityEvent OnButtonPressed;
    
    public bool CanUse => canUse && !isLocked && phaseManager.IsPhaseActive(GamePhaseState.Inspection) && screenWindowManager.IsAlreadyOpenWindow(WindowType.Monitor);
    
    private void Awake()
    {
        buttonCollider = GetComponent<BoxCollider>();
        headStartPos = head.localPosition;
        canUse = true;
    }

    private void OnDestroy()
    {
        OnButtonPressed.RemoveAllListeners();
    }

    public void Use()
    {
        if (!CanUse)
            return;
        
        canUse = false;
        OnButtonPressed?.Invoke();
        
        Sequence sequence = DOTween.Sequence();
        sequence.OnStart(() =>
        {
            buttonCollider.enabled = false;
        });
        sequence.Append(head.DOLocalMove(headStartPos + pressDirection.normalized * press, pressDuration).SetEase(Ease.OutQuad));
        sequence.AppendInterval(holdDuration);
        sequence.Append(head.DOLocalMove(headStartPos, returnDuration).SetEase(Ease.OutBack, returnOvershoot));
        sequence.AppendCallback(() =>
        {
            buttonCollider.enabled = true;
        });
        sequence.OnComplete(Cancel);
        sequence.SetLink(gameObject);
    }
    
    public void Cancel()
    {
        canUse = true;
    }

    public void SetLock(bool value)
    {
        isLocked = value;
    }
}