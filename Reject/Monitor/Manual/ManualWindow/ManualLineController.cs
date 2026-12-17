using UnityEngine.Localization.Components;
using Cysharp.Text;
using UnityEngine;
using TMPro;

public class ManualLineController : MonoBehaviour
{
    private float originTextWidth;
    private RectTransform textRect;
    
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private LocalizeStringEvent descriptionLocal;
    
    [SerializeField] private GameObject newMark;
    [SerializeField] private float smallTextWidth;
    
    private void Awake()
    {
        textRect = descriptionLocal.transform as RectTransform;
        originTextWidth = textRect.sizeDelta.x;
    }
    
    public void SetText(int count,ManualLine data)
    {
        countText.SetText(count);
        descriptionLocal.StringReference.SetReference(Local.MANUAL_TABLE, data.descriptionKey);
        newMark.SetActive(data.isToDayOpen);
        textRect.sizeDelta = new Vector2(data.isToDayOpen ? smallTextWidth : originTextWidth, textRect.sizeDelta.y);
    }
}