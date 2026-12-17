using UnityEngine;
using Utils;

public class NPCSprite : MonoBehaviour
{
    private NPCFace currentFace;

    [SerializeField] private NPCAppearanceSO previewAppearance;
    [Space]
    [SerializeField] private SerializableDictionary<NPCPartType, SpriteRenderer> renderers;

    public NPCFace CurrentFace => currentFace;

    public void Apply(NPCFace face)
    {
        currentFace = face;

        foreach (SpriteRenderer renderer in renderers.Values)
        {
            if (renderer != null)
                renderer.enabled = false;
        }

        if (face == null)
            return;

        for (int i = 0; i < face.Parts.Count; i++)
        {
            NPCPartSO part = face.Parts[i];
            SpriteRenderer renderer = renderers[(NPCPartType)i];

            bool canApply = part != null && renderer != null && part.Sprites.Length > 0;
            if (!canApply)
                continue;

            renderer.sprite = part.Sprites[0];
            renderer.enabled = true;
        }
    }

    public void ChangeSprite(NPCPartType partType, Sprite sprite)
    {
        renderers[partType].sprite = sprite;
    }

    public void SetColor(Color color)
    {
        foreach (SpriteRenderer renderer in renderers.Values)
        {
            if (renderer != null)
                renderer.color = color;
        }
    }

    public void SetActive(NPCPartType partType, bool active)
    {
        renderers[partType].enabled = active;
    }
}