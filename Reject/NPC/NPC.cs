using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using DG.Tweening;
using MessagePipe;
using VContainer;
using System;

public class NPC : MonoBehaviour
{
    private bool hasJudged;
    private NPCData currentNpc;
    private NPCVisualizer npcVisualizer;
    private HashSet<string> rebuttedInquiries = new HashSet<string>();
    private HashSet<JudgmentType> expectedJudgments = new HashSet<JudgmentType>();
        
    private IDisposable subscriptions;
    
    [Inject] private IPublisher<DialogueChannel, IDialogueContent> dialoguePublisher;
    [Inject] private IPublisher<NPCData> npcDataPublisher;
    [Inject] private Day day;
    [Inject] private FineData fineData;
    [Inject] private ToDayScoreCounter toDayScoreCounter;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private JudgmentController judgmentController;
    
    [SerializeField] private NPCSprite idCardFace;
        
    public bool HasNpc => currentNpc != null;
    
    [Inject]
    private void Configure(ISubscriber<JudgmentType> subscriber, ISubscriber<CheckReport> inquirySubscriber)
    {
        if (subscriptions != null)
            return;
        
        var bag = DisposableBag.CreateBuilder();
        subscriber.Subscribe(HandleJudgment).AddTo(bag);
        inquirySubscriber.Subscribe(HandleInquiry).AddTo(bag);
        subscriptions = bag.Build();
    }
    
    private void Awake()
    {
        npcVisualizer = GetComponent<NPCVisualizer>();
    }

    private void OnDestroy()
    {
        subscriptions.Dispose();
    }
    
    private void HandleJudgment(JudgmentType judgmentType)
    {
        if (hasJudged)
            return;

        if (currentNpc == null)
        {
            Debug.Log("[NPC] : npc data is null");
            return;
        }
        hasJudged = true;

        //approve, deny 대사가 없는 경우도 존재하기 때문에.
        if (!HasJudgmentNode(judgmentType) && currentNpc.npcDialogueInfo.dialogueData.TryGetJudgment(judgmentType, out var descriptionData))
        {
            dialoguePublisher.Publish(DialogueChannel.Npc, descriptionData);
        }
        
        CollectExpectedJudgments(out string reason);
        bool isCorrect = expectedJudgments.Contains(judgmentType);
        JudgmentType answerJudgment = isCorrect ? judgmentType : GetMostSevereJudgment();

        toDayScoreCounter.CheckNPCType(judgmentType, answerJudgment);

        string result = isCorrect ? "정답" : "오답";
        string expected = string.Join(", ", expectedJudgments);

        if(currentNpc.npcDocumentInventory.idCard != null)
            Debug.Log($"[NPC : {currentNpc.npcDocumentInventory.idCard.npcName.Value}] {result} - 플레이어 : {judgmentType} / 정답 : {expected} ({reason})");
        else
        {
            Debug.Log($"[NPC] : {result} - 플레이어 : {judgmentType} / 정답 : {expected} ({reason})");
        }

        npcDataPublisher.Publish(null);
    }
    
    private void HandleInquiry(CheckReport report)
    {
        if (currentNpc != null && currentNpc.npcDialogueInfo.rebuttableInquiries.Contains(report.inquiry))
            rebuttedInquiries.Add(report.inquiry);
    }

    private async UniTaskVoid SetupDialogueAsync(NPCData npcData)
    {
        int overdueDays = npcData.GetOverdueDays(day.DateField);
        bool isFineRequired = overdueDays > 0;
        bool isWillingToPayFine = npcData.IsWillingToPayFine();
        fineData.Init(overdueDays, isFineRequired && isWillingToPayFine);
        rebuttedInquiries.Clear();
        await npcData.CreateDialogue(isFineRequired,isWillingToPayFine);
        await npcData.CreateItems();
    }

    private void CollectExpectedJudgments(out string reason)
    {
        expectedJudgments.Clear();

        bool isValid = currentNpc.IsValid(day.DateField, fineData.IsFinePaid, rebuttedInquiries);
        expectedJudgments.Add(isValid ? JudgmentType.Approve : JudgmentType.Deny);
        reason = "매뉴얼 해당 없음 - 서류 검사 기준";

        if (!judgmentController.HasIllegalItem)
            return;

        expectedJudgments.Add(JudgmentType.Deny);
        reason = "불법 물품 압수 - 거부 허용";
    }

    private JudgmentType GetMostSevereJudgment()
    {
        JudgmentType mostSevere = JudgmentType.Approve;
        foreach (var judgment in expectedJudgments)
        {
            if (judgment > mostSevere)
                mostSevere = judgment;
        }

        return mostSevere;
    }
    
    public void Enter(NPCData npcData)
    {
        hasJudged = false;
        currentNpc = npcData;
        
        SetupDialogueAsync(npcData).Forget();
        npcDataPublisher.Publish(currentNpc);
        npcVisualizer.SetFace(currentNpc.CreateFace());
        idCardFace.Apply(currentNpc.CreateIDCardFace());
        if (screenWindowManager.IsAlreadyOpenWindow(WindowType.Monitor))
            screenWindowManager.Open<WindowMonitor>(WindowType.Monitor,WindowLayer.Bottom).ClickUpButton();
        npcVisualizer.Enter().OnComplete(() =>
        {
            if (npcData.npcDialogueInfo.dialogueData.TryGet(DescriptionKey.GREETING, out var introDescriptionData))
                dialoguePublisher.Publish(DialogueChannel.Npc, introDescriptionData);
        });
    }

    public UniTask Exit()
    {
        currentNpc = null;

        UniTaskCompletionSource source = new UniTaskCompletionSource();

        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);
        sequence.Append(npcVisualizer.Exit());
        sequence.AppendCallback(() => dialoguePublisher.Publish(DialogueChannel.Npc, null));
        sequence.OnKill(() => source.TrySetResult());

        return source.Task;
    }

    public bool HasJudgmentDialogue(JudgmentType judgment)
    {
        return currentNpc.npcDialogueInfo.dialogueData.TryGetJudgment(judgment, out _);
    }

    public bool HasJudgmentNode(JudgmentType judgment)
    {
        return currentNpc.npcDialogueInfo.dialogueData.TryGetJudgmentNode(judgment, out _);
    }

    public void ClearNpc()
    {
        npcVisualizer.Clear();
        dialoguePublisher.Publish(DialogueChannel.Npc, null);
        npcDataPublisher.Publish(null);
        currentNpc = null;
    }
}