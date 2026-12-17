using Unity.Cinemachine;
using UnityEngine;
using VContainer;
using Utils;

public class ProbFocus : MonoBehaviour
{
    protected CinemachineCamera cinemachineCamera;
    protected MouseModeController mouseModeController;
            
    [SerializeField] protected InputReader inputReader;
    [SerializeField] private bool isMouseHide = true;
    [SerializeField] private SFXPlayer enterSound;
    [SerializeField] private SFXPlayer exitSound;
    
    [Inject]        
    private void Configure(MouseModeController controller)
    {
        mouseModeController = controller;
    }

    protected virtual void Awake()
    {
        cinemachineCamera = GetComponentInChildren<CinemachineCamera>();
    }
    
    public virtual void Enter()
    {
        enterSound.Play();
        CameraControl.Focus(cinemachineCamera);
        inputReader.SetScreenLock(true);
        mouseModeController.Request(this);
        CursorControl.Request(this, !isMouseHide);
    }
    
    public virtual void Exit(bool isGoToOrigin = false)
    {
        exitSound.Play();
        CameraControl.FocusOut(cinemachineCamera, isGoToOrigin);
        inputReader.SetScreenLock(false);
        mouseModeController.Release(this);
        CursorControl.Release(this);
    }
}