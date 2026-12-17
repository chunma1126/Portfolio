using Cysharp.Text;
using UnityEngine;
using VContainer;
using TMPro;

public class ExpensePaperDayTextController : MonoBehaviour
{
    [Inject] private Day day;
    
    [SerializeField] private TextMeshProUGUI text;
    
    public void Init()
    {
        text.SetText(ZString.Concat("Day"," ",day.DisplayDay.ToString("00")));
    }
}