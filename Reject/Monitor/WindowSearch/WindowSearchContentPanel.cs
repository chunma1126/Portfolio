using System.Collections.Generic;
using UnityEngine;
using VContainer;

public class WindowSearchContentPanel : MonoBehaviour
{
    private NPCData npc;
    private ISetFieldData[] fieldDataReceivers;
    private SearchValueFields valueFields;

    private bool hasResult;

    [Inject] private Day day;
    [Inject] private JudgmentController judgmentController;

    [SerializeField] private GameObject emptyText;

    private void Awake()
    {
        fieldDataReceivers = GetComponentsInChildren<ISetFieldData>();
        valueFields = new SearchValueFields();
    }

    private void OnDestroy()
    {
        valueFields.Clear();
    }

    private void ClearReceivers()
    {
        emptyText.SetActive(false);
        foreach (var item in fieldDataReceivers)
        {
            item.ClearData();
        }
    }
    
    private InspectionFieldSO FindField(List<InspectionFieldSO> fields, InspectionCategory category)
    {
        foreach (var field in fields)
        {
            if (field != null && field.Category == category)
                return field;
        }
        
        return null;
    }
    
    public void SetNPC(NPCData newNPC)
    {
        npc = newNPC;
        hasResult = true;
    }
    
    public void ClearInventory()
    {
        hasResult = false;
        ClearReceivers();
    }
    
    public void ShowTab(string tab, List<SearchLineInfo> lines)
    {
        ClearReceivers();

        if (!hasResult)
            return;
        
        List<InspectionFieldSO> fields = npc.GetSearchFields(tab, valueFields);
        
        int slot = 0;
        bool hasField = false;
        foreach (SearchLineInfo line in lines)
        {
            if (line.openDay > day.CurrentDay)
                continue;

            InspectionFieldSO field = FindField(fields, line.category);
            if (field == null)
                continue;

            fieldDataReceivers[slot].SetData(field);
            if (field is PermitStatusFieldSO status && status.Value != PermitStatusType.Valid)
                judgmentController.ReportInvalidStatus(npc);

            hasField = true;
            slot++;
        }

        emptyText.SetActive(!hasField);
    }

    public void ShowEmpty()
    {
        ClearReceivers();
        emptyText.SetActive(hasResult);
    }
}