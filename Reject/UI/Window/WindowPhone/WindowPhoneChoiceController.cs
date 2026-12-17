using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using VContainer.Unity;
using UnityEngine;
using VContainer;

public class WindowPhoneChoiceController : MonoBehaviour
{
    private List<WindowPhoneChoiceHoverHandler> activeButtonHandlerList;
    private IObjectResolver objectResolver;

    [Inject] private MoneyData moneyData;

    [SerializeField] [Range(0,2)] private float spawnDelay;
    [SerializeField] private Vector2[] itemBoxPositionList;
    [Header("Choice Button Info")]
    [SerializeField] private WindowPhoneChoiceHoverHandler shoppingChoiceButtonPrefab;
        
    [Inject]
    private void Configure(IObjectResolver objectResolver)
    {
        this.objectResolver = objectResolver;
    }
        
    private async UniTask CreateButton(WindowPhoneChoiceHoverHandler prefab ,Vector2 position)
    {
        var selectBox = objectResolver.Instantiate(prefab, transform);
        _ = selectBox.Init(position);
        activeButtonHandlerList.Add(selectBox);
        await UniTask.WaitForSeconds(spawnDelay, cancellationToken: this.GetCancellationTokenOnDestroy());
    }
        
    public async UniTask ClearAsync()
    {
        for (var index = activeButtonHandlerList.Count - 1; index >= 0; index--)
        {
            activeButtonHandlerList[index].Hide(Vector2.zero);
            await UniTask.WaitForSeconds(spawnDelay, cancellationToken: this.GetCancellationTokenOnDestroy());
        }
        activeButtonHandlerList.Clear();
    }
    
    public async UniTaskVoid SpawnChoiceButton()
    {
        activeButtonHandlerList = new List<WindowPhoneChoiceHoverHandler>();
        await CreateButton(shoppingChoiceButtonPrefab, itemBoxPositionList[0]);
    }
    
    public async UniTask<List<WindowPhoneChoiceHoverHandler>> CreateButton(WindowPhoneChoiceHoverHandler shoppingPrefab)
    {
        await ClearAsync();
        foreach (var position in itemBoxPositionList)
            await CreateButton(shoppingPrefab,position);
        
        return activeButtonHandlerList;
    }
    
    public async UniTaskVoid CreateButton(WindowPhoneChoiceHoverHandler shoppingPrefab,Dictionary<int, ShoppingItemData> datas)
    {
        await ClearAsync();
        
        int index = 0;
        foreach (var itemData in datas)
        {
            var selectBox = objectResolver.Instantiate(shoppingPrefab, transform);
            bool canBuy = moneyData.Money >= itemData.Value.itemPrice;
            _ = selectBox.Init(itemBoxPositionList[index++], canBuy).OnComplete(selectBox.GetComponent<TutorialObject>().Play);
            selectBox.GetComponent<ShoppingItemBuyButton>().SetData(itemData.Value);
            activeButtonHandlerList.Add(selectBox);
        }
    }
    
    private void OnDrawGizmos()
    {
        if (itemBoxPositionList != null && itemBoxPositionList.Length > 0)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            foreach (var item in itemBoxPositionList)
            {
                Gizmos.DrawWireCube(item, new Vector3(320, 96, 1));
            }
            Gizmos.matrix = Matrix4x4.identity;
        }
    }
}