using UnityEngine;

public abstract class ManualConditionSO : ScriptableObject
{
    public abstract bool IsRelevant(InspectionFieldSO field, NPCData npcData);
    public abstract bool IsSatisfied(NPCData npcData);
}
