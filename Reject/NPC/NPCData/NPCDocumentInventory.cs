using System.Collections.Generic;
using System;

[Serializable]
public struct NPCDocumentInventory
{
    public IDCardData idCard;
    public DispatchOrderData dispatchOrder;
    public EntryPermitData entryPermit;
    public BoatTicketData boatTicket;
    public WeaponPermitData weaponPermit;

    public bool HasDocument(DocumentType documentType)
    {
        return documentType switch
        {
            DocumentType.IDCard => idCard != null,
            DocumentType.BoatTicket => boatTicket != null,
            DocumentType.EntryPermit => entryPermit != null,
            DocumentType.DispatchOrder => dispatchOrder != null,
            DocumentType.WeaponPermit => weaponPermit != null,
            _ => throw new ArgumentOutOfRangeException(nameof(documentType), documentType, null)
        };
    }
    
    public InspectionFieldSO GetDocumentData(InspectionCategory inspectionCategory)
    {
        return inspectionCategory switch
        {
            InspectionCategory.Face => idCard.faceSeed,
            _ => null
        };
    }
    
    public InspectionFieldSO GetData(InspectionCategory inspectionCategory)
    {
        InspectionFieldSO field = null;
        switch (inspectionCategory)
        {
            case InspectionCategory.Face: field = null; // NPC 실측 얼굴은 NPCData.faceSeed — NPCData.GetData가 처리
                break;
            case InspectionCategory.Name : field = idCard.npcName;
                break;
            case InspectionCategory.BirthDate: field = idCard.birthDate;
                break;
            case InspectionCategory.Gender:field = idCard.gender;
                break;
            case InspectionCategory.Believer: field = idCard.isBeliever;
                break;
            case InspectionCategory.Origin: field = idCard.origin;
                break;
            case InspectionCategory.IDNumber: field = idCard.idNumber;
                break;
            case InspectionCategory.ExperimentDate: field = idCard.experimentDate;
                break;
            case InspectionCategory.Issuer: field = idCard.issuer;
                break;
            case InspectionCategory.ExpiryDate: field = entryPermit == null ? null : entryPermit.expireDate;
                break;
            case InspectionCategory.VisitPurpose: field = entryPermit == null ? null : entryPermit.visitPurpose;
                break;
            case InspectionCategory.EntryDate: field = entryPermit == null ? null : entryPermit.entryDate;
                break;
            case InspectionCategory.ExtensionEntryDate: field = entryPermit == null ? null : entryPermit.extensionEntryDate;
                break;
            case InspectionCategory.WeaponType: field = weaponPermit == null ? null : weaponPermit.weaponType;
                break;
            case InspectionCategory.WeaponIDNumber: field = weaponPermit == null ? null : weaponPermit.itemIdNumber;
                break;
            case InspectionCategory.WeaponPermitNumber: field = weaponPermit == null ? null : weaponPermit.weaponPermitNumber;
                break;
            case InspectionCategory.WeaponStartDate: field = weaponPermit == null ? null : weaponPermit.weaponStartDate;
                break;
            case InspectionCategory.WeaponArea: field = weaponPermit == null ? null : weaponPermit.weaponArea;
                break;
            case InspectionCategory.BoardingDate: field = boatTicket == null ? null : boatTicket.boardingDate;
                break;
            case InspectionCategory.IssueDate: field = boatTicket == null ? null : boatTicket.issueDate;
                break;
            case InspectionCategory.BoatName: field = boatTicket == null ? null : boatTicket.boatName;
                break;
            case InspectionCategory.BoatNumber: field = boatTicket == null ? null : boatTicket.boatNumber;
                break;
            case InspectionCategory.DestinationPort: field = boatTicket == null ? null : boatTicket.destinationPort;
                break;
            case InspectionCategory.Symbol: field = dispatchOrder == null ? null : dispatchOrder.dispatchOrderStamp;
                break;
            case InspectionCategory.DispatchDate: field = dispatchOrder == null ? null : dispatchOrder.dispatchOrderStart;
                break;
            case InspectionCategory.DispatchEndDate: field = dispatchOrder == null ? null : dispatchOrder.dispatchOrderEnd;
                break;
            case InspectionCategory.DispatchOrderType: field = dispatchOrder == null ? null : dispatchOrder.dispatchOrderType;
                break;
            case InspectionCategory.DispatchOrderPlace: field = dispatchOrder == null ? null : dispatchOrder.dispatchOrderPlace;
                break;
            case InspectionCategory.DispatchOrderID: field = dispatchOrder == null ? null : dispatchOrder.dispatchOrderID;
                break;
            case InspectionCategory.None: field = null;
                break;
            case InspectionCategory.Item: field = null;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(inspectionCategory), inspectionCategory, null);
        }
        
        return field;
    }
}