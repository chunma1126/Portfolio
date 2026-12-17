using UnityEngine;

public class RealGenderFieldSO : GenderFieldSO
{
    public static RealGenderFieldSO Create()
    {
        RealGenderFieldSO field = CreateInstance<RealGenderFieldSO>();
        field.hideFlags = HideFlags.DontSave;
        return field;
    }

    public void Apply(GenderFieldSO source)
    {
        SetCategory(source.Category);
        SetValue(source.Value);
    }

    public override CheckResult CompareTo(ICheckTarget other, NPCData npcData, out CheckReport report)
    {
        if (other is RealGenderFieldSO)
        {
            report = default;
            return CheckResult.NoCorrect;
        }

        return base.CompareTo(other, npcData, out report);
    }
}
