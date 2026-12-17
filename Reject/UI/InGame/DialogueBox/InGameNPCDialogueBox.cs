using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.UI;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class InGameNPCDialogueBox : InGameDialogueBox
{
    private IDisposable iDisposable;
    
    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    [Inject] private IPublisher<DialogueChannel, ScreenDialogueMessage> screenDialoguePublisher;

    [Header("Hide Delay")]
    [SerializeField] [Range(0f, 5f)] private float hideDelay = 1f;

    [Header("NPC Image")]
    [SerializeField] private Image[] npcImage;
    [SerializeField] private GameObject npcRoot;
    [SerializeField] private GameObject kalexImage;
    
    [Inject]
    private void Configure(ISubscriber<DialogueChannel, ScreenDialogueMessage> subscriber, ISubscriber<NPCData> npcSubscriber)
    {
        SubscribeDialogue(subscriber, DialogueChannel.NpcScreen);
        iDisposable = npcSubscriber.Subscribe(HandleChangeNPC);
    }
    
    protected override void OnDestroy()
    {
        iDisposable?.Dispose();
        base.OnDestroy();
    }
    
    private void HandleChangeNPC(NPCData npcData)
    {
        if (npcData == null)
            return;

        var parts = npcData.CreateFace().Parts;
        for (int i = 0; i < parts.Count; i++)
        {
            NPCPartSO part = parts[i];
            bool canApply = part != null && part.Sprites.Length > 0;

            npcImage[i].enabled = canApply;
            if (canApply)
                npcImage[i].sprite = part.Sprites[0];
        }
    }
    
    private void SetKalexImage(bool isKalex)
    {
        npcRoot.SetActive(!isKalex);
        kalexImage.SetActive(isKalex);
    }

    private async UniTask PlayTypingAsync(IDialogueContent content, CancellationToken token, NPCDialogueData scanBoxData = null)
    {
        screenDialoguePublisher.Publish(DialogueChannel.NpcScreen, new ScreenDialogueMessage(content, scanBoxData));
        await TypingTask.AttachExternalCancellation(token);

        gameEventPublisher.Publish(GameEventType.NpcDialogueEnd);
    }

    protected override UniTask FadeAsync(float targetAlpha)
    {
        Color npcImageColor = Color.white * targetAlpha;
        npcImageColor.a = 1f;
        
        foreach (var item in npcImage)
            item.color = npcImageColor;
        
        return base.FadeAsync(targetAlpha);
    }
        
    public async UniTask Play(IDialogueContent content, CancellationToken token, NPCDialogueData scanBoxData = null)
    {
        await PlayTypingAsync(content, token, scanBoxData);

        if (!IsShow)
            return;
        await UniTask.WaitForSeconds(hideDelay, cancellationToken: token);
        Hide();
    }

    public async UniTask Play(KalexDescriptionData content, CancellationToken token)
    {
        SetKalexImage(true);
        if (content.isDeath)
        {
            await Play((DescriptionData)content, token);
        }
        else
        {
            await PlayTypingAsync(content, token);
            Hide();
        }
        await UniTask.WaitWhile(() => gameObject.activeSelf, cancellationToken: token);
        SetKalexImage(false);
    }
}