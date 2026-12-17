using UnityEngine.Serialization;
using Cysharp.Text;
using UnityEngine;
using VContainer;
using TMPro;

public class ExpenseReport : MonoBehaviour
{
    private const string PLUS_SIGN = "+";

    [Inject] private Day day;
    [Inject] private MoneyData moneyData;
    [Inject] private FineData fineData;
    [Inject] private ToDayScoreCounter toDayScoreCounter;
    [Inject] private PlayerInventory playerInventory;
    [Inject] private TodayShoppingList todayShoppingList;

    [Header("Header")]
    [SerializeField] private TextMeshProUGUI dayText;

    [Header("[1] Result")]
    [SerializeField] private TextMeshProUGUI passTotalText;
    [SerializeField] private TextMeshProUGUI passCorrectText;
    [SerializeField] private TextMeshProUGUI passIncorrectText;
    [SerializeField] private TextMeshProUGUI rejectTotalText;
    [SerializeField] private TextMeshProUGUI rejectCorrectText;
    [SerializeField] private TextMeshProUGUI rejectIncorrectText;
    [SerializeField] private TextMeshProUGUI detainTotalText;
    [SerializeField] private TextMeshProUGUI detainCorrectText;
    [SerializeField] private TextMeshProUGUI detainIncorrectText;
    [SerializeField] private TextMeshProUGUI resultTotalText;
    [SerializeField] private TextMeshProUGUI resultCorrectText;
    [SerializeField] private TextMeshProUGUI resultIncorrectText;

    [Header("[2] Detect")]
    [SerializeField] private TextMeshProUGUI documentMismatchText;
    [SerializeField] private TextMeshProUGUI searchConfiscateText;
    [SerializeField] private TextMeshProUGUI normalConfiscateText;
    [SerializeField] private TextMeshProUGUI unfairConfiscateText;
    [SerializeField] private TextMeshProUGUI totalConfiscateText;

    [Header("[3] Income")]
    [SerializeField] private TextMeshProUGUI baseIncomeText;
    [SerializeField] private TextMeshProUGUI judgeRewardText;
    [SerializeField] private TextMeshProUGUI totalIncomeText;

    [Header("[4] Expense")]
    [FormerlySerializedAs("foodPurchaseText")] [SerializeField] private TextMeshProUGUI shopPurchaseText;
    [SerializeField] private TextMeshProUGUI totalExpenseText;

    [Header("[5] Penalty")]
    [SerializeField] private TextMeshProUGUI misjudgeText;
    [SerializeField] private TextMeshProUGUI unfairDetainText;
    [SerializeField] private TextMeshProUGUI illegalConfiscateText;
    [SerializeField] private TextMeshProUGUI totalPenaltyText;

    [Header("[6] Sale")]
    [SerializeField] private TextMeshProUGUI soldItemText;
    [SerializeField] private TextMeshProUGUI personalKeepText;
    [SerializeField] private TextMeshProUGUI lockerMoveText;
    [SerializeField] private TextMeshProUGUI totalSaleText;

    [Header("[7] Order")]
    [SerializeField] private TextMeshProUGUI pendingOrderText;
    [SerializeField] private TextMeshProUGUI todayArrivalText;

    [Header("[8] Debt")]
    [SerializeField] private TextMeshProUGUI todayIncomeText;
    [SerializeField] private TextMeshProUGUI todaySpendText;
    [SerializeField] private TextMeshProUGUI todayPenaltyText;
    [SerializeField] private TextMeshProUGUI incomeBalanceText;
    [SerializeField] private TextMeshProUGUI todayInterestText;
    [SerializeField] private TextMeshProUGUI interestPaidText;
    [SerializeField] private TextMeshProUGUI principalRepayText;
    [SerializeField] private TextMeshProUGUI remainingLoanText;

    private void SetSignedText(TextMeshProUGUI text, int value)
    {
        string sign = value > 0 ? PLUS_SIGN : string.Empty;
        text.SetText(ZString.Concat(sign, value));
    }

    private void SetCountRow(TextMeshProUGUI[] rowTexts, int correct, int incorrect)
    {
        rowTexts[0].SetText(correct + incorrect);
        rowTexts[1].SetText(correct);
        rowTexts[2].SetText(incorrect);
    }

    private void SetJudgmentRow(TextMeshProUGUI[] rowTexts, JudgmentType type)
    {
        int correct = toDayScoreCounter.GetJudgmentCount(type, true).Count;
        int incorrect = toDayScoreCounter.GetJudgmentCount(type, false).Count;
        SetCountRow(rowTexts, correct, incorrect);
    }

    private void SetResult()
    {
        SetJudgmentRow(new[] { passTotalText, passCorrectText, passIncorrectText }, JudgmentType.Approve);
        SetJudgmentRow(new[] { rejectTotalText, rejectCorrectText, rejectIncorrectText }, JudgmentType.Deny);
        SetJudgmentRow(new[] { detainTotalText, detainCorrectText, detainIncorrectText }, JudgmentType.Kill);

        int correct = toDayScoreCounter.CorrectCount.Count;
        int incorrect = toDayScoreCounter.MissCount.Count;
        SetCountRow(new[] { resultTotalText, resultCorrectText, resultIncorrectText }, correct, incorrect);
    }

    private void SetDetect()
    {
        int itemImpound = toDayScoreCounter.ItemImpoundCount.Count;
        int bodyImpound = toDayScoreCounter.BodyImpoundCount.Count;
        int wrongImpound = toDayScoreCounter.WrongImpoundCount.Count;

        documentMismatchText.SetText(toDayScoreCounter.DocumentMismatchCount.Count);
        searchConfiscateText.SetText(itemImpound);
        normalConfiscateText.SetText(bodyImpound);
        unfairConfiscateText.SetText(wrongImpound);
        totalConfiscateText.SetText(itemImpound + bodyImpound + wrongImpound);
    }

    private int SetIncome()
    {
        int judgeReward = toDayScoreCounter.CorrectCount.BonusMoney;
        int income = MoneyData.BASE_PAY + judgeReward + fineData.TodayFineTotal;

        SetSignedText(baseIncomeText, MoneyData.BASE_PAY);
        SetSignedText(judgeRewardText, judgeReward);
        SetSignedText(totalIncomeText, income);
        return income;
    }

    private int SetPenalty()
    {
        int penalty = toDayScoreCounter.MissCount.BonusMoney;
        int unfairDetain = toDayScoreCounter.UnfairDetainPenalty;
        int illegalImpound = toDayScoreCounter.IllegalImpoundPenalty;

        SetSignedText(misjudgeText, penalty - unfairDetain - illegalImpound);
        SetSignedText(unfairDetainText, unfairDetain);
        SetSignedText(illegalConfiscateText, illegalImpound);
        SetSignedText(totalPenaltyText, penalty);
        return penalty;
    }

    private void SetSale(int saleIncome)
    {
        soldItemText.SetText(playerInventory.GetSoldItemCount());
        personalKeepText.SetText(playerInventory.GetStoryItemCount());
        lockerMoveText.SetText(playerInventory.GetStorageItemCount());
        SetSignedText(totalSaleText, saleIncome);
    }

    private int SetExpense()
    {
        int shopPurchase = -todayShoppingList.GetTotalPrice();

        SetSignedText(shopPurchaseText, shopPurchase);
        SetSignedText(totalExpenseText, shopPurchase);
        return shopPurchase;
    }
    
    private void SetOrder()
    {
        pendingOrderText.SetText(todayShoppingList.ItemList.Count);
        todayArrivalText.SetText(todayShoppingList.ArrivalCount);
    }

    private void SetDebt(int income, int expense, int penalty, int balance)
    {
        int interest = moneyData.GetInterest();
        int shortage = Mathf.Max(0, interest - balance);

        SetSignedText(todayIncomeText, income);
        SetSignedText(todaySpendText, expense);
        SetSignedText(todayPenaltyText, penalty);
        SetSignedText(incomeBalanceText, income + expense + penalty);
        todayInterestText.SetText(interest);
        interestPaidText.SetText(Mathf.Max(0, interest - shortage));
        principalRepayText.SetText(moneyData.RepayDebtAmount);
        remainingLoanText.SetText(-(moneyData.GetDebt() - moneyData.RepayDebtAmount + shortage));
    }

    public void Init(int saleIncome, int balance)
    {
        dayText.SetText(ZString.Concat("Day", " ", day.DisplayDay.ToString("00")));
        SetResult();
        SetDetect();
        SetSale(saleIncome);
        SetOrder();
        SetDebt(SetIncome() + saleIncome, SetExpense(), SetPenalty(), balance);
    }
}