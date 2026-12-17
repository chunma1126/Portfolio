using System.Collections.Generic;
using UnityEngine;

public static class NPCAppearanceRandomizer
{
    private const int MAX_TRY_COUNT = 10;

    private static NPCFace TrySelect(NPCAppearanceSO appearance, System.Random random, bool canLogError)
    {
        NPCFace face = new NPCFace();
        HashSet<NPCPartSO> excluded = new HashSet<NPCPartSO>();
        HashSet<NPCPartSO> required = new HashSet<NPCPartSO>();

        foreach (NPCPartGroupSO group in appearance.Groups)
        {
            bool isGroupEmpty = group == null || group.Parts.Length == 0;
            if (isGroupEmpty)
                continue;

            List<NPCPartSO> candidates = new List<NPCPartSO>();
            foreach (NPCPartSO part in group.Parts)
            {
                bool isUsable = part != null && !excluded.Contains(part);
                if (isUsable)
                    candidates.Add(part);
            }

            List<NPCPartSO> requiredCandidates = candidates.FindAll(required.Contains);
            if (requiredCandidates.Count > 0)
            {
                candidates = requiredCandidates;
            }
            else if (random.NextDouble() < group.NoneChance)
            {
                continue;
            }

            if (candidates.Count == 0)
            {
                if (canLogError)
                    Debug.LogError($"[NPCAppearance] {group.PartType} : 제외 조건 때문에 선택 가능한 파츠가 없습니다.");

                return null;
            }

            NPCPartSO picked = candidates[random.Next(candidates.Count)];
            face.SetPart(group.PartType, picked);

            foreach (NPCPartSO part in picked.ExcludedParts)
            {
                excluded.Add(part);
            }

            foreach (NPCPartSO part in picked.RequiredParts)
            {
                required.Add(part);
            }
        }

        return face;
    }

    private static bool IsValid(NPCFace face)
    {
        if (face == null)
            return false;

        foreach (NPCPartSO part in face.Parts)
        {
            if (part == null)
                continue;

            foreach (NPCPartSO excluded in part.ExcludedParts)
            {
                if (face.Contains(excluded))
                    return false;
            }

            if (part.RequiredParts.Length == 0)
                continue;

            bool hasRequired = false;
            foreach (NPCPartSO required in part.RequiredParts)
            {
                if (face.Contains(required))
                    hasRequired = true;
            }

            if (!hasRequired)
                return false;
        }

        return true;
    }

    public static NPCFace Randomize(NPCAppearanceSO appearance, int seed)
    {
        if (appearance == null)
        {
            Debug.LogError("[NPCAppearance] appearance가 비어있습니다.");
            return null;
        }

        NPCFace face = null;

        // 뒤쪽 그룹이 앞쪽 그룹을 요구하는 역방향 조건은 한 번에 못 맞추므로 시드를 옮겨가며 재시도한다
        for (int i = 0; i < MAX_TRY_COUNT; i++)
        {
            bool isLastTry = i == MAX_TRY_COUNT - 1;
            face = TrySelect(appearance, new System.Random(seed + i), isLastTry);

            if (IsValid(face))
                return face;
        }

        Debug.LogError($"[NPCAppearance] {appearance.name} : 조건을 모두 만족하는 조합을 찾지 못했습니다. (seed : {seed})");
        return face;
    }
}
