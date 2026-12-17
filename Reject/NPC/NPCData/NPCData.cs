using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(fileName = "NPCData",menuName = MenuNameHelper.NPC + "/NPCData")]
public class NPCData : ScriptableObject
{
    public int npcID;
    
    public NPCAppearanceSO appearance;
    public IntFieldSO faceSeed;
    public GenderFieldSO realGender;
    public GenderFieldSO lookGender;
    public VisitPurposeType visitPurpose;
    
    public NPCDialogueInfo npcDialogueInfo;
    public NPCDocumentInventory npcDocumentInventory;
    public NPCItemInventory npcItemInventory;
    
    public NPCSearchInfo npcSearchInfo;
    public NPCPermitPaper npcPermitPaper;

    private List<string> CollectErrors(DateFieldSO today, bool isExpiryWaived, HashSet<string> rebuttedInquiries)
    {
        var errors = new List<string>();
        IDCardData idCard = npcDocumentInventory.idCard;
        BoatTicketData boatTicket = npcDocumentInventory.boatTicket;
        DispatchOrderData dispatchOrder = npcDocumentInventory.dispatchOrder;
        EntryPermitData entryPermit = npcDocumentInventory.entryPermit;
        WeaponPermitData weaponPermit = npcDocumentInventory.weaponPermit;

        if (!faceSeed.IsSameValue(idCard.faceSeed) && !IsWaived(InspectionCategory.Face))
            errors.Add($"얼굴 - NPC: {faceSeed.Value} / IDCard: {idCard.faceSeed.Value}");

        if (!realGender.IsSameValue(idCard.gender) && !IsWaived(InspectionCategory.Gender))
            errors.Add($"성별 - NPC: {realGender.Value} / IDCard: {idCard.gender.Value}");

        if (idCard.birthDate.DateValue >= today.DateValue && !IsWaived(InspectionCategory.BirthDate))
        {
            errors.Add("생년월일 불일치");
        }

        if (boatTicket != null)
        {
            if (idCard.npcName.Value != boatTicket.npcName.Value && !IsWaived(InspectionCategory.Name))
                errors.Add($"이름 - IDCard: {idCard.npcName.Value} / BoatTicket: {boatTicket.npcName.Value}");
            if (boatTicket.boardingDate.DateValue != today.DateValue && !IsWaived(InspectionCategory.BoardingDate) && !isExpiryWaived)
                errors.Add($"탑승 날짜 - BoatTicket: {boatTicket.boardingDate.ValueString} / Today: {today.ValueString}");
        }

        if (dispatchOrder != null)
        {
            if (idCard.npcName.Value != dispatchOrder.npcName.Value && !IsWaived(InspectionCategory.Name))
                errors.Add($"이름 - IDCard: {idCard.npcName.Value} / DispatchOrder: {dispatchOrder.npcName.Value}");
            if (dispatchOrder.dispatchOrderStart.DateValue != today.DateValue && !IsWaived(InspectionCategory.DispatchDate))
                errors.Add($"파견 기간 - DispatchOrder: {dispatchOrder.dispatchOrderStart.ValueString} / Today: {today.ValueString}");
        }

        if (entryPermit != null)
        {
            if (idCard.npcName.Value != entryPermit.npcName.Value && !IsWaived(InspectionCategory.Name))
                errors.Add($"이름 - IDCard: {idCard.npcName.Value} / EntryPermit: {entryPermit.npcName.Value}");
            if (entryPermit.visitPurpose.Value != visitPurpose && !IsWaived(InspectionCategory.VisitPurpose))
                errors.Add($"방문 목적 - NPC: {visitPurpose} / EntryPermit: {entryPermit.visitPurpose.Value}");
            bool isExpired = entryPermit.expireDate.DateValue < today.DateValue;
            if (isExpired && !isExpiryWaived)
                errors.Add($"유효기간 {(today.DateValue - entryPermit.expireDate.DateValue).Days}일 지남!");
        }

        if (weaponPermit != null)
        {
            if (idCard.npcName.Value != weaponPermit.npcName.Value && !IsWaived(InspectionCategory.Name))
                errors.Add($"이름 - IDCard: {idCard.npcName.Value} / WeaponPermit: {weaponPermit.npcName.Value}");
            if (weaponPermit.expireDate.DateValue < today.DateValue)
                errors.Add($"무기 허가 만료 - WeaponPermit: {weaponPermit.expireDate.ValueString} / Today: {today.ValueString}");
        }

        npcSearchInfo.CollectMismatches(npcDocumentInventory, errors);
        npcPermitPaper.CollectMismatches(npcSearchInfo, errors);

        return errors;

        bool IsWaived(InspectionCategory category) => rebuttedInquiries.Contains(InquiryKey.Wrong(category));
    }
    
    public bool HasDocument(DocumentType documentType) => documentType switch
    {
        DocumentType.DeparturePermit => !npcPermitPaper.isDeparturePermitMissing && npcSearchInfo.departurePermit.purpose != PermitPurposeType.None,
        DocumentType.ReturnGuarantee => npcSearchInfo.guaranteeRecord.relation != GuaranteeRelationType.None,
        DocumentType.ExportPermit => npcSearchInfo.exportPermitNumber != null,
        _ => npcDocumentInventory.HasDocument(documentType)
    };

    public NPCFace CreateFace()
    {
        return NPCAppearanceRandomizer.Randomize(appearance, faceSeed.Value);
    }
    
    public NPCFace CreateIDCardFace()
    {
        if (!npcDocumentInventory.HasDocument(DocumentType.IDCard))
            return null;

        return NPCAppearanceRandomizer.Randomize(appearance, npcDocumentInventory.idCard.faceSeed.Value);
    }

    public async UniTask CreateDialogue(bool isFine = false, bool isPay = false)
    {
        npcDialogueInfo.dialogueData = await DataManager.GetNPCDescription(this, isFine, isPay);
        await DataManager.ApplySpecialNPCDescription(npcDialogueInfo.dialogueData, npcDialogueInfo.specialNPCDialogueID, npcDialogueInfo.specialNPCSpecialDialogueID, npcDialogueInfo.submitItemDialogueID);
    }

    public UniTask CreateItems()
    {
        return npcItemInventory.CreateItems();
    }

    public bool IsValid(DateFieldSO today, bool isExpiryWaived, HashSet<string> rebuttedInquiries)
    {
        var errors = CollectErrors(today, isExpiryWaived, rebuttedInquiries);
        string npcName = npcDocumentInventory.idCard.npcName.Value;
        
        if (errors.Count == 0)
        {
            Debug.Log($"[NPC : {npcName}] 모든 정보 일치");
            return true;
        }
        
        Debug.Log($"[NPC : {npcName}] 불일치 항목:\n{string.Join("\n", errors)}");
        return false;
    }
        
    public int GetOverdueDays(DateFieldSO today)
    {
        if (npcDocumentInventory.boatTicket == null)
            return 0;

        return Mathf.Abs((today.DateValue - npcDocumentInventory.boatTicket.boardingDate.DateValue).Days);
    }
    
    public bool IsWillingToPayFine()
    {
        if (npcDocumentInventory.boatTicket == null)
            return false;
        return npcDocumentInventory.boatTicket.IsWillingToPayFine;
    }

    // NPC 실측값. Face만 NPC 자체(faceSeed), 나머지는 서류 값.
    public InspectionFieldSO GetData(InspectionCategory inspectionCategory)
    {
        if (inspectionCategory == InspectionCategory.Face)
            return faceSeed;

        return npcDocumentInventory.GetData(inspectionCategory);
    }
    
    public List<InspectionFieldSO> GetSearchFields(string tab, SearchValueFields valueFields)
    {
        List<InspectionFieldSO> fields = npcSearchInfo.GetSearchFields(tab, npcDocumentInventory, realGender);
        npcSearchInfo.AddSearchValues(tab, fields, valueFields);
        return fields;
    }
}