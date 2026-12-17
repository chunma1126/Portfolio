using System;
using System.Collections.Generic;
using MessagePipe;
using VContainer;

public class ToDayScoreCounter : IDisposable
{
    public const int MAX_TRUST_SCORE = 250;

    private readonly IReadOnlyDictionary<(JudgmentType player, JudgmentType answer), int> BONUS_MONEY_DICTIONARY;
    private readonly IReadOnlyDictionary<(JudgmentType player, JudgmentType answer), int> TRUST_DICTIONARY;
    private readonly HashSet<string> FOUND_INQUIRY_SET;
    private readonly Dictionary<JudgmentType, Counter> CORRECT_JUDGMENT_COUNTS;
    private readonly Dictionary<JudgmentType, Counter> MISS_JUDGMENT_COUNTS;

    private ScoreCounter correctCount;
    private ScoreCounter missCount;
    private Counter documentMismatchCount;
    private Counter itemImpoundCount;
    private Counter bodyImpoundCount;
    private Counter wrongImpoundCount;
    private int unfairDetainPenalty;
    private int illegalImpoundPenalty;
    private Day day;

    [Inject] private MoneyData moneyData;
    [Inject] private IPublisher<TrustEvent> trustPublisher;

    public ScoreCounter CorrectCount => correctCount;
    public ScoreCounter MissCount => missCount;
    public Counter DocumentMismatchCount => documentMismatchCount;
    public Counter ItemImpoundCount => itemImpoundCount;
    public Counter BodyImpoundCount => bodyImpoundCount;
    public Counter WrongImpoundCount => wrongImpoundCount;
    public int UnfairDetainPenalty => unfairDetainPenalty;
    public int IllegalImpoundPenalty => illegalImpoundPenalty;

    public int TrustScore => correctCount.TrustScore + missCount.TrustScore;
    
    public ToDayScoreCounter(ISubscriber<CheckResult,CheckReport> checkSubscriber, Day day)
    {
        this.day = day;
        #region MakeTable
        BONUS_MONEY_DICTIONARY = new Dictionary<(JudgmentType player, JudgmentType answer), int>
        {
            { (JudgmentType.Approve, JudgmentType.Approve), 20 },
            { (JudgmentType.Deny, JudgmentType.Approve), -20 },
            { (JudgmentType.Kill, JudgmentType.Approve), -50 },
            
            { (JudgmentType.Approve, JudgmentType.Deny), -10 },
            { (JudgmentType.Deny, JudgmentType.Deny), 20 },
            { (JudgmentType.Kill, JudgmentType.Deny), 0 },
            
            { (JudgmentType.Approve, JudgmentType.Kill), -30 },
            { (JudgmentType.Deny, JudgmentType.Kill),-10 },
            { (JudgmentType.Kill, JudgmentType.Kill), 30 },
        };
        
        TRUST_DICTIONARY = new Dictionary<(JudgmentType player, JudgmentType answer), int>
        {
            { (JudgmentType.Approve, JudgmentType.Approve), 1 },
            { (JudgmentType.Deny, JudgmentType.Approve), -20 },
            { (JudgmentType.Kill, JudgmentType.Approve), -50 },
            
            { (JudgmentType.Approve, JudgmentType.Deny), -10 },
            { (JudgmentType.Deny, JudgmentType.Deny), 1 },
            { (JudgmentType.Kill, JudgmentType.Deny), 0 },
            
            { (JudgmentType.Approve, JudgmentType.Kill), -100 },
            { (JudgmentType.Deny, JudgmentType.Kill), -100 },
            { (JudgmentType.Kill, JudgmentType.Kill), 1 },
        };
        #endregion
        
        FOUND_INQUIRY_SET = new HashSet<string>();
        correctCount = new ScoreCounter(150,MAX_TRUST_SCORE);
        missCount = new ScoreCounter(0);
        documentMismatchCount = new Counter();
        itemImpoundCount = new Counter();
        bodyImpoundCount = new Counter();
        wrongImpoundCount = new Counter();

        CORRECT_JUDGMENT_COUNTS = new Dictionary<JudgmentType, Counter>();
        MISS_JUDGMENT_COUNTS = new Dictionary<JudgmentType, Counter>();
        foreach (JudgmentType type in Enum.GetValues(typeof(JudgmentType)))
        {
            CORRECT_JUDGMENT_COUNTS[type] = new Counter();
            MISS_JUDGMENT_COUNTS[type] = new Counter();
        }

        correctCount.OnChangeValue += (amount, type) =>
        {
            trustPublisher.Publish(new TrustEvent(true,amount,type));
        };

        missCount.OnChangeValue += (amount, type) =>
        {
            trustPublisher.Publish(new TrustEvent(false,amount,type));
        };
        
        checkSubscriber.Subscribe(CheckResult.Correct, (x) =>
        {
            if (FOUND_INQUIRY_SET.Add(x.inquiry))
            {
                correctCount.AddTrustScore(1, TrustLogType.FoundMismatch);
                documentMismatchCount.Increase();
            }
        });
        
        day.OnExitDay += Clear;
    }
            
    private int GetBonusMoney(JudgmentType playerJudgment, JudgmentType answerJudgment)
    {
        return BONUS_MONEY_DICTIONARY[(playerJudgment, answerJudgment)];
    }
    
    private int GetTrust(JudgmentType playerJudgment, JudgmentType answerJudgment)
    {
        return TRUST_DICTIONARY[(playerJudgment, answerJudgment)];
    }
        
    public void CheckNPCType(JudgmentType playerJudgment, JudgmentType answerJudgment)
    {
        bool isCorrect = playerJudgment == answerJudgment;
        if (isCorrect)
        {
            int reward = GetBonusMoney(playerJudgment, answerJudgment);
            correctCount.Increase();
            correctCount.AddBonusMoney(reward);
            moneyData.Money += reward;
            correctCount.AddTrustScore(GetTrust(playerJudgment, answerJudgment), TrustLogType.CorrectJudgment);
            CORRECT_JUDGMENT_COUNTS[playerJudgment].Increase();
        }
        else
        {
            missCount.Increase();
            missCount.AddBonusMoney(GetBonusMoney(playerJudgment, answerJudgment));
            missCount.AddTrustScore(GetTrust(playerJudgment, answerJudgment), TrustLogType.WrongJudgment);
            MISS_JUDGMENT_COUNTS[playerJudgment].Increase();

            if (playerJudgment == JudgmentType.Kill)
                unfairDetainPenalty += GetBonusMoney(playerJudgment, answerJudgment);
        }

        FOUND_INQUIRY_SET.Clear();
    }

    public Counter GetJudgmentCount(JudgmentType type, bool isCorrect)
    {
        var judgmentCounts = isCorrect ? CORRECT_JUDGMENT_COUNTS : MISS_JUDGMENT_COUNTS;
        return judgmentCounts[type];
    }

    public void AddWrongImpound()
    {
        const int wrongImpoundPenalty = -20;

        missCount.AddTrustScore(wrongImpoundPenalty, TrustLogType.WrongImpound);
        missCount.AddBonusMoney(wrongImpoundPenalty);
        wrongImpoundCount.Increase();
        illegalImpoundPenalty += wrongImpoundPenalty;
    }

    public void Clear()
    {
        FOUND_INQUIRY_SET.Clear();
        correctCount.Clear();
        missCount.Clear();
        documentMismatchCount.Clear();
        itemImpoundCount.Clear();
        bodyImpoundCount.Clear();
        wrongImpoundCount.Clear();
        unfairDetainPenalty = 0;
        illegalImpoundPenalty = 0;

        foreach (var counter in CORRECT_JUDGMENT_COUNTS.Values)
            counter.Clear();

        foreach (var counter in MISS_JUDGMENT_COUNTS.Values)
            counter.Clear();
    }
    
    public void Dispose()
    {
        day.OnExitDay -= Clear;
        correctCount?.Dispose();
        missCount?.Dispose();
    }
}