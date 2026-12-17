using Cysharp.Threading.Tasks;
using System.Threading;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class InGameDialogueController : MonoBehaviour
{
    private bool hasJudged;
    private bool hasIntroPlayed;
    private bool isQuestionPlaying;
    
    private NPCData currentNpcData;
    private CancellationTokenSource dialogueCts;
    
    private IDisposable subscriptions;
    private MonitorWindowOpener opener;
    private InGameNPCDialogueBox npcDialogueBox;
    private InGamePlayerDialogueController playerDialogueBox;
    
    [Inject] private FineData fineData;
    [Inject] private EventScheduler eventScheduler;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private IPublisher<NoticeData> noticePublisher;
    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    [Inject] private IPublisher<DialogueChannel, ScreenDialogueMessage> screenDialoguePublisher;
    
    [Inject]
    private void Configure(ISubscriber<DialogueChannel, IDialogueContent> dialogueSubscriber,
        ISubscriber<JudgmentType> judgmentSubscriber, ISubscriber<NPCData> npcDataSubscriber, 
        ISubscriber<CheckReport> inspectionSubscriber, ISubscriber<StringEventType, string> storyEventSubscriber)
    {
        subscriptions?.Dispose();
        
        var bag = DisposableBag.CreateBuilder();
        dialogueSubscriber.Subscribe(DialogueChannel.Npc, HandleStartDialogue).AddTo(bag);
        judgmentSubscriber.Subscribe(HandleJudgment).AddTo(bag);
        npcDataSubscriber.Subscribe(HandleNpcData).AddTo(bag);
        inspectionSubscriber.Subscribe(HandleStartQuestion).AddTo(bag);
        storyEventSubscriber.Subscribe(StringEventType.StoryEvent, HandleStoryEvent).AddTo(bag);
        subscriptions = bag.Build();
    }
    
    private void Awake()
    {
        playerDialogueBox = GetComponentInChildren<InGamePlayerDialogueController>(true);
        npcDialogueBox = GetComponentInChildren<InGameNPCDialogueBox>(true);
        opener = GetComponent<MonitorWindowOpener>();
    }
    
    private void OnDestroy()
    {
        subscriptions?.Dispose();
        CancelDialogue();
    }
    
    private void HandleJudgment(JudgmentType judgmentType)
    {
        hasJudged = true;

        if (currentNpcData != null && currentNpcData.npcDialogueInfo.dialogueData.TryGetJudgmentNode(judgmentType, out SpecialNPCDescriptionData node))
            PlayJudgmentDialogueAsync(node).Forget();
    }

    private async UniTaskVoid PlayJudgmentDialogueAsync(SpecialNPCDescriptionData node)
    {
        try
        {
            await PlaySpecialDialogueAsync(node);
        }
        finally
        {
            gameEventPublisher.Publish(GameEventType.JudgmentDialogueEnd);
        }
    }
    
    private void HandleNpcData(NPCData npcData)
    {
        if (npcData == null)
        {
            hasJudged = true;
            return;
        }

        currentNpcData = npcData;
        hasJudged = false;
        hasIntroPlayed = false;
    }
    
    private void HandleStartDialogue(IDialogueContent data)
    {
        CancellationToken token = RestartDialogue();

        if (data == null)
        {
            ClearScreen();
            return;
        }
                
        DialogueSequenceAsync(data, token).Forget();
    }
    
    private void HandleStartQuestion(CheckReport report)
    {
        if (currentNpcData == null || isQuestionPlaying || hasJudged)
            return;
                
        QuestionSequenceAsync(report.inquiry,RestartDialogue()).Forget();
    }
    
    private void HandleStoryEvent(string eventId)
    {
        if (eventId == DescriptionKey.REQUIRE_DOCUMENT)
            OpenAllDocuments();
        else if (eventId == DescriptionKey.REQUIRE_BODY_INSPECTION)
            opener.OpenBodyInspection(currentNpcData);
        else if (eventId == DescriptionKey.SUBMIT_ITEM)
            PlaySubmitItemDialogue();
    }

    private void PlaySubmitItemDialogue()
    {
        NPCDialogueData dialogueData = currentNpcData.npcDialogueInfo.dialogueData;
        SpecialNPCDescriptionData node = dialogueData.SubmitItem;
        dialogueData.SubmitItem = null;
        PlaySpecialDialogueAsync(node).Forget();
    }

    private void OpenAllDocuments()
    {
        foreach (DocumentType type in Enum.GetValues(typeof(DocumentType)))
        {
            if (type == DocumentType.None)
                continue;

            if (currentNpcData.HasDocument(type))
                opener.OpenDocument(currentNpcData,type);
        }
        eventScheduler.HandleAllDocumentsSubmitted();
    }

    private async UniTask PlayNPCDescription(string inquiry, CancellationToken token)
    {
        if (currentNpcData.npcDialogueInfo.dialogueData.TryGet(inquiry, out DescriptionData npcAnswer))
        {
            await npcDialogueBox.Play(npcAnswer, token);
        }
    }
    
    private async UniTask PlayIntroFlow(CancellationToken token)
    {
        if (currentNpcData == null)
        {
            Debug.LogError($"[{nameof(InGameDialogueController)}] : intro npc is null!!!");
            return;
        }

        SpecialNPCDescriptionData specialNpcIntro = currentNpcData.npcDialogueInfo.dialogueData.Intro;
        if (specialNpcIntro != null)
        {
            await PlaySpecialDialogueAsync(specialNpcIntro);
            token = dialogueCts.Token;
        }
        else
        {
            currentNpcData.npcDialogueInfo.dialogueData.TryGet(DescriptionKey.GREETING, out DescriptionData greeting);
            await npcDialogueBox.Play(greeting, token);
        }

        playerDialogueBox.SelectIntroAsync(token).Forget();
    }
    
    private async UniTask PlaySpecialDialogueAsync(SpecialNPCDescriptionData node)
    {
        CancellationToken token = RestartDialogue();

        while (node != null)
        {
            if (node.npcContent != null)
                await npcDialogueBox.Play(node.npcContent, token);

            if (node.npcImage != null)
                await ShowStoryImageAsync(node.npcImage, token);

            if (!node.HasChoices)
                break;

            node = await playerDialogueBox.SelectAsync(node.playerSelectDataList, token);
        }
    }
    
    private async UniTask ShowStoryImageAsync(Sprite image, CancellationToken token)
    {
        WindowStoryImage window = screenWindowManager.Open<WindowStoryImage>(WindowType.StoryImage);
        window.SetData(image);
        try
        {
            await window.WaitForClose.AttachExternalCancellation(token);
        }
        finally
        {
            screenWindowManager.Close(WindowType.StoryImage);
        }
    }

    private async UniTask QuestionSequenceAsync(string inquiry, CancellationToken token)
    {
        isQuestionPlaying = true;

        if (inquiry == DescriptionKey.REQUIRE_DOCUMENT)
        {
            await PlayNPCDescription(inquiry,token);
            OpenAllDocuments();
        }
        else
        {
            DescriptionData questionDescription = playerDialogueBox.GetDescription(inquiry);
            if (questionDescription != null)
                await playerDialogueBox.Play(questionDescription, token);

            bool isHandOver = TryReleaseRefusedDocument(out DocumentType refusedDocument);
            if (isHandOver)
                inquiry = InquiryKey.Require(refusedDocument);

            // TryPayFine();
            if (currentNpcData.npcDialogueInfo.dialogueData.TryGetNode(inquiry, out SpecialNPCDescriptionData node))
            {
                await PlaySpecialDialogueAsync(node);
            }
            else
            {
                currentNpcData.npcDialogueInfo.dialogueData.TryGet(inquiry, out DescriptionData answer);
                await npcDialogueBox.Play(answer,token,GetScanBoxData(inquiry));
            }

            if (isHandOver)
                opener.OpenDocument(currentNpcData,refusedDocument);
            else if (inquiry == DescriptionKey.REQUIRE_BODY_INSPECTION)
                opener.OpenBodyInspection(currentNpcData);
        }

        isQuestionPlaying = false;
        
        void TryPayFine()
        {
            if (inquiry == InquiryKey.Wrong(InspectionCategory.BoardingDate))
            {
                fineData.PayFine();
            
                NoticeData fineNoticeData = new NoticeData();
                fineNoticeData.hideDelay = -1;
                fineNoticeData.noticeTitle = "벌금을 받았습니다!";
                fineNoticeData.noticeDescription = $"{fineData.FineAmount}원 을 제출 하였습니다.";
                noticePublisher.Publish(fineNoticeData);
            }
        }
        
        bool TryReleaseRefusedDocument(out DocumentType document)
        {
            return InquiryKey.TryGetDocument(inquiry, InquiryKey.NO_ENTRY, out document)
                   && currentNpcData.HasDocument(document)
                   && currentNpcData.npcDialogueInfo.shouldRejectList.Remove(document);
        }
    }
     
    private NPCDialogueData GetScanBoxData(string inquiry)
    {
        NPCDialogueData scanBoxData = null;
        if (inquiry == InquiryKey.ASK_VISIT_PURPOSE)
            scanBoxData = currentNpcData.npcDialogueInfo.dialogueData;
        return scanBoxData;
    }

    private async UniTaskVoid DialogueSequenceAsync(IDialogueContent data, CancellationToken token)
    {
        bool isIntro = !hasJudged && !hasIntroPlayed;
        
        if (isIntro)
        {
            hasIntroPlayed = true;
            await PlayIntroFlow(token);
        }
        else
        {
            await npcDialogueBox.Play(data, token);
        }
    }
        
    private CancellationToken RestartDialogue()
    {
        CancelDialogue();
        isQuestionPlaying = false;
        dialogueCts = new CancellationTokenSource();
        return dialogueCts.Token;
    }
    
    private void ClearScreen()
    {
        screenDialoguePublisher.Publish(DialogueChannel.NpcScreen, default);
        screenDialoguePublisher.Publish(DialogueChannel.PlayerScreen, default);
    }
    
    private void CancelDialogue()
    {
        if (dialogueCts == null)
            return;
        
        dialogueCts.Cancel();
        dialogueCts.Dispose();
        dialogueCts = null;
    }
}