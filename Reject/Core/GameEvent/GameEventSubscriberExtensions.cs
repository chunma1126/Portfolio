using System;
using MessagePipe;

public static class GameEventSubscriberExtensions
{
    public static IDisposable Subscribe(this ISubscriber<GameEventType> subscriber, GameEventType type, Action handler)
    {
        return subscriber.Subscribe(_ => handler(), received => received == type);
    }
}
