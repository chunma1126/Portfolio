using System.Collections.Generic;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class BodyInspectionSlotList : MonoBehaviour
{
    private const int MAX_ITEM_COUNT = 6;
    
    private readonly Dictionary<int, BodyInspectionItem> ACTIVE_ITEMS = new Dictionary<int, BodyInspectionItem>(MAX_ITEM_COUNT);
    private IDisposable disposable;
    
    [Inject] private IPublisher<NpcBodyInspectionItemSlot> itemPublisher;

    [SerializeField] private BodyInspectionItem itemPrefab;

    public event Action<int> OnNotificatedItemCount;
    
    [Inject]
    private void Configure(ISubscriber<NpcBodyInspectionItemSlot> subscriber)
    {
        disposable = subscriber.Subscribe(HandleCreateItem);
    }
    
    private void OnDestroy()
    {
        disposable?.Dispose();
    }
        
    private void HandleCreateItem(NpcBodyInspectionItemSlot slot)
    {
        ItemFieldSO item = slot.item;
        if (ACTIVE_ITEMS.ContainsKey(item.itemId))
        {
            ACTIVE_ITEMS[item.itemId].Show();
        }
        else
        {
            var newItem = Instantiate(itemPrefab, transform);
            ACTIVE_ITEMS.Add(item.itemId,newItem);
            OnNotificatedItemCount?.Invoke(ACTIVE_ITEMS.Count);
            
            newItem.Init(item.itemName,item.sprite, () => {
                foreach (var activeItem in ACTIVE_ITEMS)
                    activeItem.Value.Hide();
                },
                () => {
                    itemPublisher?.Publish(slot);
                });
        }
    }
    
    public void ConfiscateItem()
    {
        foreach (var item in ACTIVE_ITEMS)
        {
            if (item.Value.IsShow && !item.Value.IsConfiscate)
            {
                item.Value.Confiscate();
                break;
            }
        }
    }
}