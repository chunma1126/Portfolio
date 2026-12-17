using Cysharp.Threading.Tasks;
using UnityEngine.Video;
using UnityEngine;

public class CCTVMonitor : MonoBehaviour
{
    [SerializeField] private VideoPlayer leftScreen;
    [SerializeField] private VideoPlayer rightScreen;

    [Header("enter info")]
    [SerializeField] private VideoClip enter;
    [SerializeField] private VideoClip enterBack;
    [SerializeField] private VideoClip enterIdle;
    [Header("Pass info")]
    [SerializeField] private VideoClip pass;
    [SerializeField] private VideoClip passIdle;
    [Header("Kill info")]
    [SerializeField] private VideoClip kill;
    
    [Header("Timing")]
    [SerializeField] private float enterDelay;
    [SerializeField] private float enterDuration = 4f;
    [SerializeField] private float enterBackDuration = 4f;
    [SerializeField] private float passDuration = 6f;
    [SerializeField] private float enterBackDelay = 2f;
    [SerializeField] private float killDelay = 0.2f;
    [SerializeField] private float killDuration = 2f;
            
    private void Awake()
    {
        SetupScreen(leftScreen, enterIdle);
        SetupScreen(rightScreen, passIdle);
    }

    private void OnDestroy()
    {
        Destroy(leftScreen.targetTexture);
        Destroy(rightScreen.targetTexture);
    }

    // RenderTexture로 출력해야 클립 교체 중에도 마지막 프레임이 남는다
    private void SetupScreen(VideoPlayer player, VideoClip sizeSource)
    {
        RenderTexture screenTexture = new RenderTexture((int)sizeSource.width, (int)sizeSource.height, 0);

        player.renderMode = VideoRenderMode.RenderTexture;
        player.targetTexture = screenTexture;
        player.GetComponent<Renderer>().material.mainTexture = screenTexture;
    }

    private void Play(VideoPlayer player, VideoClip clip, bool loop)
    {
        player.clip = clip;
        player.isLooping = loop;
        player.Play();
    }
    
    private UniTask PlayOnceAsync(VideoPlayer player, VideoClip clip, VideoClip idleClip, float duration)
    {
        void HandleClipFinished(VideoPlayer finished)
        {
            finished.loopPointReached -= HandleClipFinished;
            Play(finished, idleClip, true);
        }

        player.loopPointReached += HandleClipFinished;
        Play(player, clip, false);

        return UniTask.WaitForSeconds(duration / player.playbackSpeed, cancellationToken: destroyCancellationToken);
    }
    
    // enterDelay : 입장 영상 재생을 이만큼 뒤로 미룬다
    public async UniTask PlayEnterAsync()
    {
        await UniTask.WaitForSeconds(enterDelay, cancellationToken: destroyCancellationToken);
        await PlayOnceAsync(leftScreen, enter, enterIdle, enterDuration);
    }

    public async UniTask PlayEnterBackAsync()
    {
        await UniTask.WaitForSeconds(enterBackDelay,cancellationToken: destroyCancellationToken);
        await PlayOnceAsync(leftScreen, enterBack, enterIdle, enterBackDuration);
    }
    
    public UniTask PlayPassAsync()
    {
        return PlayOnceAsync(rightScreen, pass, passIdle, passDuration);
    }
    
    public async UniTask PlayKillAsync()
    {
        await PlayOnceAsync(leftScreen,kill, enterIdle, killDuration);
        await UniTask.WaitForSeconds(killDelay,cancellationToken: destroyCancellationToken);
    }
}