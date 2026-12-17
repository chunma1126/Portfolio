using DG.Tweening;
using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    private readonly int TRIGGER_HASH = Animator.StringToHash("Trigger");
    private readonly int ANIMATION_TYPE_HASH = Animator.StringToHash("ItemType");

    private Animator animator;
    private RuntimeAnimatorController runtimeAnimatorController;
    private PlayerCameraController playerCameraController;
    private PlayerHandController playerHandController;
    
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Vector3 startRotation;
    [SerializeField] private float lerpDuration = 0.3f;
    
    private void Awake()
    {
        animator = GetComponent<Animator>();
        playerHandController = GetComponent<PlayerHandController>();
        playerCameraController = GetComponentInChildren<PlayerCameraController>();
    }

    private void Start()
    {
        runtimeAnimatorController = animator.runtimeAnimatorController;
        animator.runtimeAnimatorController = null;
    }

    private void EnterAnimation()
    {
        animator.enabled = true;
        animator.runtimeAnimatorController = runtimeAnimatorController;

        animator.SetTrigger(TRIGGER_HASH);
        animator.SetInteger(ANIMATION_TYPE_HASH,  (playerHandController.HeldItem as Item).animationType);
    }

    public void Play()
    {
        EnterAnimation();
    }

    public void StartAnimation()
    {
        inputReader.SetInput(false);

        Quaternion targetRot = Quaternion.Euler(startRotation);
        playerCameraController.transform.DOLocalRotateQuaternion(targetRot, lerpDuration)
            .SetEase(Ease.InOutSine)
            .SetLink(gameObject)
            .OnComplete(EnterAnimation);
    }

    public void StopAnimation()
    {
        animator.enabled = false;
        animator.runtimeAnimatorController = null;

        playerCameraController.SyncRotation();
        inputReader.SetInput(true);
    }

    
    public void AnimationEvent()
    {
        (playerHandController.HeldItem as Item).AnimationEvent();
    }
}