using UnityEngine;
using TMPro;

public class WindowDisplaystand : WindowBase
{
    [Space]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    
    public void SetText(string itemName,  string description)
    {
        nameText.SetText(itemName);
        descriptionText.SetText(description);
    }
    
}
