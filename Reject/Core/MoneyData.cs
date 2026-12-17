using System;
using UnityEngine;

public class MoneyData : IDisposable
{
    private const int DEFAULT_MONEY = 0;
    private const int DEFAULT_DEBT = 9000;
    private const float INTEREST_RATE = 0.01f;
    public const int BASE_PAY = 100;
    
    private Day day;
    private Counter noMoneyCounter;
    
    private int repayDebtAmount = 0;
    private int debt = DEFAULT_DEBT;

    private int money = 0;
    
    public int Money
    {
        get => money;
        set
        {
            int previousMoney = money;
            money = value;
            if (money < 0)
            {
                money = 0;
                noMoneyCounter.Increase();
                OnInterestMissed?.Invoke(noMoneyCounter.Count);
            }
            OnChanged?.Invoke();

            if (money < previousMoney)
                OnDecreased?.Invoke(previousMoney - money);
        }
    }
    public bool HasDebt => debt > 0;
    public int RepayDebtAmount => repayDebtAmount;
    public int NetWorth => money - (debt - repayDebtAmount);
    public Counter NoMoneyCounter => noMoneyCounter;

    public event Action<int> OnInterestMissed;
    public event Action OnDebtCleared;
    public event Action OnChanged;
    public event Action<int> OnDecreased;

    public MoneyData(Day day)
    {
        money = DEFAULT_MONEY;
        this.day = day;
        noMoneyCounter = new Counter();
        day.OnEnterDay += TryRepayDebt;
    }
    
    public int GetInterest()
    {
        if (day.CurrentDay <= 0)
            return 0;
        
        return Mathf.RoundToInt(debt * INTEREST_RATE);
    }
    
    public int GetDebt()
    {
        return debt;
    }
    
    public void SetRepayDebt(int amount)
    {
        repayDebtAmount = amount;
    }

    public void TryRepayDebt()
    {
        bool wasInDebt = HasDebt;
        debt = Mathf.Max(0, debt - repayDebtAmount);
        repayDebtAmount = 0;
        OnChanged?.Invoke();

        if (wasInDebt && !HasDebt)
            OnDebtCleared?.Invoke();
    }

    public void Settle(int remain)
    {
        if (remain < 0)
            debt += -remain;

        Money = remain;
    }

    public void Dispose()
    {
        day.OnEnterDay -= TryRepayDebt;
    }
}