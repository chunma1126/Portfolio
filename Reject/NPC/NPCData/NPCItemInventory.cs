using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public enum NPCItemPosition : byte
{
    FrontHead,
    RightShoulder,
    LeftShoulder,
    RightChestPocket,
    LeftChestPocket,
    RightWrist,
    LeftWrist,
    RightCalf,
    LeftCalf,
    BackHead,
    Spine,
    Anus,
    BackLeftPantsPocket,
    BackRightPantsPocket,
    LeftHeel,
    RightHeel
}

[Serializable]
public struct NpcBodyInspectionItemSlot
{
    public int createItemID;
    public NPCItemPosition position;
    [NonSerialized] public ItemFieldSO item;
}

[Serializable]
public struct NPCItemInventory
{
    private const int RANDOM_ITEM_ID = 0;

    [SerializeField] private List<NpcBodyInspectionItemSlot> npcBodyInspectionItemList;
    [SerializeField] private List<int> npcItemInspectionItemIdList;

    [NonSerialized] private List<NpcBodyInspectionItemSlot> runtimeBodyInspectionItemList;
    [NonSerialized] private List<ItemFieldSO> runtimeItemInspectionItemList;

    private static async UniTask<ItemFieldSO> ResolveItem(int itemId, ItemInspectionType inspectionType, HashSet<ItemFieldSO> ownedItems)
    {
        ItemFieldSO item = itemId == RANDOM_ITEM_ID
            ? await DataManager.GetRandomItemField(inspectionType, ownedItems)
            : await DataManager.GetItemField(itemId);

        if (item == null)
        {
            Debug.LogWarning($"[{nameof(NPCItemInventory)}] 아이템 ID [{itemId}] 없음");
            return null;
        }

        ownedItems.Add(item);
        return item;
    }

    private static async UniTask ReserveFixedItem(int itemId, HashSet<ItemFieldSO> ownedItems)
    {
        if (itemId == RANDOM_ITEM_ID)
            return;

        ItemFieldSO item = await DataManager.GetItemField(itemId);
        if (item != null)
            ownedItems.Add(item);
    }

    private static async UniTask FillItems(List<NpcBodyInspectionItemSlot> bodyItems, List<NpcBodyInspectionItemSlot> bodySources, List<ItemFieldSO> items, List<int> itemIds)
    {
        var ownedItems = new HashSet<ItemFieldSO>();
        foreach (NpcBodyInspectionItemSlot source in bodySources)
            await ReserveFixedItem(source.createItemID, ownedItems);
        foreach (int itemId in itemIds)
            await ReserveFixedItem(itemId, ownedItems);

        bodyItems.Clear();
        foreach (NpcBodyInspectionItemSlot source in bodySources)
        {
            NpcBodyInspectionItemSlot slot = source;
            slot.item = await ResolveItem(slot.createItemID, ItemInspectionType.BodyInspection, ownedItems);
            bodyItems.Add(slot);
        }

        items.Clear();
        foreach (int itemId in itemIds)
        {
            ItemFieldSO item = await ResolveItem(itemId, ItemInspectionType.ItemInspection, ownedItems);
            if (item != null)
                items.Add(item);
        }
    }

    public List<NpcBodyInspectionItemSlot> GetBodyInspectionItems()
    {
        runtimeBodyInspectionItemList ??= new List<NpcBodyInspectionItemSlot>();
        return runtimeBodyInspectionItemList;
    }

    public List<ItemFieldSO> GetItemInspectionItems()
    {
        runtimeItemInspectionItemList ??= new List<ItemFieldSO>();
        return runtimeItemInspectionItemList;
    }

    public void SetRandomItems(IReadOnlyList<NPCItemPosition> bodyPositions, int itemInspectionCount)
    {
        npcBodyInspectionItemList = new List<NpcBodyInspectionItemSlot>(bodyPositions.Count);
        foreach (NPCItemPosition position in bodyPositions)
            npcBodyInspectionItemList.Add(new NpcBodyInspectionItemSlot { position = position });

        npcItemInspectionItemIdList = new List<int>(new int[itemInspectionCount]);
    }

    public bool HasItem(NPCItemCategory itemType)
    {
        foreach (var slot in GetBodyInspectionItems())
        {
            if (slot.item != null && slot.item.Value == itemType)
                return true;
        }

        foreach (var item in GetItemInspectionItems())
        {
            if (item != null && item.Value == itemType)
                return true;
        }

        return false;
    }
    
    public UniTask CreateItems()
    {
        npcBodyInspectionItemList ??= new List<NpcBodyInspectionItemSlot>();
        npcItemInspectionItemIdList ??= new List<int>();
        return FillItems(GetBodyInspectionItems(), npcBodyInspectionItemList, GetItemInspectionItems(), npcItemInspectionItemIdList);
    }

    public void RemoveItem(ItemFieldSO item)
    {
        if (GetItemInspectionItems().Remove(item))
            return;

        List<NpcBodyInspectionItemSlot> bodyItems = GetBodyInspectionItems();
        for (int i = 0; i < bodyItems.Count; i++)
        {
            if (bodyItems[i].item == item)
            {
                bodyItems.RemoveAt(i);
                return;
            }
        }
    }
}