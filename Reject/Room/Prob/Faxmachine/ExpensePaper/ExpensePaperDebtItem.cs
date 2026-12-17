using UnityEngine;
using TMPro;

public class ExpensePaperDebtItem : ExpensePaperItem
{
    private const float OFF_ALPHA = 0.537f;
    private int maxDebt;
    
    [SerializeField] private TMP_InputField inputField;
    
    private void HandleInputChange(string message)
    {
        if (!int.TryParse(message, out int amount))
            return;

        int available = onResultCalculate() + (expenseData.isOn ? expenseData.value : 0);
        int clamped = Mathf.Clamp(amount, 0, Mathf.Min(maxDebt, available));
        if (clamped != amount)
            inputField.SetTextWithoutNotify(clamped.ToString());
    }

    private void HandleInputEndEdit(string message)
    {
        if (int.TryParse(message, out int amount))
            SetPayAmount(amount);
        else
            Debug.LogError("[ExpensePaperDebtItem] : amount");
    }
    
    private void SetPayAmount(int amount)
    {
        bool isPaying = amount > 0;
        expenseData.isOn = isPaying;
        expenseData.value = isPaying ? amount : maxDebt;
        expenseData.selectMinusCallback?.Invoke(isPaying);

        text.alpha = isPaying ? 1f : OFF_ALPHA;
        onResultCalculate();
    }

    protected override void CheckSelectMinus(int value, ExpenseTextType expenseTextType)
    {
        maxDebt = value;
                
        inputField.onValueChanged.AddListener(HandleInputChange);
        inputField.onEndEdit.AddListener(HandleInputEndEdit);

        SetPayAmount(0);
    }
}