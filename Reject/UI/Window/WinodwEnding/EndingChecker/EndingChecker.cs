using Cysharp.Threading.Tasks;

public abstract class EndingChecker 
{
    private EndingData endingData;
    protected abstract string EndingName { get; }
    public abstract bool IsGameOver { get; }
    public virtual string PlayerMonologueKey => string.Empty;
    public EndingData EndingData => endingData;
    
    protected EndingChecker()
    {
        Init().Forget();
    }
    
    private async UniTask Init()
    {
        endingData = await SetData();
    }
    
    private UniTask<EndingData> SetData()
    {
        return DataManager.GetEndingData(EndingName);
    }
    
    public abstract bool IsTriggered();
}