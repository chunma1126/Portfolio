using UnityEngine;
using System;

[Serializable]
public struct NPCGroup
{
    public NPCData[] npcGroup;

    public NPCData this[int index] => npcGroup[index];
}

[CreateAssetMenu(fileName = "NPCListData", menuName = MenuNameHelper.NPC + "/NPCListData")]
public class NPCGroupTable : ScriptableObject
{
    public NPCGroup[] npcTable;

    public NPCGroup this[int index] => npcTable[index];
}