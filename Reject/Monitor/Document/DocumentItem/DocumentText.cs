
public class DocumentText : BaseText<InspectionFieldSO>,ISetFieldData
{
    private ScanBox scanBox;
    private TextAutoResizer textAutoResizer;
    
    protected override void Awake()
    {
        base.Awake();
        textAutoResizer = GetComponent<TextAutoResizer>();
        scanBox = GetComponentInChildren<ScanBox>(true);
    }
    
    protected override string Format(InspectionFieldSO data)
    {
        if (data == null)
            return string.Empty;
                            
        return $"{data.ValueString}";
    }
    
    protected virtual void ClearText()
    {
       text.SetText(string.Empty);
       text.ForceMeshUpdate();
    }
    
    public void SetData(InspectionFieldSO fieldSO)
    {
        ClearData();
        scanBox.AddData(fieldSO);
        SetText(fieldSO);
        text.ForceMeshUpdate();
        textAutoResizer?.SetResizer(Format(fieldSO));
    }
    
    public void ClearData()
    {
        scanBox.Clear();
        ClearText();
    }

    public void ForceSetText(string description)
    {
        text.SetText(description);
        text.ForceMeshUpdate();
        textAutoResizer?.SetResizer(description);
    }
    
    public void AddData(ICheckTarget fieldSO)
    {
        scanBox.AddData(fieldSO);
    }
}