using System.Collections.Generic;
using UnityEngine;

public abstract class InspectionFieldSO : ScriptableObject, ICheckTarget
{
    [SerializeField] private InspectionCategory category;

    public InspectionCategory Category => category;

    public abstract string ValueString { get; }

    public abstract bool IsSameCategory(InspectionFieldSO other);
    public abstract bool IsSameValue(InspectionFieldSO other);

    public void SetCategory(InspectionCategory category)
    {
        this.category = category;
    }

    public virtual CheckResult CompareTo(ICheckTarget other, NPCData npcData, out CheckReport report)
    {
        report = default;

        var otherField = other as InspectionFieldSO;
        bool hasSameCategory = otherField != null && IsSameCategory(otherField);
        if (!hasSameCategory)
            return CheckResult.NoCorrect;

        if (IsSameValue(otherField))
            return CheckResult.SameCategory;

        report = CheckReport.FromCategory(category);
        return CheckResult.Correct;
    }
}

public abstract class InspectionFieldSO<T> : InspectionFieldSO
{
    [SerializeField] private T value;

    public T Value => value;

    public void SetValue(T value)
    {
        this.value = value;
    }
    
    public override string ValueString => value?.ToString() ?? string.Empty;

    public override bool IsSameCategory(InspectionFieldSO other)
        => other != null && other.Category == Category;

    public override bool IsSameValue(InspectionFieldSO other)
        => other is InspectionFieldSO<T> typed
           && EqualityComparer<T>.Default.Equals(typed.value, value);
}
