using System.Collections.Generic;
using System;
using UnityEngine;
using Utils;

public class ItemInspectionList : Queue<ItemFieldSO>
{
    public ItemFieldSO[] Get(int count)
    {
        ItemFieldSO[] list = new ItemFieldSO[Math.Min(count, Count)];
        for (int i = 0; i < list.Length; i++)
        {
            list[i] = Dequeue();
        }
        return list;
    }
    
    public void Print()
    {
        var newQueue = new Queue<ItemFieldSO>(this);
        while (newQueue.Count > 0)
        {
            ColorLog.Log(newQueue.Dequeue().itemName);
        }
    }
}