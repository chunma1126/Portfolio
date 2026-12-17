using UnityEngine;

public enum NPCPartType
{
    Neck,
    Clothes,
    Head,
    Eye,
    Pupil,
    Nose,
    Mouth,
    Hair,
    Extra1,
    Extra2,
    Extra3,
    Extra4,
}

[CreateAssetMenu(fileName = "NPCPartGroup", menuName = MenuNameHelper.NPC + "/NPCPartGroup")]
public class NPCPartGroupSO : ScriptableObject
{
    [SerializeField] private NPCPartType partType;
    [SerializeField] private NPCPartSO[] parts;
    [SerializeField] [Range(0f, 1f)] private float noneChance;

    public NPCPartType PartType => partType;
    public NPCPartSO[] Parts => parts;
    public float NoneChance => noneChance;
}
