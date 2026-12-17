using VContainer;
using System;

public class InspectionPhase : GamePhase
{
    [Inject] private ToDayScoreCounter toDayScoreCounter;
    [Inject] private MonitorWindowManager monitorWindowManager;
    [Inject] private ButtonPanel buttonPanel;
    
    //[Inject] private IPublisher<StringEventType,string> channelPublisher;

    public override GamePhaseState PhaseState => GamePhaseState.Inspection;
    public event Action OnWindowCreatorEvent;
    
    public override void Enter()
    {
        monitorWindowManager.CloseAll();
        OnWindowCreatorEvent?.Invoke();
    }
    
    public override void Exit()
    {
        buttonPanel.Init();
        //channelPublisher.Publish(StringEventType.ChannelChange,ChannelList.INSPECTION_END);
    }
}