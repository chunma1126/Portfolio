using UnityEngine;

[CreateAssetMenu(fileName = "NPCAppearance", menuName = MenuNameHelper.NPC + "/NPCAppearance")]
public class NPCAppearanceSO : ScriptableObject
{
    [SerializeField] private NPCPartGroupSO[] groups;

    public NPCPartGroupSO[] Groups => groups;
}
