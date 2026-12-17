using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct NPCPermitPaper
{
    [Header("비워두면 조회값과 똑같이 적힌다. 틀리게 적을 값만 입력")]
    public bool isDeparturePermitMissing;
    public DestinationPortFieldSO destinationPort;
    public NPCSearchInfo.DeparturePermitRecord departurePermit;
    public NPCSearchInfo.GuaranteeRecord guarantee;
    public ExportItemFieldSO exportItem;
    public int exportStartDate;
    public IssuingDepartment exportIssuingDepartment;
    public PermitStatusType exportPermitStatus;

    private static T Pick<T>(T written, T registered) where T : struct
    {
        return IsEmpty(written) ? registered : written;
    }

    private static T PickField<T>(T written, T registered) where T : InspectionFieldSO
    {
        return written == null ? registered : written;
    }

    private static bool IsEmpty<T>(T written)
    {
        return EqualityComparer<T>.Default.Equals(written, default);
    }

    private static void AddIfWrong<T>(List<string> errors, InspectionCategory category, T written, T registered) where T : struct
    {
        if (IsEmpty(written) || EqualityComparer<T>.Default.Equals(written, registered))
            return;

        errors.Add($"서류 {category} - Search: {registered} / Document: {written}");
    }

    private static void AddIfWrongField(List<string> errors, InspectionFieldSO written, InspectionFieldSO registered)
    {
        if (written == null || registered == null || written.IsSameValue(registered))
            return;

        errors.Add($"서류 {written.Category} - Search: {registered.ValueString} / Document: {written.ValueString}");
    }

    private List<InspectionFieldSO> GetDeparturePermitFields(NPCData npcData, SearchValueFields valueFields)
    {
        NPCSearchInfo searchInfo = npcData.npcSearchInfo;
        NPCSearchInfo.DeparturePermitRecord registered = searchInfo.departurePermit;

        return new List<InspectionFieldSO>
        {
            npcData.npcDocumentInventory.idCard.npcName,
            valueFields.LocalKey(InspectionCategory.DeparturePermitPurpose, Pick(departurePermit.purpose, registered.purpose).ToString()),
            valueFields.Date(InspectionCategory.DeparturePermitStart, Pick(departurePermit.startDate, registered.startDate)),
            valueFields.Date(InspectionCategory.DeparturePermitReturn, Pick(departurePermit.returnDate, registered.returnDate)),
            valueFields.Date(InspectionCategory.DeparturePermitEnd, Pick(departurePermit.endDate, registered.endDate)),
            valueFields.Department(InspectionCategory.IssuingDepartment, searchInfo.departureIssuingDepartment),
            PickField(destinationPort, searchInfo.destinationPort),
            valueFields.Status(InspectionCategory.DeparturePermitStatus, departurePermit.status)
        };
    }

    private List<InspectionFieldSO> GetReturnGuaranteeFields(NPCData npcData, SearchValueFields valueFields)
    {
        NPCSearchInfo.GuaranteeRecord registered = npcData.npcSearchInfo.guaranteeRecord;
        string guarantorIdNumber = string.IsNullOrEmpty(guarantee.guarantorIdNumber) ? registered.guarantorIdNumber : guarantee.guarantorIdNumber;

        return new List<InspectionFieldSO>
        {
            npcData.npcDocumentInventory.idCard.npcName,
            valueFields.LocalKey(InspectionCategory.GuaranteePurpose, Pick(guarantee.purpose, registered.purpose).ToString()),
            valueFields.Date(InspectionCategory.GuaranteeExpectedReturn, Pick(guarantee.returnDate, registered.returnDate)),
            valueFields.Text(InspectionCategory.GuarantorIDNumber, guarantorIdNumber),
            valueFields.Date(InspectionCategory.GuaranteeExpiryDate, Pick(guarantee.expireDate, registered.expireDate)),
            valueFields.Status(InspectionCategory.GuaranteeStatus, guarantee.status),
            valueFields.LocalKey(InspectionCategory.GuaranteeRelationship, Pick(guarantee.relation, registered.relation).ToString())
        };
    }

    private List<InspectionFieldSO> GetExportPermitFields(NPCData npcData, SearchValueFields valueFields)
    {
        NPCSearchInfo searchInfo = npcData.npcSearchInfo;

        return new List<InspectionFieldSO>
        {
            npcData.npcDocumentInventory.idCard.npcName,
            PickField(exportItem, searchInfo.exportItem),
            PickField(valueFields.Date(InspectionCategory.ExportStartDate, exportStartDate), searchInfo.exportStartDate),
            searchInfo.exportPermitNumber,
            searchInfo.exportEndDate,
            valueFields.Department(InspectionCategory.IssuingDepartment, Pick(exportIssuingDepartment, searchInfo.exportIssuingDepartment)),
            searchInfo.exportPackageNumber,
            searchInfo.exportQuantity,
            valueFields.Status(InspectionCategory.ExportPermitStatus, exportPermitStatus)
        };
    }

    public List<InspectionFieldSO> GetFields(DocumentType documentType, NPCData npcData, SearchValueFields valueFields) => documentType switch
    {
        DocumentType.DeparturePermit => GetDeparturePermitFields(npcData, valueFields),
        DocumentType.ReturnGuarantee => GetReturnGuaranteeFields(npcData, valueFields),
        DocumentType.ExportPermit => GetExportPermitFields(npcData, valueFields),
        _ => throw new System.ArgumentOutOfRangeException(nameof(documentType), documentType, null)
    };

    public void CollectMismatches(NPCSearchInfo searchInfo, List<string> errors)
    {
        AddIfWrong(errors, InspectionCategory.DeparturePermitPurpose, departurePermit.purpose, searchInfo.departurePermit.purpose);
        AddIfWrong(errors, InspectionCategory.DeparturePermitStart, departurePermit.startDate, searchInfo.departurePermit.startDate);
        AddIfWrong(errors, InspectionCategory.DeparturePermitEnd, departurePermit.endDate, searchInfo.departurePermit.endDate);
        AddIfWrong(errors, InspectionCategory.DeparturePermitReturn, departurePermit.returnDate, searchInfo.departurePermit.returnDate);
        AddIfWrong(errors, InspectionCategory.GuaranteeRelationship, guarantee.relation, searchInfo.guaranteeRecord.relation);
        AddIfWrong(errors, InspectionCategory.GuaranteePurpose, guarantee.purpose, searchInfo.guaranteeRecord.purpose);
        AddIfWrong(errors, InspectionCategory.GuaranteeExpectedReturn, guarantee.returnDate, searchInfo.guaranteeRecord.returnDate);
        AddIfWrong(errors, InspectionCategory.GuaranteeExpiryDate, guarantee.expireDate, searchInfo.guaranteeRecord.expireDate);
        AddIfWrong(errors, InspectionCategory.IssuingDepartment, exportIssuingDepartment, searchInfo.exportIssuingDepartment);
        AddIfWrongField(errors, destinationPort, searchInfo.destinationPort);
        AddIfWrongField(errors, exportItem, searchInfo.exportItem);

        if (searchInfo.exportStartDate != null)
            AddIfWrong(errors, InspectionCategory.ExportStartDate, exportStartDate, searchInfo.exportStartDate.Value);

        bool isWrongGuarantor =!string.IsNullOrEmpty(guarantee.guarantorIdNumber) && guarantee.guarantorIdNumber != searchInfo.guaranteeRecord.guarantorIdNumber;
        if (isWrongGuarantor)
            errors.Add($"서류 {InspectionCategory.GuarantorIDNumber} - Search: {searchInfo.guaranteeRecord.guarantorIdNumber} / Document: {guarantee.guarantorIdNumber}");
    }
}
