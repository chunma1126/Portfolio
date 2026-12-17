using Cysharp.Threading.Tasks;
using UnityEngine;
using TMPro;

public class InspectionEndText : MonoBehaviour,IInspectionEndPlayable
{
    protected TextMeshProUGUI text;
    
    [SerializeField] private string[] textList;
    
    public virtual async UniTaskVoid Play(float duration)
    {
        text = GetComponent<TextMeshProUGUI>();
        text.text = textList[0];
        await UniTask.WaitForSeconds(duration);
        text.text = textList[1];
    }
}