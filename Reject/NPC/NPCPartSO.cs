using UnityEngine;

[CreateAssetMenu(fileName = "NPCPart", menuName = MenuNameHelper.NPC + "/NPCPart")]
public class NPCPartSO : ScriptableObject
{
    [SerializeField] private Sprite[] sprites;
    [Space]
    [SerializeField] private NPCPartSO[] requiredParts;
    [SerializeField] private NPCPartSO[] excludedParts;

    public Sprite[] Sprites => sprites;
    public NPCPartSO[] RequiredParts => requiredParts;
    public NPCPartSO[] ExcludedParts => excludedParts;
}
