using System;
using System.Collections.Generic;

public class TodayShoppingList : IDisposable
{
    private readonly List<ShoppingItemData> ITEM_LIST = new List<ShoppingItemData>(10);

    private int arrivalCount;
    private Day day;
    private PlayerInventory playerInventory;

    public IReadOnlyList<ShoppingItemData> ItemList => ITEM_LIST;
    public int ArrivalCount => arrivalCount;
    public bool HasOrdered => ITEM_LIST.Count > 0;

    public TodayShoppingList(Day day, PlayerInventory playerInventory)
    {
        this.day = day;
        this.playerInventory = playerInventory;
        day.OnExitDay += Clear;
    }
    
    public int GetTotalPrice()
    {
        int total = 0;
        foreach (var item in ITEM_LIST)
            total += item.itemPrice;

        return total;
    }
    
    public void Add(ShoppingItemData item)
    {
        ITEM_LIST.Add(item);
    }

    public void Clear()
    {
        arrivalCount = ITEM_LIST.Count;
        foreach (var item in ITEM_LIST)
            playerInventory.AddItem(item.itemField);

        ITEM_LIST.Clear();
    }
    
    public void Dispose()
    {
        day.OnExitDay -= Clear;
    }
}