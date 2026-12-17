using Cysharp.Threading.Tasks;
using MessagePipe;
using VContainer;
using Utils;

public class BriefingPhase : GamePhase
{
    private bool isDayAnimationPlayed;
    private IUseable dayFirstUseable;
    private FaxMachine faxMachine;

    [Inject] private Day day;
    [Inject] private ScreenWindowManager screenWindowManager;

    [Inject] private PlayerHandController playerHandController;

    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    [Inject] private IPublisher<StringEventType,string> channelPublisher;
    [Inject] private IPublisher<BooleanEventType,bool> monitorSwitchPublisher;
    [Inject] private IPublisher<DialogueChannel, IDialogueContent> dialoguePublisher;
    public override GamePhaseState PhaseState => GamePhaseState.Briefing;

    public override void Enter()
    {
        isDayAnimationPlayed = false;

        //CameraControl.ResetCamera();
        gameEventPublisher.Publish(GameEventType.PlayerHandClear);

        //playerHandController.Use(dayFirstUseable);
        faxMachine.OnRedLight();

        channelPublisher.Publish(StringEventType.ChannelChange,ChannelList.MAIN);
        monitorSwitchPublisher.Publish(BooleanEventType.MonitorSwitch,false);
    }
    
    public override void Exit()
    {
        faxMachine.OnRedLight();
        gameEventPublisher.Publish(GameEventType.PhoneIncomingCancel);
        monitorSwitchPublisher.Publish(BooleanEventType.MonitorSwitch,true);
    }

    public async UniTask PlayDayAnimation()
    {
        if (isDayAnimationPlayed)
            return;

        isDayAnimationPlayed = true;
        WindowDay window = screenWindowManager.Open<WindowDay>(WindowType.Day);
        await window.PlayAnimation(day.CurrentDay);
    }

    public void SetDayFirstUseable(IUseable dayFirstUseable)
    {
        this.dayFirstUseable = dayFirstUseable;
    }
    
    public void SetFaxMachine(FaxMachine faxMachine)
    {
        this.faxMachine = faxMachine;
    }
}