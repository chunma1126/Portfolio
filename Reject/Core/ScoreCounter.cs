using UnityEngine;
using System;
using Utils;

public class ScoreCounter : Counter,IDisposable
{
    private readonly int MAX_TRUST_SCORE;
    
    private int bonusMoney;
    private int trustScore;
    public int BonusMoney => bonusMoney;
    public int TrustScore => trustScore;
    
    public event Action<int, TrustLogType> OnChangeValue;
    
    public ScoreCounter(int initTrustScore,int maxTrustScore = int.MaxValue)
    {
        trustScore = initTrustScore;
        MAX_TRUST_SCORE = maxTrustScore;
    }
    
    public void AddBonusMoney(int bonusAmount)
    {
        bonusMoney += bonusAmount;
    }
    
    public void AddTrustScore(int trustAmount, TrustLogType type)
    {
        trustScore += trustAmount;
        trustScore = Mathf.Min(trustScore, MAX_TRUST_SCORE);

        OnChangeValue?.Invoke(trustAmount, type);
        
        if(trustScore >= MAX_TRUST_SCORE)
            ColorLog.Log($"신뢰도가 가 최댓값에 도달 했습니다! :{trustScore}");
    }
    
    public override void Clear()
    {
        bonusMoney = 0;
        base.Clear();
    }
    
    /*public void ForceClear()
    {
        trustScore = 0;
        Clear();
    }*/
    public void Dispose()
    {
        OnChangeValue = null;
    }
}