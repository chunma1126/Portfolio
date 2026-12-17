using System.Collections.Generic;
using UnityEngine;

public class ItemPropChannel :  Channel
{
    private const float CELL_CENTER = 0.5f;

    private readonly List<Transform> SLOTS = new List<Transform>();

    private float cellSize;

    [SerializeField] private Camera channelCamera;
    [SerializeField] private Transform propRoot;
    [SerializeField] private float padding = 1.1f;

    private void Awake()
    {
        int slotCount = OutputTexture.height / OutputTexture.width;
        cellSize = channelCamera.orthographicSize * 2f / slotCount;

        for (int i = 0; i < slotCount; i++)
        {
            Transform slot = new GameObject(nameof(SLOTS)).transform;
            slot.SetParent(propRoot, false);
            slot.localPosition = Vector3.up * (channelCamera.orthographicSize - cellSize * (i + CELL_CENTER));
            SLOTS.Add(slot);
        }
    }

    private void Fit(Transform instance, Transform slot)
    {
        float cellRadius = cellSize * CELL_CENTER;
        instance.localScale *= cellRadius / (GetBounds(instance).extents.magnitude * padding);
        instance.position += slot.position - GetBounds(instance).center;
    }

    private Bounds GetBounds(Transform prop)
    {
        Renderer[] renderers = prop.GetComponentsInChildren<Renderer>();
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return bounds;
    }

    public Transform Spawn(GameObject prop, out Rect uvRect)
    {
        int index = SLOTS.FindIndex(slot => slot.childCount == 0);
        Transform slot = SLOTS[index];
        Fit(Instantiate(prop, slot, false).transform, slot);

        float uvHeight = 1f / SLOTS.Count;
        uvRect = new Rect(0, 1f - (index + 1) * uvHeight, 1f, uvHeight);
        return slot;
    }

    public void Release(Transform slot)
    {
        Transform instance = slot.GetChild(0);
        instance.SetParent(null);
        Destroy(instance.gameObject);
        slot.localRotation = Quaternion.identity;
    }
}
