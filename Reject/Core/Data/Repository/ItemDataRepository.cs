using System.Collections.Generic;
using UnityEngine;
using Utils;
using Data;

public class ItemDataRepository : IBuild
{
    private const string ITEM_SPRITE_PATH = "Item/Icon/";
    private const string ITEM_PROP_PATH = "Item/Prop/Prefabs/";
    private readonly Dictionary<int, ItemFieldSO> ITEMS = new Dictionary<int, ItemFieldSO>();

    private ItemFieldSO CreateItemField()
    {
        ItemFieldSO itemField = ScriptableObject.CreateInstance<ItemFieldSO>();
        itemField.hideFlags = HideFlags.DontSave;
        return itemField;
    }

    public void Build(DataboxFacade databox)
    {
        ITEMS.Clear();
        foreach (var idx in databox.GetAllIdxes(Table.ITEM_TABLE, Sheet.ITEM_DATA))
        {
            if (!int.TryParse(idx, out int id))
            {
                Debug.LogWarning($"[{nameof(ItemDataRepository)}] 행 번호가 숫자가 아님 [{idx}]");
                continue;
            }

            string itemNameKey = databox.GetDataString(Table.ITEM_TABLE, Sheet.ITEM_DATA, idx, Column.ITEM_NAME_KEY);
            string itemSpritePath = databox.GetDataString(Table.ITEM_TABLE, Sheet.ITEM_DATA, idx, Column.ITEM_SPRITE_NAME_PATH);
            itemSpritePath = $"{ITEM_SPRITE_PATH}{itemSpritePath}";
            string itemPropPath = databox.GetDataString(Table.ITEM_TABLE, Sheet.ITEM_DATA, idx, Column.ITEM_PROP_NAME_PATH);
            itemPropPath = $"{ITEM_PROP_PATH}{itemPropPath}";

            var newItemData = CreateItemField();
            newItemData.itemName = itemNameKey;
            newItemData.itemCategory = databox.GetDataEnum(Table.ITEM_TABLE, Sheet.ITEM_DATA, idx, Column.ITEM_CATEGORY, NPCItemCategory.None);
            newItemData.inspectionType = databox.GetDataEnum(Table.ITEM_TABLE, Sheet.ITEM_DATA, idx, Column.ITEM_TYPE, ItemInspectionType.All);
            newItemData.sprite = Resources.Load<Sprite>(itemSpritePath);
            newItemData.prop = Resources.Load<GameObject>(itemPropPath);
            newItemData.price = databox.GetDataInt(Table.ITEM_TABLE, Sheet.ITEM_DATA, idx, Column.ITEM_PRICE);
            newItemData.showOnBoard = databox.GetDataBool(Table.ITEM_TABLE, Sheet.ITEM_DATA, idx, Column.ITEM_SHOW_ON_BOARD);
            newItemData.isStoryItem = databox.GetDataBool(Table.ITEM_TABLE, Sheet.ITEM_DATA, idx, Column.ITEM_IS_STORY_ITEM);
            newItemData.itemId = id;
            newItemData.Init();

            ITEMS.Add(id, newItemData);
        }
        ColorLog.LogSuccess($"[{nameof(ItemDataRepository)}] [{ITEMS.Count}]개 로드");
    }

    public bool TryGetItemField(int id, out ItemFieldSO itemField)
    {
        return ITEMS.TryGetValue(id, out itemField);
    }

    public ItemFieldSO GetRandomItemField(ItemInspectionType inspectionType, HashSet<ItemFieldSO> excludes = null)
    {
        // ponytail: 매 호출 전체 순회. 아이템 수십 개 수준이라 캐시 불필요
        List<ItemFieldSO> candidates = new List<ItemFieldSO>();
        foreach (var item in ITEMS.Values)
        {
            if (excludes != null && excludes.Contains(item))
                continue;
            if (!item.isStoryItem && (item.inspectionType & inspectionType) != 0)
                candidates.Add(item);
        }

        if (candidates.Count == 0)
            return null;

        return candidates[Random.Range(0, candidates.Count)];
    }
}