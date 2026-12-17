#pragma warning disable
using Cysharp.Threading.Tasks;
using MessagePipe;
using VContainer;
using System;
using System.Text;
using UnityEngine;
using Utils;

public class DebugManager : Singleton<DebugManager>
{
    private int manualDataIndex = 0;
        
    [Inject] private Day day;
    [Inject] private MoneyData moneyData;
    [Inject] private UIManager uiManager;
    [Inject] private ToDayScoreCounter toDayScoreCounter;
    [Inject] private PhaseManager phaseManager;
    [Inject] private IPublisher<NoticeData> noticePublisher;
    [Inject] private MonitorWindowManager monitorWindowManager;
    [Inject] private EndingCheckerContainer endingCheckerContainer;
    [Inject] private InGameDialogueController inGameDialogueController;
    [Inject] private EventScheduler eventScheduler;
    [Inject] private NPCGroupTable npcTable;
    
    public bool isBuildDisable = true;
    public bool isIntroSkip;
    public bool isGuideSkip;
            
    protected override void Awake()
    {
        base.Awake();
#if !UNITY_EDITOR
        gameObject.SetActive(!isBuildDisable);        
#endif 
    }
    
    public void ChangeNextPhase()
    {
        int phaseCount = Enum.GetValues(typeof(GamePhaseState)).Length - 1;
        GamePhaseState nextPhase = (GamePhaseState)(((int)phaseManager.CurrentPhase + 1) % phaseCount);
            
        phaseManager.ChangePhase(nextPhase);
    }

    private void MarkPreviousDocumentsAnnounced(int displayDay)
    {
        for (int i = 0; i < displayDay - 1 && i < npcTable.npcTable.Length; i++)
        {
            if (npcTable[i].npcGroup == null)
                continue;

            foreach (NPCData npcData in npcTable[i].npcGroup)
            {
                if (npcData != null)
                    eventScheduler.MarkDocumentAnnounced(npcData);
            }
        }
    }

    public void GoToDay(int displayDay)
    {
        MarkPreviousDocumentsAnnounced(displayDay);
        day.SetDisplayDay(displayDay - 1);

        if (!phaseManager.IsPhaseActive(GamePhaseState.PostInspection))
            phaseManager.ChangePhase(GamePhaseState.PostInspection);

        phaseManager.ChangePhase(GamePhaseState.Briefing);
    }

    public void GoToEnding()
    {
        day.SetDisplayDay(Day.LAST_DAY);
        if (endingCheckerContainer.TryCheckEnding(out EndingChecker endingChecker))
            endingCheckerContainer.OpenEndingWindowAsync(endingChecker).Forget();
        print($"엔딩 결과 : {endingCheckerContainer.TryCheckEnding(out _)}");
    }
        
    public void PrintCurrentPenaltyScore()
    {
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.Append("판정이 올바른 NPC : ");
        stringBuilder.Append(toDayScoreCounter.CorrectCount.Count);
        stringBuilder.Append("명");
        stringBuilder.Append(": ");
        stringBuilder.Append(toDayScoreCounter.CorrectCount.BonusMoney);
        stringBuilder.AppendLine();
        
        stringBuilder.Append("판정이 틀린 NPC : ");
        stringBuilder.Append(toDayScoreCounter.MissCount.Count);
        stringBuilder.Append("명");
        stringBuilder.Append(": ");
        stringBuilder.Append(toDayScoreCounter.MissCount.BonusMoney);
        stringBuilder.AppendLine();
           
        ColorLog.Log(stringBuilder.ToString(), Color.white);
    }
}