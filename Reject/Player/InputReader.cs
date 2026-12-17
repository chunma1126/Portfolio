using UnityEngine.InputSystem;
using UnityEngine;
using System;

[CreateAssetMenu(menuName = MenuNameHelper.PLAYER + "/InputReader")]
public class InputReader : ScriptableObject,Controls.IPlayerActions,Controls.ISettingActions
{
    private int activeCount;
    private int screenLockCount;
    private int dialogueLockCount;
    private bool isCancelLocked;
    private bool isScanLocked;

    private Vector3 lastWorldPosition;
    private Controls controls;
    
    public event Action OnGrabEvent;
    public event Action OnUnGrabEvent;
    public event Action OnUseEvent;
    public event Action OnCancelEvent;
    public event Action OnGuideEvent;
    public event Action OnScanEvent;
    public event Action OnMonitorWindowCloseEvent;
    public event Action<int> OnArrowEvent;
    public event Action OnEscapeEvent;
    public event Action OnEnterEvent;
    public event Action OnDialogueNextEvent;
    public event Action<bool> OnInteractLockEvent;

    public bool IsEnabled { get; private set; }
    public bool IsCancelLocked => isCancelLocked;
    public bool IsDialogueLocked => dialogueLockCount > 0;
    public bool IsInteractLocked => IsDialogueLocked || isScanLocked;
    public Vector2 AimPosition { get; private set; }
        
    public LayerMask whatIsObject;
        
    private void OnEnable()
    {
        if (controls == null)
        {
            controls = new Controls();
            controls.Player.SetCallbacks(this);
            controls.Setting.SetCallbacks(this);
        }

        ResetState();
        controls.Setting.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
        controls.Setting.Disable();
        controls.Disable();
        IsEnabled = false;
    }

    private void NotifyInteractLock(bool wasLocked)
    {
        if (wasLocked != IsInteractLocked)
            OnInteractLockEvent?.Invoke(IsInteractLocked);
    }

    public void SetInput(bool active)
    {
        if (active)
            activeCount++;
        else
            activeCount--;
                
        if (activeCount >= 0)
        {
            controls.Player.Enable();
            IsEnabled = true;
        }
        else
        {
            controls.Player.Disable();
            IsEnabled = false;
        }
    }
    
    public void ResetState()
    {
        bool wasLocked = IsInteractLocked;
        activeCount = 0;
        screenLockCount = 0;
        dialogueLockCount = 0;
        isCancelLocked = false;
        isScanLocked = false;
        IsEnabled = true;
        ResetAimPosition();
        controls.Player.Enable();
        NotifyInteractLock(wasLocked);
    }

    public void ResetAimPosition()
    {
        AimPosition = Vector2.zero;
    }

    public void SetScreenLock(bool isLock)
    {
        if (isLock)
            screenLockCount++;
        else
            screenLockCount = Mathf.Max(0, screenLockCount - 1);
        ResetAimPosition();
    }

    public void SetCancelLock(bool isLock)
    {
        isCancelLocked = isLock;
    }

    public void SetDialogueLock(bool isLock)
    {
        bool wasLocked = IsInteractLocked;
        if (isLock)
            dialogueLockCount++;
        else
            dialogueLockCount = Mathf.Max(0, dialogueLockCount - 1);
        ResetAimPosition();
        NotifyInteractLock(wasLocked);
    }

    public void SetScanLock(bool isLock)
    {
        bool wasLocked = IsInteractLocked;
        isScanLocked = isLock;
        NotifyInteractLock(wasLocked);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (screenLockCount > 0 || IsDialogueLocked)
            return;
        AimPosition = context.ReadValue<Vector2>();
    }

    public void OnGrab(InputAction.CallbackContext context)
    {
        if (context.performed && !IsDialogueLocked)
            OnGrabEvent?.Invoke();
    }

    public void OnUnGrab(InputAction.CallbackContext context)
    {
        if (context.performed && !IsDialogueLocked)
            OnUnGrabEvent?.Invoke();
    }

    public void OnUse(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        bool isLocked = IsDialogueLocked;
        OnDialogueNextEvent?.Invoke();
        if (!isLocked)
            OnUseEvent?.Invoke();
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (context.performed && !isCancelLocked && !IsDialogueLocked)
            OnCancelEvent?.Invoke();
    }

    public void OnGuide(InputAction.CallbackContext context)
    {
        //TODO  : 일단은 걍 막아두기.
        /*if (context.performed)
            OnGuideEvent?.Invoke();*/
    }

    public void OnScan(InputAction.CallbackContext context)
    {
        if (context.performed && !IsInteractLocked)
            OnScanEvent?.Invoke();
    }
    
    public void OnMonitorWindowClose(InputAction.CallbackContext context)
    { 
        /*if (context.performed)
            OnMonitorWindowCloseEvent?.Invoke();*/
    }

    public void OnArrows(InputAction.CallbackContext context)
    {
        if (!context.performed || IsInteractLocked)
            return;

        int direction = (int)context.ReadValue<float>();
        OnArrowEvent?.Invoke(direction);
    }
        
    public void OnEscape(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnEscapeEvent?.Invoke();
    }
    
    public void OnEnter(InputAction.CallbackContext context)
    {
        if(context.performed && !isScanLocked)
            OnEnterEvent?.Invoke();
    }
}