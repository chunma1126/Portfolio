using Cysharp.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;

public class PlayerAutoAnimator : MonoBehaviour
{
    private PlayerHandController handController;
    private PlayerAnimatorController animatorController;
    private CinemachineBrain cinemachineBrain;

    [Inject] private PhaseManager phaseManager;

    [SerializeField] private PainKiller painKiller;
    
    private void Awake()
    {
        handController = GetComponent<PlayerHandController>();
        animatorController = GetComponent<PlayerAnimatorController>();
        cinemachineBrain = GetComponentInChildren<CinemachineBrain>();
    }
        
    private async UniTaskVoid GrabPainKillerAfterBlend()
    {
        await UniTask.NextFrame(destroyCancellationToken);
        await UniTask.WaitWhile(() => cinemachineBrain.IsBlending, cancellationToken: destroyCancellationToken);

        handController.Grab(painKiller);
        animatorController.StartAnimation();
    }

    public void PlayPainKillerAnimation()
    {
        GrabPainKillerAfterBlend().Forget();
    }

    public async UniTask AnswerPhoneAsync(Phone phone)
    {
        await UniTask.NextFrame(destroyCancellationToken);
        await UniTask.WaitWhile(() => cinemachineBrain.IsBlending, cancellationToken: destroyCancellationToken);

        handController.Grab(phone);
    }
}