using System;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Transactions;
using UnityEngine;

[CreateAssetMenu(fileName = "DateFieldSO", menuName = MenuNameHelper.INSPECTION_DATA + "/DateField")]
public class DateFieldSO : InspectionFieldSO<int>
{
    public DateTime DateValue => DateTimeController.ToDateTime(Value);

    public bool isToday;

    public override string ValueString => $"{Value / 10000:D4}.{Value / 100 % 100:D2}.{Value % 100:D2}";
    
    protected virtual CheckReport CreateTodayViolationReport()
    {
        return CheckReport.FromCategory(Category);
    }
        
    public override CheckResult CompareTo(ICheckTarget other, NPCData npcData, out CheckReport report)
    {
        if (other is DateFieldSO otherDate && isToday != otherDate.isToday)
        {
            DateFieldSO target = isToday ? otherDate : this;
            DateFieldSO today = isToday ? this : otherDate;

            bool isViolated = target.Category switch
            {
                InspectionCategory.BirthDate => target.Value >= today.Value,
                InspectionCategory.ExpiryDate => target.Value < today.Value,
                InspectionCategory.BoardingDate => target.Value != today.Value,
                InspectionCategory.IssueDate => target.Value > today.Value,
                InspectionCategory.DispatchDate => target.Value != today.Value,
                _ => false
            };

            report = default;
            if (!isViolated)
                return CheckResult.SameCategory;

            report = target.CreateTodayViolationReport();
            return CheckResult.Correct;
        }

        return base.CompareTo(other, npcData, out report);
    }
    
    public void Add(int amount)
    {
        var date = new DateTime(Value / 10000, Value / 100 % 100, Value % 100);
        date = date.AddDays(amount);
        
        int newDay = date.Year * 10000 + date.Month * 100 + date.Day;
        SetValue(newDay);
    }
}