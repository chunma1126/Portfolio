using System;
using TMPro;
using UnityEngine;

public class ItemInspectionManual : MonoBehaviour
{
    [SerializeField] private ManualCheckData[] manualData;
    [SerializeField] private TextMeshProUGUI[] descriptionText;
            
    private void Awake()
    {
        for (var index = 0; index < manualData.Length; index++)
        {
            var item = manualData[index];
            descriptionText[index].gameObject.SetActive(true);
            descriptionText[index].SetText(item.manualDescription);
        }
    }
    
    public bool CanImpound(ItemFieldSO itemFieldSo, NPCData npcData)
    {
        foreach (var data in manualData)
        {
            if (data.CompareTo(itemFieldSo, npcData, out _) == CheckResult.Correct)
                return true;
        }

        return false;
    }
}