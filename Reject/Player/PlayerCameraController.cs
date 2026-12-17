using Cysharp.Threading.Tasks;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;
using Utils;

public class PlayerCameraController : MonoBehaviour
{
    private float pitch;
    private float yaw;
    private float originPitch;
    private float originYaw;
    private Vector2 titleOrigin;
    private float originCameraFOV;

    private CinemachineCamera cinemachineCamera;
    
    [Inject] private TitlePhase titlePhase;
    [Inject] private PhaseManager phaseManager;
    
    [SerializeField] private InputReader inputReader;
    [SerializeField] private float sensitivity = 2f;
    [SerializeField] private float minPitch = -40f;
    [SerializeField] private float maxPitch = 40f;
    [SerializeField] private float minYaw = -60f;
    [SerializeField] private float maxYaw = 60f;
    [SerializeField] [Range(0f, 2f)] private float lookAtDuration = 0.5f;

    [Header("Title info")] 
    [SerializeField] private Vector3 titleCameraOriginRotation;
    [SerializeField] private float titleCameraFOV;
    [SerializeField] private float titleCameraFOVDuration;
    [SerializeField] private float titleCameraLerp;
    [SerializeField] private float titleSensitivity = 0.4f;
    [SerializeField] private Vector2 pitchRange;
    [SerializeField] private Vector2 yawRange;
        
    public Quaternion OriginRotation { get; private set; }
    
    private void Awake()
    { 
       cinemachineCamera = GetComponent<CinemachineCamera>();
        
       Vector3 euler = transform.localRotation.eulerAngles;
       originPitch = euler.x > 180f ? euler.x - 360f : euler.x;
       originYaw = euler.y > 180f ? euler.y - 360f : euler.y;
       pitch = originPitch;
       yaw = originYaw;
       OriginRotation = Quaternion.Euler(originPitch, originYaw, 0f);

       CameraControl.OnCameraReset += ResetPosition;
        
       titlePhase.OnStateChanged += HandleChangeCameraView;
       originCameraFOV = cinemachineCamera.Lens.FieldOfView;
    }
    
    private void HandleChangeCameraView(bool obj)
    {
        if (obj)
        {
            cinemachineCamera.Lens.FieldOfView = titleCameraFOV; 
        }
        else
        {
            float startFOV = cinemachineCamera.Lens.FieldOfView;
            inputReader.SetInput(false);
            Tween tween = DOVirtual.Float(startFOV,originCameraFOV,titleCameraFOVDuration, x =>
            {
                cinemachineCamera.Lens.FieldOfView = x;
            }).SetLink(gameObject);
            tween.OnComplete(() =>
            {
                inputReader.SetInput(true);
            });
        }
    }

    private void OnDestroy()
    {
        CameraControl.OnCameraReset -= ResetPosition;
    }

    private void Update()
    {
        if (!inputReader.IsEnabled) return;
        
        Vector2 look = inputReader.AimPosition;
        
        if (phaseManager.IsPhaseActive(GamePhaseState.Title))
        {
            yaw += look.x * titleSensitivity * Time.deltaTime;
            pitch -= look.y * titleSensitivity * Time.deltaTime;
            
            yaw = Mathf.Clamp(yaw, titleOrigin.y + yawRange.x, titleOrigin.y + yawRange.y);
            pitch = Mathf.Clamp(pitch, titleOrigin.x + pitchRange.x, titleOrigin.x + pitchRange.y);
            
            transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.Euler(new Vector3(pitch,yaw,0)), titleCameraLerp * Time.deltaTime);
        }
        else
        {
            yaw += look.x * sensitivity * Time.deltaTime;
            pitch -= look.y * sensitivity * Time.deltaTime;

            yaw = Mathf.Clamp(yaw, minYaw, maxYaw);
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            
            transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }
    
    public void ResetPosition()
    {
        yaw = originYaw;
        pitch = originPitch;
        inputReader.ResetAimPosition();
        transform.localRotation = OriginRotation;
    }

    public UniTask LookAtAsync(Vector3 worldPosition)
    {
        Quaternion targetRotation = Quaternion.Inverse(transform.parent.rotation) * Quaternion.LookRotation(worldPosition - transform.position);
        Vector3 euler = targetRotation.eulerAngles;
        float targetPitch = Mathf.Clamp(euler.x > 180f ? euler.x - 360f : euler.x, minPitch, maxPitch);
        float targetYaw = Mathf.Clamp(euler.y > 180f ? euler.y - 360f : euler.y, minYaw, maxYaw);
        float startPitch = pitch;
        float startYaw = yaw;

        inputReader.ResetAimPosition();
        return DOVirtual.Float(0f, 1f, lookAtDuration, t =>
        {
            pitch = Mathf.Lerp(startPitch, targetPitch, t);
            yaw = Mathf.Lerp(startYaw, targetYaw, t);
            transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
        }).SetLink(gameObject).ToUniTask(cancellationToken: destroyCancellationToken);
    }

    public void SyncRotation()
    {
        Vector3 euler = transform.localRotation.eulerAngles;
        pitch = euler.x > 180f ? euler.x - 360f : euler.x;
        yaw = euler.y > 180f ? euler.y - 360f : euler.y;
        inputReader.ResetAimPosition();
    }
    
    public void SetTitleRotation()
    {
        transform.localRotation = Quaternion.Euler(titleCameraOriginRotation);
        titleOrigin = titleCameraOriginRotation;
        SyncRotation();
    }
}