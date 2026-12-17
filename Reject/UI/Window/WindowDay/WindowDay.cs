using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using DG.Tweening;
using MessagePipe;
using UnityEngine;
using VContainer;

public class WindowDay : WindowBase
{
    private DayText dayText;
    
    [Inject] private PlayerHunger playerHunger;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    
    [SerializeField] private Color lastDayColor;
    [SerializeField] private Color nextDayColor;
    [SerializeField] private Color currentDayColor;

    [SerializeField] [Range(0,2)] private float elementShowDuration;
    [SerializeField] [Range(0,2)] private float elementHideDuration;
    [SerializeField] [Range(0,2)] private float textAnimationDelayTime;
    [SerializeField] private CanvasGroup elementCanvasGroup;
    [SerializeField] private Image[] iconList;
    
    [Header("Audio")]
    [SerializeField] private SFXPlayer transitionSound;
    [SerializeField] private BGMPlayer dayBgmPlayer;

    public float HideDuration => hideDelay + hideFadeDuration;
    
    public override void Init()
    {
        dayText = GetComponentInChildren<DayText>();
    }
    
    public async UniTask PlayAnimation(int day)
    {
        dayBgmPlayer.Play();
        dayText.SetText(day.ToString());
        
        elementCanvasGroup.alpha = 0;
        for (int i = 0; i < iconList.Length; i++)
        {
            iconList[i].gameObject.SetActive(i < Day.LAST_DAY);
            iconList[i].color = i < day ? lastDayColor : nextDayColor;
        }
        iconList[day].color = currentDayColor;
        
        await UniTask.WaitForSeconds(showFadeDuration,cancellationToken:destroyCancellationToken);
        await elementCanvasGroup.DOFade(1, elementShowDuration).SetLink(gameObject).ToUniTask(TweenCancelBehaviour.CompleteAndCancelAwait,destroyCancellationToken);
        await UniTask.WaitForSeconds(textAnimationDelayTime,cancellationToken:destroyCancellationToken);
        
        transitionSound.Play();
        
        var completionSource = new UniTaskCompletionSource();
        playerHunger.UseFood();

        dayText.PlayAnimation(day, day + 1, async () =>
        {
            await elementCanvasGroup.DOFade(0, elementHideDuration).SetLink(gameObject).ToUniTask(TweenCancelBehaviour.CompleteAndCancelAwait,destroyCancellationToken);
            screenWindowManager.Close(WindowType.Day);
            completionSource.TrySetResult();
        });
        await completionSource.Task;
    }
    
    protected override void DestroySelf()
    {
        PublishFirstRadioPlayDelayed().Forget();

        base.DestroySelf();
    }
    
    private async UniTaskVoid PublishFirstRadioPlayDelayed()
    {
        inputReader.SetInput(false);
        await UniTask.WaitForSeconds(0.7f);
        gameEventPublisher.Publish(GameEventType.RadioFirstPlay);
        inputReader.SetInput(true);
    }
}