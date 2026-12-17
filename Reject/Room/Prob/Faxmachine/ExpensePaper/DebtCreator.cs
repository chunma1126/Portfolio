using UnityEngine.Localization;
using UnityEngine;
using VContainer;

public class DebtCreator : MonoBehaviour
{
    private ExpensePaperView expenseView;

    [Inject] private MoneyData moneyData;

    [SerializeField] private LocalizedString interestText;
    [SerializeField] private LocalizedString debtText;

    private void Awake()
    {
        expenseView = GetComponent<ExpensePaperView>();
    }

    public void CreateDebt(int money)
    {
        if (!moneyData.HasDebt)
            return;

        int interest = moneyData.GetInterest();
        expenseView.CreateExpenseItem(new ExpenseData(ExpenseTextType.Minus, interest, interestText.GetLocalizedString()));

        int repay = Mathf.Min(money - interest, moneyData.GetDebt());
        
        if (repay <= 0)
            return;
        
        expenseView.CreateExpenseItem(new ExpenseData(ExpenseTextType.Minus, repay, debtText.GetLocalizedString()));
        moneyData.SetRepayDebt(repay);
    }
}