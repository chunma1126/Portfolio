using System.Collections.Generic;

public class PermitPaperData : IGetFieldDataList
{
    private readonly List<InspectionFieldSO> FIELDS;

    public PermitPaperData(List<InspectionFieldSO> fields)
    {
        FIELDS = fields;
    }

    public List<InspectionFieldSO> GetInspectionFieldList(DocumentLevel level)
    {
        return FIELDS;
    }
}
