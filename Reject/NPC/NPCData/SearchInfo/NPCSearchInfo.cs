using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct NPCSearchInfo
{
    [System.Serializable]
    public struct FineRecord
    {
        public int targetStart;
        public int targetEnd;
        public string receiptNumber;
        public int paidAmount;
        public int paidDate;
        public PermitStatusType status;
    }

    [System.Serializable]
    public struct FamilyRecord
    {
        public NPCData npc;
        public string idNumber;
        public string npcName;
        public FamilyRelationType relation;
        public FamilyLocationType location;

        public string IDNumber => npc == null ? idNumber : npc.npcDocumentInventory.idCard.idNumber.Value;
    }

    [System.Serializable]
    public struct DeparturePermitRecord
    {
        public PermitPurposeType purpose;
        public int startDate;
        public int endDate;
        public int returnDate;
        public PermitStatusType status;
    }

    [System.Serializable]
    public struct GuaranteeRecord
    {
        public string guarantorIdNumber;
        public GuaranteeRelationType relation;
        public PermitPurposeType purpose;
        public int returnDate;
        public int expireDate;
        public PermitStatusType status;
    }

    [Header("IDCard")]
    public StringFieldSO npcName;
    public GenderFieldSO gender;
    public DateFieldSO birthDate;
    public BooleanFieldSO isBeliever;
    public OriginFieldSO origin;
    public IDCardIssuerSO idCardIssuer;
    public DateFieldSO experimentDate;

    [Header("Registration")]
    public DateFieldSO registrationValidFrom;
    public PermitStatusFieldSO registrationStatus;
    public int registrationStatusChangeDate;

    [Header("Family")]
    public FamilyRecord familyRecord;

    [Header("Arrival")]
    public DateFieldSO arrivalDate;
    public VisitTypeFieldSO arrivalPurpose;
    public ExpireDateFieldSO arrivalExpireDate;
    public EntryPermitIssuerSO arrivalIssuer;
    public DateFieldSO arrivalExtensionDate;

    [Header("Fine")]
    public FineRecord fineRecord;

    [Header("BoatTicket")]
    public StringFieldSO npcNameBoatTicker;
    public DateFieldSO boardingDate;
    public DateFieldSO issueDate;
    public StringFieldSO boatName;
    public BoatTicketIssuerSO issuerField;
    public IDNumberFieldSO boatNumber;
    public DestinationPortFieldSO destinationPort;

    [Header("DispatchOrder")]
    public DispatchOrderTypeFieldSO dispatchOrderType;
    public DispatchOrderPlaceFieldSO dispatchOrderPlace;
    public DateFieldSO dispatchOrderStart;
    public ExpireDateFieldSO dispatchOrderEnd;
    public DispatchOrderIssuerSO dispatchOrderIssuer;
    public PermitStatusFieldSO dispatchApprovalStatus;
    public DispatchWorkType dispatchWork;
    public bool isGunRequired;

    [Header("DeparturePermit")]
    public IssuingDepartment departureIssuingDepartment;
    public DeparturePermitRecord departurePermit;

    [Header("Guarantee")]
    public GuaranteeRecord guaranteeRecord;

    [Header("WeaponPermit")]
    public IDNumberFieldSO weaponPermitNumber;
    public IDNumberFieldSO itemIdNumber;
    public DateFieldSO weaponStartDate;
    public ExpireDateFieldSO weaponExpireDate;
    public WeaponAreaFieldSO weaponArea;
    public WeaponTypeFieldSO weaponType;
    public WeaponPermitIssuerSO weaponIssuer;
    public StringFieldSO weaponOwnerNumber;

    [Header("ExportPermit")]
    public IDNumberFieldSO exportPermitNumber;
    public ExportItemFieldSO exportItem;
    public IntFieldSO exportQuantity;
    public DateFieldSO exportStartDate;
    public ExpireDateFieldSO exportEndDate;
    public IDNumberFieldSO exportPackageNumber;
    public IssuingDepartment exportIssuingDepartment;
    public PermitStatusFieldSO exportPermitStatus;

    private void AddIfDifferent(List<string> errors, InspectionFieldSO searchField, InspectionFieldSO documentField)
    {
        if (searchField == null || documentField == null)
            return;

        if (!searchField.IsSameValue(documentField))
            errors.Add($"조회 {searchField.Category} - Search: {searchField.ValueString} / Document: {documentField.ValueString}");
    }

    private void AddIfNotValid(List<string> errors, PermitStatusFieldSO status)
    {
        if (status == null)
            return;

        AddIfNotValid(errors, status.Category, status.Value);
    }

    private void AddIfNotValid(List<string> errors, InspectionCategory category, PermitStatusType status)
    {
        if (status != PermitStatusType.Valid)
            errors.Add($"조회 {category} - {status}");
    }

    private void AddIfFakeIssuer(List<string> errors, IssuerFieldSO issuer)
    {
        if (issuer == null)
            return;

        if (issuer.Value)
            errors.Add($"발급처 - {issuer.ValueString}");
    }

    private void CollectIDCardMismatches(IDCardData idCard, List<string> errors)
    {
        AddIfDifferent(errors, npcName, idCard.npcName);
        AddIfDifferent(errors, origin, idCard.origin);
        AddIfDifferent(errors, birthDate, idCard.birthDate);
        AddIfDifferent(errors, isBeliever, idCard.isBeliever);
        AddIfDifferent(errors, experimentDate, idCard.experimentDate);
        AddIfNotValid(errors, registrationStatus);
    }

    private void CollectBoatTicketMismatches(BoatTicketData boatTicket, List<string> errors)
    {
        if (boatTicket == null)
            return;

        AddIfDifferent(errors, boatNumber, boatTicket.boatNumber);
        AddIfDifferent(errors, boardingDate, boatTicket.boardingDate);
        AddIfDifferent(errors, issueDate, boatTicket.issueDate);
        AddIfDifferent(errors, boatName, boatTicket.boatName);
        AddIfFakeIssuer(errors, boatTicket.issuer);
    }

    private void CollectDispatchOrderMismatches(DispatchOrderData dispatchOrder, List<string> errors)
    {
        if (dispatchOrder == null)
            return;

        AddIfDifferent(errors, dispatchOrderType, dispatchOrder.dispatchOrderType);
        AddIfDifferent(errors, dispatchOrderPlace, dispatchOrder.dispatchOrderPlace);
        AddIfDifferent(errors, dispatchOrderStart, dispatchOrder.dispatchOrderStart);
        AddIfDifferent(errors, dispatchOrderEnd, dispatchOrder.dispatchOrderEnd);
        AddIfNotValid(errors, dispatchApprovalStatus);

        bool isDifferentIssuer = dispatchOrderIssuer != null && dispatchOrderIssuer.ValueString != dispatchOrder.issuer.ValueString;
        if (isDifferentIssuer)
            errors.Add($"조회 파견 발급처 - Search: {dispatchOrderIssuer.ValueString} / Document: {dispatchOrder.issuer.ValueString}");
    }

    private void CollectWeaponPermitMismatches(WeaponPermitData weaponPermit, List<string> errors)
    {
        if (weaponPermit == null)
            return;

        AddIfDifferent(errors, itemIdNumber, weaponPermit.itemIdNumber);
        AddIfDifferent(errors, weaponStartDate, weaponPermit.weaponStartDate);
        AddIfDifferent(errors, weaponExpireDate, weaponPermit.expireDate);
        AddIfDifferent(errors, weaponArea, weaponPermit.weaponArea);
        AddIfDifferent(errors, weaponType, weaponPermit.weaponType);
        AddIfFakeIssuer(errors, weaponPermit.issuer);
    }

    private void CollectEntryPermitMismatches(EntryPermitData entryPermit, List<string> errors)
    {
        if (entryPermit == null)
            return;

        AddIfDifferent(errors, arrivalDate, entryPermit.entryDate);
        AddIfDifferent(errors, arrivalPurpose, entryPermit.visitPurpose);
        AddIfDifferent(errors, arrivalExpireDate, entryPermit.expireDate);
        AddIfDifferent(errors, arrivalExtensionDate, entryPermit.extensionEntryDate);
        AddIfFakeIssuer(errors, entryPermit.issuer);
    }

    private void AddFamilyValues(List<InspectionFieldSO> fields, SearchValueFields valueFields)
    {
        fields.Add(valueFields.Text(InspectionCategory.FamilyIDNumber, familyRecord.IDNumber));
        fields.Add(valueFields.Text(InspectionCategory.FamilyName, familyRecord.npcName));
        fields.Add(valueFields.LocalKey(InspectionCategory.FamilyRelationship, familyRecord.relation.ToString()));
        fields.Add(valueFields.LocalKey(InspectionCategory.FamilyLocation, familyRecord.location.ToString()));
    }

    private void AddFineValues(List<InspectionFieldSO> fields, SearchValueFields valueFields)
    {
        if (string.IsNullOrEmpty(fineRecord.receiptNumber))
            return;

        fields.Add(valueFields.Text(InspectionCategory.PaymentReceiptNumber, fineRecord.receiptNumber));
        fields.Add(valueFields.Number(InspectionCategory.PaymentAmount, fineRecord.paidAmount));
        fields.Add(valueFields.Date(InspectionCategory.PaymentDate, fineRecord.paidDate));
        fields.Add(valueFields.Date(InspectionCategory.FineTargetStart, fineRecord.targetStart));
        fields.Add(valueFields.Date(InspectionCategory.FineTargetEnd, fineRecord.targetEnd));
        fields.Add(valueFields.Status(InspectionCategory.PaymentValidityStatus, fineRecord.status));
    }

    private void AddDeparturePermitValues(List<InspectionFieldSO> fields, SearchValueFields valueFields)
    {
        if (departurePermit.purpose == PermitPurposeType.None)
            return;

        fields.Add(valueFields.LocalKey(InspectionCategory.DeparturePermitPurpose, departurePermit.purpose.ToString()));
        fields.Add(destinationPort);
        fields.Add(valueFields.Date(InspectionCategory.DeparturePermitStart, departurePermit.startDate));
        fields.Add(valueFields.Date(InspectionCategory.DeparturePermitEnd, departurePermit.endDate));
        fields.Add(valueFields.Date(InspectionCategory.DeparturePermitReturn, departurePermit.returnDate));
        fields.Add(valueFields.Status(InspectionCategory.DeparturePermitStatus, departurePermit.status));
        fields.Add(valueFields.Department(InspectionCategory.IssuingDepartment, departureIssuingDepartment));
    }

    private void AddGuaranteeValues(List<InspectionFieldSO> fields, SearchValueFields valueFields)
    {
        if (guaranteeRecord.relation == GuaranteeRelationType.None)
            return;

        fields.Add(valueFields.Text(InspectionCategory.GuarantorIDNumber, guaranteeRecord.guarantorIdNumber));
        fields.Add(valueFields.LocalKey(InspectionCategory.GuaranteeRelationship, guaranteeRecord.relation.ToString()));
        fields.Add(valueFields.LocalKey(InspectionCategory.GuaranteePurpose, guaranteeRecord.purpose.ToString()));
        fields.Add(valueFields.Date(InspectionCategory.GuaranteeExpectedReturn, guaranteeRecord.returnDate));
        fields.Add(valueFields.Date(InspectionCategory.GuaranteeExpiryDate, guaranteeRecord.expireDate));
        fields.Add(valueFields.Status(InspectionCategory.GuaranteeStatus, guaranteeRecord.status));
    }

    private static T Pick<T>(T searchField, T documentField) where T : Object
    {
        if (searchField != null)
            return searchField;

        return documentField;
    }

    private IDNumberFieldSO GetWeaponPermitNumber(WeaponPermitData weaponPermit)
    {
        if (weaponPermit == null)
            return weaponPermitNumber;

        return Pick(weaponPermitNumber, weaponPermit.weaponPermitNumber);
    }

    private IDNumberFieldSO GetPermitNumber(WeaponPermitData weaponPermit)
    {
        return Pick(GetWeaponPermitNumber(weaponPermit), exportPermitNumber);
    }

    public void CollectMismatches(NPCDocumentInventory documents, List<string> errors)
    {
        CollectIDCardMismatches(documents.idCard, errors);
        CollectBoatTicketMismatches(documents.boatTicket, errors);
        CollectDispatchOrderMismatches(documents.dispatchOrder, errors);
        CollectWeaponPermitMismatches(documents.weaponPermit, errors);
        CollectEntryPermitMismatches(documents.entryPermit, errors);
        AddIfNotValid(errors, exportPermitStatus);
        AddIfNotValid(errors, InspectionCategory.DeparturePermitStatus, departurePermit.status);
        AddIfNotValid(errors, InspectionCategory.GuaranteeStatus, guaranteeRecord.status);

        if (documents.weaponPermit != null)
            AddIfDifferent(errors, weaponOwnerNumber, documents.idCard.idNumber);
    }

    public List<InspectionFieldSO> GetSearchFields(string tab, NPCDocumentInventory documents, GenderFieldSO realGender) => tab switch
    {
        SearchTab.NPC_INFO_PROFILE => new List<InspectionFieldSO> { Pick(npcName, documents.idCard.npcName), Pick(origin, documents.idCard.origin), realGender, Pick(birthDate, documents.idCard.birthDate), Pick(isBeliever, documents.idCard.isBeliever) },
        SearchTab.NPC_INFO_FAMILY => new List<InspectionFieldSO>(),
        SearchTab.NPC_INFO_ARRIVAL when documents.entryPermit == null => new List<InspectionFieldSO>(),
        SearchTab.NPC_INFO_ARRIVAL => new List<InspectionFieldSO> { Pick(arrivalDate, documents.entryPermit.entryDate), Pick(arrivalPurpose, documents.entryPermit.visitPurpose), Pick(arrivalExpireDate, documents.entryPermit.expireDate), Pick(arrivalIssuer, documents.entryPermit.issuer), Pick(arrivalExtensionDate, documents.entryPermit.extensionEntryDate) },
        SearchTab.NPC_INFO_REGISTRATION => new List<InspectionFieldSO> { Pick(idCardIssuer, documents.idCard.issuer), Pick(experimentDate, documents.idCard.experimentDate), registrationValidFrom, registrationStatus, GetPermitNumber(documents.weaponPermit) },
        SearchTab.NPC_INFO_FINE => new List<InspectionFieldSO>(),
        SearchTab.DEPARTURE_TICKET => new List<InspectionFieldSO> { Pick(boatNumber, documents.boatTicket.boatNumber), documents.idCard.idNumber, Pick(boardingDate, documents.boatTicket.boardingDate), Pick(issueDate, documents.boatTicket.issueDate), Pick(boatName, documents.boatTicket.boatName), destinationPort, Pick(issuerField, documents.boatTicket.issuer) },
        SearchTab.DEPARTURE_DISPATCH when documents.dispatchOrder == null => new List<InspectionFieldSO>(),
        SearchTab.DEPARTURE_DISPATCH => new List<InspectionFieldSO> { Pick(dispatchOrderType, documents.dispatchOrder.dispatchOrderType), Pick(dispatchOrderPlace, documents.dispatchOrder.dispatchOrderPlace), Pick(dispatchOrderStart, documents.dispatchOrder.dispatchOrderStart), Pick(dispatchOrderEnd, documents.dispatchOrder.dispatchOrderEnd), Pick(dispatchOrderIssuer, documents.dispatchOrder.issuer), dispatchApprovalStatus },
        SearchTab.DEPARTURE_PERMIT => new List<InspectionFieldSO>(),
        SearchTab.DEPARTURE_GUARANTEE => new List<InspectionFieldSO>(),
        SearchTab.ITEM_WEAPON when documents.weaponPermit == null => new List<InspectionFieldSO>(),
        SearchTab.ITEM_WEAPON => new List<InspectionFieldSO> { Pick(itemIdNumber, documents.weaponPermit.itemIdNumber), Pick(weaponOwnerNumber, documents.idCard.idNumber), Pick(weaponStartDate, documents.weaponPermit.weaponStartDate), Pick(weaponExpireDate, documents.weaponPermit.expireDate), Pick(weaponArea, documents.weaponPermit.weaponArea), Pick(weaponType, documents.weaponPermit.weaponType), Pick(weaponIssuer, documents.weaponPermit.issuer) },
        SearchTab.ITEM_EXPORT when exportPermitNumber == null => new List<InspectionFieldSO>(),
        SearchTab.ITEM_EXPORT => new List<InspectionFieldSO> { exportItem, exportQuantity, exportStartDate, exportEndDate, exportPackageNumber, exportPermitStatus },
        _ => throw new System.ArgumentOutOfRangeException(nameof(tab), tab, null)
    };

    public void AddSearchValues(string tab, List<InspectionFieldSO> fields, SearchValueFields valueFields)
    {
        switch (tab)
        {
            case SearchTab.NPC_INFO_REGISTRATION:
                fields.Add(valueFields.Date(InspectionCategory.StatusChangeDate, registrationStatusChangeDate));
                break;
            case SearchTab.NPC_INFO_FAMILY:
                AddFamilyValues(fields, valueFields);
                break;
            case SearchTab.NPC_INFO_FINE:
                AddFineValues(fields, valueFields);
                break;
            case SearchTab.DEPARTURE_DISPATCH:
                fields.Add(valueFields.LocalKey(InspectionCategory.DispatchWork, dispatchWork.ToString()));
                break;
            case SearchTab.DEPARTURE_PERMIT:
                AddDeparturePermitValues(fields, valueFields);
                break;
            case SearchTab.DEPARTURE_GUARANTEE:
                AddGuaranteeValues(fields, valueFields);
                break;
            case SearchTab.ITEM_EXPORT:
                fields.Add(valueFields.Department(InspectionCategory.IssuingDepartment, exportIssuingDepartment));
                break;
        }
    }
}