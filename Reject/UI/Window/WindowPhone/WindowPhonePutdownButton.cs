using MessagePipe;
using VContainer;

public class WindowPhonePutdownButton : ButtonBase
{
    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    
    public override void OnClick()
    {
        gameEventPublisher.Publish(GameEventType.ItemUnGrab);
    }
}