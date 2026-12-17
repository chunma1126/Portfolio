using Cysharp.Threading.Tasks;
using System.Threading;

public class PhoneCallWaiter
{
    private bool isWaiting;
    private KalexDescriptionData kalexDescription;

    public bool IsWaiting => isWaiting;
    public KalexDescriptionData KalexDescription => kalexDescription;

    public void Begin(KalexDescriptionData kalexDescription)
    {
        this.kalexDescription = kalexDescription;
        isWaiting = true;
    }

    public void End()
    {
        isWaiting = false;
    }

    public UniTask WaitAsync(CancellationToken token)
    {
        return UniTask.WaitWhile(() => isWaiting, cancellationToken: token);
    }
}
