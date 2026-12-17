using System.Collections.Generic;
using UnityEngine;
using Utils;
using Data;

public class ShoppingDataRepository : IBuild
{
    private const string SHOPPING_PREFAB_PATH = "Shopping/Prefab/";
    
    private Dictionary<int, ShoppingItemData> itemList;
    
    public async void Build(DataboxFacade databox)
    {
        itemList = new Dictionary<int, ShoppingItemData>(20);
        foreach (var idx in databox.GetAllIdxes(Table.SHOPPING_TABLE, Sheet.SHOPPING_DATA))
        {
            int itemId = databox.GetDataInt(Table.SHOPPING_TABLE, Sheet.SHOPPING_DATA, idx, Column.SHOPPING_ITEM_ID);
            int itemPrice= databox.GetDataInt(Table.SHOPPING_TABLE, Sheet.SHOPPING_DATA, idx, Column.SHOPPING_ITEM_PRICE,0);
            
            string playerOrderKey = databox.GetDataString(Table.SHOPPING_TABLE, Sheet.SHOPPING_DATA, idx, Column.SHOPPING_PLAYER_ORDER_DESCRIPTION_KEY);
            string npcReact = databox.GetDataString(Table.SHOPPING_TABLE, Sheet.SHOPPING_DATA, idx, Column.SHOPPING_NPC_REACT_DESCRIPTION_KEY);
            
            string itemPrefabPath = databox.GetDataString(Table.SHOPPING_TABLE, Sheet.SHOPPING_DATA, idx, Column.SHOPPING_ITEM_PREFAB_PATH);
            Vector3 itemSpawnPosition = databox.GetDataVector3(Table.SHOPPING_TABLE, Sheet.SHOPPING_DATA, idx, Column.SHOPPING_ITEM_SPAWN_POSITION);
            Vector3 itemSpawnRotation = databox.GetDataVector3(Table.SHOPPING_TABLE, Sheet.SHOPPING_DATA, idx, Column.SHOPPING_ITEM_SPAWN_ROTATION);
            
            ShoppingItemData newItemData = new ShoppingItemData();
            newItemData.itemField = await DataManager.GetItemField(itemId);
            newItemData.itemPrice = itemPrice;
            newItemData.playerOrderDescriptionKey = playerOrderKey;
            newItemData.npcReactDescriptionKey = npcReact;
            
            newItemData.itemPrefab = Resources.Load<GameObject>($"{SHOPPING_PREFAB_PATH}{itemPrefabPath}");
            newItemData.spawnPosition = itemSpawnPosition;
            newItemData.spawnRotation = itemSpawnRotation;
            
            itemList.Add(itemId,newItemData);
        }
        
        ColorLog.LogSuccess($"[{nameof(ShoppingDataRepository)}] [{itemList.Count}]개 로드");
    }
    
    public bool TryGetShoppingItemData(int itemIdKey, out ShoppingItemData data)
    {
        return itemList.TryGetValue(itemIdKey, out data);
    }
    
    public Dictionary<int, ShoppingItemData> GetAllShoppingData()
    {
        return itemList;
    }
}