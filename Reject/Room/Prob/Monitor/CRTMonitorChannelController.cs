using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using MessagePipe;
using VContainer;
using System;

public class CRTMonitorChannelController : MonoBehaviour
{
    private Light monitorLight;
    private IDisposable subscriptions;
    private Color originMonitorLightColor;
    private CancellationTokenSource changeCts;
    
    private Channel currentChannel;
    private CRTMonitorMaterialController crtMaterial;
    private Screen screen;
    
    [Inject] private ChannelController channelController;
    
    [SerializeField] private Texture mainChannel;
    [SerializeField] private Color noiseLightColor;
    [SerializeField] private float changeDuration = 1.2f;

    [Inject]
    private void Configure(ISubscriber<StringEventType,string> subscriber, ISubscriber<GameEventType> gameEventSubscriber)
    {
        var bag = DisposableBag.CreateBuilder();
        subscriber.Subscribe(StringEventType.ChannelChange,HandleChangeChannel).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.ChannelMainChange, HandleChangeMainChannel).AddTo(bag);
        subscriptions = bag.Build();
    }
    
    private void Awake()
    {
        monitorLight = GetComponentInChildren<Light>();
        crtMaterial = GetComponent<CRTMonitorMaterialController>();
        screen = GetComponentInChildren<Screen>();
    }

    private void Start()
    {
        originMonitorLightColor = monitorLight.color;
    }

    private void OnDestroy()
    {
        subscriptions?.Dispose();

        changeCts?.Cancel();
        changeCts?.Dispose();
    }
    
    private void HandleChangeMainChannel()
    {
        if (currentChannel != null)
        {
            channelController.Destroy(currentChannel);
            currentChannel = null;
        }
        
        ChangeChannelAsync(mainChannel).Forget();
    }
    
    private void HandleChangeChannel(string key)
    {
        if (channelController.TryGetValue(key , out var channel))
        {
            if(currentChannel != null)
                channelController.Destroy(currentChannel);
                        
            currentChannel = channelController.Create(channel);
            ChangeChannelAsync(currentChannel.OutputTexture,currentChannel.OnComplete).Forget();
        }
    }
    
    private async UniTaskVoid ChangeChannelAsync(Texture texture,Action onComplete = null)
    {
        CancellationToken token = RefreshChangeToken();
        
        crtMaterial.SetNoiseProgress(1);
        monitorLight.color = noiseLightColor;
 
        bool isCanceled = await UniTask.Delay(TimeSpan.FromSeconds(changeDuration), cancellationToken: token).SuppressCancellationThrow();
        if (isCanceled)
            return;
        
        crtMaterial.SetNoiseProgress(0);
        monitorLight.color = originMonitorLightColor;
        crtMaterial.SetTexture(texture);
        screen.ScreenRT = texture as RenderTexture;

        onComplete?.Invoke();
    }
    
    private CancellationToken RefreshChangeToken()
    {
        changeCts?.Cancel();
        changeCts?.Dispose();
        changeCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());

        return changeCts.Token;
    }
}