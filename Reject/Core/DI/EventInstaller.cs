using VContainer.Unity;
using MessagePipe;
using VContainer;

public class EventInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        var options = builder.RegisterMessagePipe();
        builder.RegisterMessageBroker<NPCData>(options);
        builder.RegisterMessageBroker<NoticeData>(options);
        builder.RegisterMessageBroker<CheckData>(options);
        builder.RegisterMessageBroker<CheckReport>(options);
        builder.RegisterMessageBroker<JudgmentType>(options);
        builder.RegisterMessageBroker<RadioSchedule>(options);
        builder.RegisterMessageBroker<WindowMonitorBase>(options);
        builder.RegisterMessageBroker<LookTargetEvent>(options);
        builder.RegisterMessageBroker<NpcBodyInspectionItemSlot>(options);
        builder.RegisterMessageBroker<ControlGuideData[]>(options);
        builder.RegisterMessageBroker<CheckResult,CheckReport>(options);
        builder.RegisterMessageBroker<DialogueChannel,IDialogueContent>(options);
        builder.RegisterMessageBroker<PointerEventType, PointerScreenEvent>(options);
        builder.RegisterMessageBroker<DialogueChannel,ScreenDialogueMessage>(options);
        builder.RegisterMessageBroker<GameEventType>(options);
        builder.RegisterMessageBroker<StringEventType,string>(options);
        builder.RegisterMessageBroker<BooleanEventType,bool>(options);
        builder.RegisterMessageBroker<TrustEvent>(options);
    }
}