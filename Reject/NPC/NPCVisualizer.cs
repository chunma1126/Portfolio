using Random = UnityEngine.Random;
using Cysharp.Threading.Tasks;
using System.Threading;
using DG.Tweening;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class NPCVisualizer : MonoBehaviour
{
    private const float IDLE_ANIMATION_TIME = 0.1f;
    
    private NPCSprite npcSprite;
    private CancellationTokenSource idleCts;
    private CancellationTokenSource talkingCts;
    private IDisposable subscriptions;
        
    [SerializeField] [Range(0,2)] private float enterDuration = 1f;
    [SerializeField] [Range(0,2)] private float exitDuration = 1f;

    [Header("Animation info")] 
    [SerializeField] private Vector2 idleAnimationSpeed;
    [SerializeField] private float takingAnimationSpeed = 0.1f;
    
    [Inject]
    private void Configure(ISubscriber<DialogueChannel, ScreenDialogueMessage> subscriber,ISubscriber<GameEventType> gameEventSubscriber)
    {
        var bag = DisposableBag.CreateBuilder();
        subscriber.Subscribe(DialogueChannel.NpcScreen, HandlePlayTalkingAnimation).AddTo(bag);
        subscriber.Subscribe(DialogueChannel.PlayerScreen, _ => StopTalking()).AddTo(bag);
        gameEventSubscriber.Subscribe(GameEventType.NpcDialogueEnd, HandleStopTalkingAnimation).AddTo(bag);
        subscriptions = bag.Build();
    }
       
    private void Awake()
    {
        npcSprite = GetComponent<NPCSprite>();
    }

    private void Start()
    {
        Clear();
    }
    
    private void OnDestroy()
    {
        subscriptions?.Dispose();

        StopIdle();
        StopTalking();
    }

    private void HandlePlayTalkingAnimation(ScreenDialogueMessage message)
    {
        if(message.HasContent)
            StartTalking();
        else
            StopTalking();
    }

    private void HandleStopTalkingAnimation()
    {
        StopTalking();
    }
        
    private async UniTaskVoid PlayIdleAnimation(Sprite[] sprites, CancellationToken token)
    {
        while (true)
        {
            for (int i = sprites.Length - 1; i >= 0; i--)
            {
                npcSprite.ChangeSprite(NPCPartType.Eye, sprites[i]);
                
                npcSprite.SetActive(NPCPartType.Pupil,false);
                await UniTask.WaitForSeconds(IDLE_ANIMATION_TIME,cancellationToken: token);
                npcSprite.SetActive(NPCPartType.Pupil,true);
            }
            
            await UniTask.WaitForSeconds(Random.Range(idleAnimationSpeed.x, idleAnimationSpeed.y),cancellationToken: token);
        }
    }

    private async UniTaskVoid PlayTalkingAnimation(Sprite[] sprites, CancellationToken token)
    {
        while (true)
        {
            foreach (Sprite item in sprites)
            {
                npcSprite.ChangeSprite(NPCPartType.Mouth, item);
                await UniTask.WaitForSeconds(takingAnimationSpeed, cancellationToken: token);
            }
        }
    }

    private Sprite[] GetPartSprites(NPCPartType partType)
    {
        NPCPartSO part = npcSprite.CurrentFace?.Parts[(int)partType];
        bool hasSprites = part != null && part.Sprites.Length > 0;

        if (!hasSprites)
            return null;

        return part.Sprites;
    }

    private void Cancel(ref CancellationTokenSource cts)
    {
        if (cts == null)
            return;

        cts.Cancel();
        cts.Dispose();
        cts = null;
    }
        
    private void SetColor(Color color)
    {
        npcSprite.SetColor(color);
    }

    private void StartTalking()
    {
        StopTalking();

        Sprite[] sprites = GetPartSprites(NPCPartType.Mouth);
        if (sprites == null)
            return;

        talkingCts = new CancellationTokenSource();
        PlayTalkingAnimation(sprites, talkingCts.Token).Forget();
    }

    private void StopTalking()
    {
        Cancel(ref talkingCts);

        Sprite[] sprites = GetPartSprites(NPCPartType.Mouth);
        if (sprites == null)
            return;

        npcSprite.ChangeSprite(NPCPartType.Mouth, sprites[0]);
    }
    
    private void StartIdle()
    {
        StopIdle();

        Sprite[] sprites = GetPartSprites(NPCPartType.Eye);
        if (sprites == null)
            return;

        idleCts = new CancellationTokenSource();
        PlayIdleAnimation(sprites, idleCts.Token).Forget();
    }

    private void StopIdle()
    {
        Cancel(ref idleCts);
    }
    
    public void SetFace(NPCFace face)
    {
        npcSprite.Apply(face);
        StartIdle();
    }
    
    public Tween Enter()
    {
        SetColor(new Color(0f, 0f, 0f, 0f));

        Sequence sequence = DOTween.Sequence();
        sequence.Append(DOVirtual.Float(0f, 1f, enterDuration * 0.5f, alpha => SetColor(new Color(0f, 0f, 0f, alpha))));
        sequence.Append(DOVirtual.Color(Color.black, Color.white, enterDuration * 0.5f, SetColor));
        sequence.SetLink(gameObject);
        return sequence;
    }

    public Tween Exit()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(DOVirtual.Color(Color.white, Color.black, exitDuration * 0.5f, SetColor));
        sequence.Append(DOVirtual.Float(1f, 0f, exitDuration * 0.5f, alpha => SetColor(new Color(0f, 0f, 0f, alpha))));
        sequence.SetLink(gameObject);
        return sequence;
    }

    public void Clear()
    {
        StopIdle();
        StopTalking();
        SetColor(new Color(0f, 0f, 0f, 0f));
    }
}