using System.Collections.Generic;
using UnityEngine;
using System;

public class ExpensePaperView : MonoBehaviour
{
    private readonly List<ExpenseData> ACTIVE_DATA_LIST = new List<ExpenseData>();
    
    private ResultTextController resultTextController;
    private ExpensePaperDayTextController expensePaperDayTextController;
    
    private bool HasResultTextController => resultTextController != null;
    private bool HasDayTextController => expensePaperDayTextController != null;
    
    [Header("Optional")]
    [SerializeField] private bool isFirstActive = true;
    [SerializeField] private bool useCheckImage = true;
    [Space]
        
    [SerializeField] private ExpensePaperItem expenseItem;
    [SerializeField] private RectTransform itemParent;
    [Space]
    [SerializeField] private List<ExpenseData> defaultItemList;
    
    public Func<int> OnResultCalculate;
    
    private void Awake()
    {
        TryGetComponent(out resultTextController);
        TryGetComponent(out expensePaperDayTextController);
    }
    
    public void Clear()
    {
        foreach (var item in itemParent.GetComponentsInChildren<ExpensePaperItem>())
        {
            item.onValueChanged.RemoveAllListeners();
            Destroy(item.gameObject);
        }
        
        ACTIVE_DATA_LIST.Clear();
                
        if(HasResultTextController)
            resultTextController.ClearResultText();
    }
    
    public int CalculateExpense()
    {
        int result = 0;
        foreach (var item in ACTIVE_DATA_LIST)
        {
            result += item.GetExpense();
        }

        return result;
    }
        
    public void CreateExpenseItem(ExpenseData data)
    {
        var newExpenseItem = Instantiate(expenseItem, itemParent);
        newExpenseItem.Init(data,OnResultCalculate,isFirstActive,useCheckImage);
        
        if(HasResultTextController)
            newExpenseItem.onValueChanged.AddListener((evt) => resultTextController.SetResultText(CalculateExpense()));
        
        ACTIVE_DATA_LIST.Add(data);
    }
        
    public void CreateDefaultItem()
    {
        if (HasDayTextController)
            expensePaperDayTextController.Init();
        
        if (defaultItemList == null || defaultItemList.Count == 0)
            return;
        
        foreach (var item in defaultItemList)
        {
            CreateExpenseItem(item);
        }
    }
}