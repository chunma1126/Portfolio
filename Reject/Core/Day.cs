using System;

public class Day
{
    private readonly DateFieldSO dateField;
    private readonly int startDate;

    private int currentDay = -1;
    
    public const int LAST_DAY = 25;
    public int CurrentDay => currentDay;
    public int DisplayDay => currentDay + 1;
    public bool IsLastDay => currentDay >= (LAST_DAY - 1);
    //public bool IsLastDay => true;
    public DateFieldSO DateField => dateField;
    
    public event Action OnEnterDay;
    public event Action OnExitDay;
    
    public Day(DateFieldSO field)
    {
        currentDay = -1;
        dateField = UnityEngine.Object.Instantiate(field);
        startDate = field.Value;
    }
    
    public void GoToNextDay()
    {
        OnExitDay?.Invoke();
        currentDay += 1;
        ApplyDate();
        OnEnterDay?.Invoke();
    }

    public void SetDisplayDay(int displayDay)
    {
        currentDay = displayDay - 1;
        ApplyDate();
    }

    private void ApplyDate()
    {
        dateField.SetValue(startDate);
        dateField.Add(currentDay);
    }
}