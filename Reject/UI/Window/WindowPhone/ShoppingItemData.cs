using UnityEngine;

public struct ShoppingItemData
{
    public ItemFieldSO itemField;
    public int itemPrice;
    
    public string playerOrderDescriptionKey;
    public string npcReactDescriptionKey;
    
    public GameObject itemPrefab;
    public Vector3 spawnPosition;
    public Vector3 spawnRotation;
}