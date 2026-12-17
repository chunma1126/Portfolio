using UnityEngine;

public class DocumentItem : MonoBehaviour,ISetFieldData
{
    private ScanBox scanBox;
        
    private void Awake()
    {
        scanBox = GetComponentInChildren<ScanBox>();
    }

    public void AddData(InspectionFieldSO data)
    {
        scanBox.AddData(data);
    }
    
    public void SetData(InspectionFieldSO data)
    {
        ClearData();
        scanBox.AddData(data);
    }

    public void ClearData()
    {
        scanBox.Clear();
    }
}
