using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using Cysharp.Text;
using UnityEngine;
using System;
using TMPro;
using Utils;

public class ExpensePaperItem : MonoBehaviour,IPointerClickHandler
{
    private Image checkImage;
    private bool useCheckImage;
    private event Func<bool> onCanToggle;
    
    protected TextMeshProUGUI text; 
    protected ExpenseData expenseData;
    protected Func<int> onResultCalculate;
        
    [Space]
    [SerializeField] private bool isTrue = false;
    [SerializeField] private Color selectColor;
    [SerializeField] private Color unSelectColor;
    [Space]
    [SerializeField] private TextMeshProUGUI countText;
    
    public UnityEvent<bool> onValueChanged = new UnityEvent<bool>();
            
    private void OnDestroy()
    {
        onValueChanged.RemoveAllListeners();
    }

    private void HandleValueChange(bool isOn)
    {
        expenseData.isOn = isOn;
        onResultCalculate.Invoke();
    }

    private void HandleChangeColor(bool isOn)
    {
        text.color = isOn ? selectColor : unSelectColor;
        countText.color = isOn ? selectColor : unSelectColor;
        
        if(useCheckImage)
            checkImage.color = isOn ? Color.white : Color.clear;
    }
    
    private Utf8ValueStringBuilder CreateText(ExpenseData data)
    {
        Utf8ValueStringBuilder stringBuilder = ZString.CreateUtf8StringBuilder();
        if (data.count > 0)
        {
            stringBuilder.Append('x');
            stringBuilder.Append(data.count);
            stringBuilder.Append('/');
        }

        if(data.type == ExpenseTextType.Plus || data.type == ExpenseTextType.SelectPlus)
            stringBuilder.Append(' ');
        else if(data.type == ExpenseTextType.Minus ||  data.type == ExpenseTextType.SelectMinus)
            stringBuilder.Append('-');
        else 
            stringBuilder.Append(' ');
        
        stringBuilder.Append(data.value);
        stringBuilder.Append('$');
        
        return stringBuilder;
    }
    
    protected virtual void CheckSelectMinus(int value,ExpenseTextType expenseTextType)
    {
        if (expenseTextType == ExpenseTextType.SelectMinus || expenseTextType == ExpenseTextType.SelectPlus)
        {
            onValueChanged.AddListener(HandleValueChange);
            onValueChanged.AddListener(HandleChangeColor);

            if(expenseData.selectMinusCallback != null)
                onValueChanged.AddListener(expenseData.selectMinusCallback);

            if (expenseTextType == ExpenseTextType.SelectMinus)
                onCanToggle += () => onResultCalculate() - value >= 0;
        }
    }

    public void Init(ExpenseData data, Func<int> callback, bool isFirstActive, bool showCheckImage)
    {
        text = GetComponent<TextMeshProUGUI>();
        text.rectTransform.sizeDelta = new Vector2(text.rectTransform.sizeDelta.x,text.GetPreferredValues().y);
        
        text.SetText(data.name);
        countText.SetText(CreateText(data));
        
        checkImage = GetComponentInChildren<Image>();
        
        expenseData = data;
        onResultCalculate = callback;
        
        CheckSelectMinus(data.value,data.type);
        
        useCheckImage = showCheckImage;
        isTrue = isFirstActive;
        onValueChanged?.Invoke(isTrue);
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isTrue && onCanToggle != null && !onCanToggle())
            return;
        
        isTrue = !isTrue;
        onValueChanged?.Invoke(isTrue);
    }
}