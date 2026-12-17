using UnityEngine.Localization;
using UnityEngine;
using VContainer;

public class ExpensePaper : MonoBehaviour
{
    private ExpenseNextButton settleButton;

    [Inject] private MoneyData moneyData;
    [Inject] private FineData fineData;
    [Inject] private ToDayScoreCounter toDayScoreCounter;
    [Inject] private PlayerInventory playerInventory;
    [Inject] private TodayShoppingList todayShoppingList;

    [SerializeField] private LocalizedString savingText;
    [SerializeField] private LocalizedString payText;
    [SerializeField] private LocalizedString penaltyText;
    [SerializeField] private LocalizedString fineText;
    [SerializeField] private LocalizedString orderText;
    
    [Space]
    [SerializeField] private ExpensePaperView confiscateView;
    [SerializeField] private ExpensePaperView expenseView;
    [SerializeField] private ExpenseReport expenseReport;

    private void Awake()
    {
        settleButton = expenseView.GetComponentInChildren<ExpenseNextButton>();
        settleButton.OnClick.AddListener(Settle);
    }

    private void OnDestroy()
    {
        settleButton.OnClick?.RemoveListener(Settle);
    }

    private int CalculateResult()
    {
        int result = MoneyData.BASE_PAY + confiscateView.CalculateExpense() + expenseView.CalculateExpense();

        return result;
    }

    private void Settle()
    {
        moneyData.Settle(CalculateResult());
    }

    public void Init()
    {
        #region Confiscate
        confiscateView.Clear();
        confiscateView.CreateDefaultItem();
        confiscateView.OnResultCalculate = CalculateResult;
        
        foreach (var item in playerInventory.GetExpenseItemList())
            confiscateView.CreateExpenseItem(item);
        #endregion
        
        #region Expense
        expenseView.Clear();
        expenseView.CreateDefaultItem();
        expenseView.OnResultCalculate = CalculateResult;
        
        int paidReward = toDayScoreCounter.CorrectCount.BonusMoney;
        int shopPurchase = todayShoppingList.GetTotalPrice();
        int saving = moneyData.Money - paidReward + shopPurchase;
        expenseView.CreateExpenseItem(new ExpenseData(ExpenseTextType.None, saving,savingText.GetLocalizedString()));
        expenseView.CreateExpenseItem(new ExpenseData(ExpenseTextType.Plus,paidReward,payText.GetLocalizedString()));
        if (shopPurchase > 0)
            expenseView.CreateExpenseItem(new ExpenseData(ExpenseTextType.Minus, shopPurchase, orderText.GetLocalizedString()));

        if (fineData.TodayFineTotal > 0)
            expenseView.CreateExpenseItem(new ExpenseData(ExpenseTextType.Plus, fineData.TodayFineTotal, fineText.GetLocalizedString()));
        if (toDayScoreCounter.MissCount.Count > 0)
            expenseView.CreateExpenseItem(new ExpenseData(ExpenseTextType.Minus,Mathf.Abs(toDayScoreCounter.MissCount.BonusMoney), penaltyText.GetLocalizedString()));
        
        //TODO : 나중에 산 거 리스트를 받아서 여기에서 스폰 시켜줘야 함요.
        /*
        foreach (var item in shoppingTab.GetSelectArray())
            expensePaperView.EnqueueItem(new ExpenseData(ExpenseTextType.Minus, item.itemPrice, item.itemName));
            */
        #endregion
    }
    
    public void CreateDept()
    {
        int balance = CalculateResult();
        if (expenseView.TryGetComponent<DebtCreator>(out var debtCreator))
            debtCreator.CreateDebt(balance);

        expenseReport.Init(confiscateView.CalculateExpense(), balance);
    }
}