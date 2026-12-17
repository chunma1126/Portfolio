using Cysharp.Threading.Tasks;
using System.Threading;
using MessagePipe;
using UnityEngine;
using DG.Tweening;
using System;

public abstract class InGameDialogueBox : MonoBehaviour,IVisible
{
    private DialogueText dialogueText;
    private CanvasGroup canvasGroup;
    private IDisposable dialogueSubscription;
    private CancellationTokenSource dialogueCts;
    private UniTaskCompletionSource typingSource;
    private bool isWaitingForInput;

    protected event Action<Vector2> OnCurrentLineSizeEvent;
    
    [Header("Speed")]
    [SerializeField] [Range(0f, 3f)] protected float dialogueDelay = 0.5f;
    [SerializeField] [Range(0f, 2f)] protected float fadeDuration = 0.3f;
    [SerializeField] [Range(0, 0.5f)] private float typingSpeed = 0.05f;

    [Header("Input")]
    [SerializeField] private InputReader inputReader;

    [Header("Next")]
    [SerializeField] private GameObject nextArrow;

    [Header("Sound")]
    [SerializeField] private SFXPlayer lineSound;

    public UniTask TypingTask => typingSource == null ? UniTask.CompletedTask : typingSource.Task;
    public bool IsShow { get; private set; } = false;

    protected virtual bool WaitsForInput => true;

    protected virtual void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        dialogueText = GetComponentInChildren<DialogueText>(true);

        if (!WaitsForInput)
            return;

        inputReader.OnDialogueNextEvent += HandleNextInput;
        inputReader.OnEnterEvent += HandleNextInput;
    }
    
    private void Start()
    {
        if(!IsShow)
            Hide();
    }
    
    protected virtual void OnDestroy()
    {
        if (WaitsForInput)
        {
            inputReader.OnDialogueNextEvent -= HandleNextInput;
            inputReader.OnEnterEvent -= HandleNextInput;
        }

        dialogueSubscription?.Dispose();
        CancelDialogue();
    }

    private void HandleNextInput()
    {
        if (isWaitingForInput)
            isWaitingForInput = false;
        else
            dialogueText.CompleteTyping();
    }

    private void StopLineSound()
    {
        if (lineSound != null)
            lineSound.Stop();
    }

    private void SetNextArrow(bool isActive)
    {
        if (nextArrow == null)
            return;
        nextArrow.SetActive(isActive);
    }

    private async UniTask WaitForInputAsync(CancellationToken token)
    {
        isWaitingForInput = true;
        SetNextArrow(true);
        await UniTask.WaitUntil(() => !isWaitingForInput, cancellationToken: token);
        SetNextArrow(false);
    }
            
    protected void SubscribeDialogue(ISubscriber<DialogueChannel, ScreenDialogueMessage> subscriber, DialogueChannel channel)
    {
        dialogueSubscription = subscriber.Subscribe(channel, HandleStartDialogue);
    }
    
    protected void Play(ScreenDialogueMessage message)
    {
        HandleStartDialogue(message);
    }
    
    protected virtual void CancelDialogue()
    {
        canvasGroup?.DOKill();
        typingSource?.TrySetResult();
        SetNextArrow(false);

        if (dialogueCts == null)
            return;

        dialogueCts.Cancel();
        dialogueCts.Dispose();
        dialogueCts = null;
    }
    
    protected virtual async UniTask FadeAsync(float targetAlpha)
    {
        await canvasGroup.DOFade(targetAlpha, fadeDuration)
            .SetLink(gameObject)
            .ToUniTask(cancellationToken: this.GetCancellationTokenOnDestroy());
    }
        
    private void HandleStartDialogue(ScreenDialogueMessage message)
    {
        CancelDialogue();

        if (!message.HasContent)
        {
            if (gameObject.activeSelf)
                Hide();
            return;
        }

        typingSource = new UniTaskCompletionSource();
        dialogueCts = new CancellationTokenSource();
        DialogueSequenceAsync(message, typingSource, dialogueCts.Token).Forget();
    }
    
    private async UniTaskVoid DialogueSequenceAsync(ScreenDialogueMessage message, UniTaskCompletionSource source, CancellationToken token)
    {
        if (WaitsForInput)
            inputReader.SetDialogueLock(true);

        try
        {
            if (gameObject.activeSelf)
            {
                await UniTask.WaitForSeconds(dialogueDelay, cancellationToken: token);
                _ = canvasGroup.DOFade(1f, fadeDuration).SetLink(gameObject);
            }
            else
            {
                Show();
            }

            dialogueText.Clear();

            IDialogueContent[] content = message.Contents;
            for (int i = 0; i < content.Length; i++)
            {
                for (int j = 0; j <  content[i].Length; j++)
                {
                    if (i > 0 || j > 0)
                        dialogueText.Clear();
                    OnCurrentLineSizeEvent?.Invoke(dialogueText.GetPreferredSize(content[i][j]));
                    if (lineSound != null)
                        lineSound.Play();
                    await dialogueText.TypeLineAsync(content[i][j],typingSpeed,token);
                    StopLineSound();
                    if (WaitsForInput)
                        await WaitForInputAsync(token);
                }
            }

            source.TrySetResult();
        }
        finally
        {
            if (WaitsForInput)
                inputReader.SetDialogueLock(false);
        }
    }
        
    private async UniTask ShowAsync()
    {
        gameObject.SetActive(true);
        await FadeAsync(1f);
    }
    
    private async UniTask HideAsync()
    {
        await FadeAsync(0f);
        gameObject.SetActive(false);
        dialogueText.Clear();
    }
    
    public void Show()
    {
        IsShow = true;
        canvasGroup.alpha = 0f;
        ShowAsync().Forget();
    }
        
    public void Hide()
    {
        IsShow = false;
        CancelDialogue();
        StopLineSound();
        HideAsync().Forget();
    }

    public void HideImmediate()
    {
        IsShow = false;
        CancelDialogue();
        StopLineSound();
        canvasGroup.alpha = 0f;
        dialogueText.Clear();
        gameObject.SetActive(false);
    }
}