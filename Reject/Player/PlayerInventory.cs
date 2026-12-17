using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Cysharp.Text;
using UnityEngine;
using MessagePipe;
using System;
using Utils;

public class PlayerInventory : IDisposable
{
    private const int CANNED_FOOD_ID = 1;
    private const int INITIAL_CANNED_FOOD_COUNT = 4;

    private List<ItemFieldSO> soldItems;
    private Dictionary<ItemFieldSO, int> itemList;
    private Dictionary<ItemFieldSO, int> bucketItemList;
    private ItemFieldSO cannedFood;
    private int cannedFoodCount;

    private NPCData currentNPCData;
    private IDisposable disposable;
    private Day day;

    public PlayerInventory(ISubscriber<NPCData> npcDataSubscriber,ISubscriber<JudgmentType> judgmentSubscriber, Day day)
    {
        this.day = day;
        bucketItemList = new Dictionary<ItemFieldSO, int>(10);
        itemList = new Dictionary<ItemFieldSO, int>(10);
        soldItems = new List<ItemFieldSO>(10);
        cannedFoodCount = INITIAL_CANNED_FOOD_COUNT;

        var bag  = DisposableBag.CreateBuilder();
        npcDataSubscriber.Subscribe(HandleNPCData).AddTo(bag);
        judgmentSubscriber.Subscribe(HandleJudgment).AddTo(bag);
        disposable = bag.Build();

        day.OnExitDay += RemoveSoldItems;
        LoadCannedFoodAsync().Forget();
    }

    private async UniTaskVoid LoadCannedFoodAsync()
    {
        cannedFood = await DataManager.GetItemField(CANNED_FOOD_ID);
    }
    
    private void HandleJudgment(JudgmentType judgmentType)
    {
        if (judgmentType != JudgmentType.Kill)
            return;

        foreach (var item in currentNPCData.npcItemInventory.GetItemInspectionItems())
        {
            AddBucket(item);
        }

        foreach (var slot in currentNPCData.npcItemInventory.GetBodyInspectionItems())
        {
            AddBucket(slot.item);
        }
        
        currentNPCData = null;
    }
    
    private void HandleNPCData(NPCData npcData)
    {
        if (npcData == null)
            return;

        currentNPCData = npcData;
    }
    
    private void AddBucket(ItemFieldSO itemFieldSo)
    {
        AddCount(bucketItemList, itemFieldSo, 1);
    }
    
    private void AddCount(Dictionary<ItemFieldSO, int> dic, ItemFieldSO item, int count)
    {
        dic.TryGetValue(item, out int current);
        dic[item] = current + count;
    }
    
    private void AddItem(ItemFieldSO item, int count)
    {
        if (item.itemCategory == NPCItemCategory.Food)
            cannedFoodCount += count;
        else
            AddCount(itemList, item, count);
    }

    public List<ExpenseData> GetExpenseItemList()
    {
        List<ExpenseData> expenseDataList = new List<ExpenseData>();
        foreach (var (currentItem, count) in bucketItemList)
        {
            if(currentItem.isStoryItem)
                continue;
        
            var item = currentItem;
            var data = new ExpenseData(ExpenseTextType.SelectPlus, currentItem.price * count, currentItem.LocalizedName);
            data.count = count;
            data.isOn = false;
            data.selectMinusCallback = isOn =>
            {
                if (isOn)
                    soldItems.Add(item);
                else
                    soldItems.Remove(item);
            };
            expenseDataList.Add(data);
        }
        
        return expenseDataList;
    }

    public int GetSoldItemCount()
    {
        int count = 0;
        foreach (var item in soldItems)
            count += bucketItemList[item];

        return count;
    }

    public int GetStoryItemCount()
    {
        int count = 0;
        foreach (var (item, itemCount) in bucketItemList)
        {
            if (item.isStoryItem)
                count += itemCount;
        }

        return count;
    }

    public int GetStorageItemCount()
    {
        int count = 0;
        foreach (var (item, itemCount) in bucketItemList)
        {
            bool isStored = !item.isStoryItem && !soldItems.Contains(item);
            if (isStored)
                count += itemCount;
        }

        return count;
    }

    public void RemoveSoldItems()
    {
        foreach (var sold in soldItems)
            bucketItemList.Remove(sold);

        foreach (var (item, count) in bucketItemList)
        {
            bool isStoryFood = item.isStoryItem && item.itemCategory == NPCItemCategory.Food;
            if (isStoryFood)
                AddCount(itemList, item, count);
            else
                AddItem(item, count);
        }

        bucketItemList.Clear();
        soldItems.Clear();
    }

    public void AddItem(ItemFieldSO item)
    {
        AddItem(item, 1);
    }

    public bool TryUseFood()
    {
        if (cannedFoodCount <= 0)
            return false;

        cannedFoodCount--;
        return true;
    }

    public bool IsEmpty()
    {
        return itemList.Count <= 0 && bucketItemList.Count <= 0 && cannedFoodCount <= 0;
    }

    public List<(ItemFieldSO item, int count)> GetAllItemList()
    {
        Dictionary<ItemFieldSO, int> allItemDictionary = new Dictionary<ItemFieldSO, int>(itemList);

        foreach (var (item, count) in bucketItemList)
            AddCount(allItemDictionary, item, count);

        if (cannedFoodCount > 0)
            AddCount(allItemDictionary, cannedFood, cannedFoodCount);

        List<(ItemFieldSO item, int count)> allItemList = new List<(ItemFieldSO item, int count)>(allItemDictionary.Count);
        foreach (var (item, count) in allItemDictionary)
            allItemList.Add((item, count));

        return allItemList;
    }

    public void Print()
    {
        Utf8ValueStringBuilder stringBuilder = ZString.CreateUtf8StringBuilder();
        stringBuilder.Append("플레이어 인벤토리 정보");
        stringBuilder.AppendLine();
        
        stringBuilder.Append("현자 버킷 아이템 갯수 : ");
        stringBuilder.Append(bucketItemList.Count);
        stringBuilder.AppendLine();

        stringBuilder.Append("현자 인벤토리 아이템 갯수 : ");
        stringBuilder.Append(itemList.Count);
        stringBuilder.AppendLine();
        ColorLog.Log(stringBuilder.ToString(),Color.seaGreen);
        
        stringBuilder.Clear();
        stringBuilder.Append("현자 버킷 아이템 이름들");
        stringBuilder.AppendLine();

        int index = 0;
        foreach (var (item, count) in bucketItemList)
        {
            stringBuilder.Append(++index);
            stringBuilder.Append(". ");
            stringBuilder.Append(item.itemName);
            stringBuilder.Append(" x");
            stringBuilder.Append(count);
            stringBuilder.AppendLine();
        }
        ColorLog.Log(stringBuilder.ToString(),Color.seaGreen);
        
        stringBuilder.Clear();
        stringBuilder.Append("현자 인벤토리 아이템 이름들");
        stringBuilder.AppendLine();
        
        index = 0;
        foreach (var (item, count) in itemList)
        {
            stringBuilder.Append(++index);
            stringBuilder.Append(". ");
            stringBuilder.Append(item.itemName);
            stringBuilder.Append(" x");
            stringBuilder.Append(count);
            if (item.isStoryItem)
            {
                stringBuilder.Append(" ");
                stringBuilder.Append("(스토리 아이템)");
            }
            stringBuilder.AppendLine();
        }
        ColorLog.Log(stringBuilder.ToString(),Color.seaGreen);
    }
    
    public void Dispose()
    {
        day.OnExitDay -= RemoveSoldItems;
        disposable?.Dispose();
    }
}