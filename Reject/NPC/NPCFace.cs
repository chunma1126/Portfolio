using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class NPCFace
{
    [SerializeField] private NPCPartSO[] parts;

    public IReadOnlyList<NPCPartSO> Parts => parts;

    public NPCFace()
    {
        parts = new NPCPartSO[Enum.GetValues(typeof(NPCPartType)).Length];
    }

    public void SetPart(NPCPartType partType, NPCPartSO part)
    {
        parts[(int)partType] = part;
    }

    public bool Contains(NPCPartSO part)
    {
        foreach (NPCPartSO current in parts)
        {
            if (current == part)
                return true;
        }

        return false;
    }
}
