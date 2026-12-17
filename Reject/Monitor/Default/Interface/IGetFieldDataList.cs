using System.Collections.Generic;

public interface IGetFieldDataList
{
    public List<InspectionFieldSO> GetInspectionFieldList(DocumentLevel level);
}