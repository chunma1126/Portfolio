using MessagePipe;
using VContainer;

public class MainChannel : Channel
{
    private IPublisher<GameEventType> gameEventPublisher;

    [Inject]
    private void Configure(IPublisher<GameEventType> publisher)
    {
        gameEventPublisher = publisher;
    }
    
    public override void OnComplete()
    {
        
    }
    
    public void StartInspection()
    {
        gameEventPublisher.Publish(GameEventType.InspectionStart);
    }
}
