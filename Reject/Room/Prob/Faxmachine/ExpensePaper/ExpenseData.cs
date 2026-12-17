using UnityEngine.Events;
using System;

[Serializable]
public class ExpenseData : IComparable<ExpenseData>
{
    public bool isOn;
    public string name;
    public ExpenseTextType type;
    public int value;
    public int count;

    public UnityAction<bool> selectMinusCallback;
        
    public ExpenseData(ExpenseTextType type ,int value, string name, UnityAction<bool> selectMinusCallback = null)
    {
        isOn = true;
        
        this.type = type;
        this.value = value;
        this.name = name;
        this.selectMinusCallback = selectMinusCallback;
    }
    
    public int CompareTo(ExpenseData other)
    {
        return other.type.CompareTo(type);
    }

    public void HandleChangeActive(bool on)
    {
        isOn = on;
    }
    
    public int GetExpense()
    {
        int isActive = isOn ? 1 : 0;
        int sign = type == ExpenseTextType.Minus || type == ExpenseTextType.SelectMinus ? -1 : 1;
        return value * isActive * sign;
    }
}