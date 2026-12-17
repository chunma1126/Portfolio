using MessagePipe;
using UnityEngine;
using VContainer;

public class JudgmentButton : MonoBehaviour
{
    private IPublisher<JudgmentType> judgmentPublisher;
    private ButtonModel buttonModel;

    [Inject] private ToDayNPCCounter toDayNpcCounter;
    [Inject] private JudgmentController judgmentController;

    [SerializeField] private JudgmentType judgmentType;
    [SerializeField] private SFXPlayer pressSound;

    [Inject]
    private void Configure(IPublisher<JudgmentType> publisher)
    {
        judgmentPublisher = publisher;
    }

    private void Awake()
    {
        buttonModel = GetComponent<ButtonModel>();
    }

    private void Start()
    {
        judgmentController.OnLockChanged += UpdateLock;
        UpdateLock();
    }

    private void OnDestroy()
    {
        judgmentController.OnLockChanged -= UpdateLock;
    }

    private void UpdateLock()
    {
        buttonModel.SetLock(judgmentController.IsLocked(judgmentType));
    }

    public void Use()
    {
        pressSound.Play();
        judgmentPublisher.Publish(judgmentType);
        toDayNpcCounter.GetCounter(judgmentType).Increase();
    }
}