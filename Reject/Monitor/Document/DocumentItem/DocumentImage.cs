using UnityEngine;
using UnityEngine.UI;

public class DocumentImage : MonoBehaviour,ISetFieldData
{
    private ScanBox scanBox;
    private Image image;
    
    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        scanBox ??= GetComponentInChildren<ScanBox>();
        image ??= GetComponent<Image>();
    }
    
    public void AddData(InspectionFieldSO data)
    {
        scanBox.AddData(data);
    }
    
    public void SetData(InspectionFieldSO data)
    {
        Init();
        ClearData();
                
        scanBox.AddData(data);
        image.sprite = data is IssuerFieldSO issuer ? issuer.Symbol.Value : (data as SpriteFieldSO).Value;
    }
    
    public void ClearData()
    {
        scanBox.Clear();
        image.sprite = null;
    }
}