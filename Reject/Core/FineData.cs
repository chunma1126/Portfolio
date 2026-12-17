using System;
using UnityEngine;

public class FineData : IDisposable
{
    private const int FINE_PER_DAY = 5;
    private const int INCOME_DIVISOR = 2;

    private Day day;
    private bool isWillingToPay;
    private bool isFinePaid;
    private int fineAmount;
    private int todayFineTotal;

    public bool IsWillingToPay => isWillingToPay;
    public bool IsFinePaid => isFinePaid;
    public int FineAmount => fineAmount;
    public int TodayFineTotal => todayFineTotal;

    public FineData(Day day)
    {
        this.day = day;
        day.OnExitDay += Clear;
    }
    
    public void Init(int overdueDays, bool isWillingToPay)
    {
        isFinePaid = false;
        fineAmount = Mathf.Max(0, overdueDays) * FINE_PER_DAY;
        this.isWillingToPay = isWillingToPay;
    }

    public void PayFine()
    {
        if (isFinePaid)
            return;

        isFinePaid = true;
        todayFineTotal += fineAmount / INCOME_DIVISOR;
    }

    public void Clear()
    {
        todayFineTotal = 0;
        Init(0, false);
    }

    public void Dispose()
    {
        day.OnExitDay -= Clear;
    }
}