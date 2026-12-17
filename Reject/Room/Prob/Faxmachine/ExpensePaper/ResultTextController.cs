using Cysharp.Text;
using UnityEngine;
using TMPro;

public class ResultTextController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultText;
    
    public void SetResultText(int amount)
    { 
        resultText.SetText(amount);
    }
    
    public void ClearResultText()
    {
        SetResultText(0);
    }
}