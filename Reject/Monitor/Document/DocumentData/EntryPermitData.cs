using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EntryPermitData", menuName = MenuNameHelper.DOCUMENT + "/EntryPermitData")]
public class EntryPermitData : ScriptableObject,IGetFieldDataList
{
    [Header(nameof(DocumentLevel.Level1))]
    public StringFieldSO npcName;
    public ExpireDateFieldSO expireDate;
    public VisitTypeFieldSO visitPurpose;
    
    [Header(nameof(DocumentLevel.Level2))]
    public DateFieldSO entryDate;
    public EntryPermitIssuerSO issuer;
    
    [Header(nameof(DocumentLevel.Level3))]
    public IDNumberFieldSO idNumber;
    public DateFieldSO extensionEntryDate;
    //TODO : 참조?
    
    public List<InspectionFieldSO> GetInspectionFieldList(DocumentLevel level) => level switch
    {
        DocumentLevel.Level1 => new List<InspectionFieldSO> { npcName, visitPurpose,expireDate },
        DocumentLevel.Level2 => new List<InspectionFieldSO> { npcName, visitPurpose,entryDate,expireDate,issuer,issuer },
        DocumentLevel.Level3 => new List<InspectionFieldSO> { npcName, visitPurpose,entryDate,idNumber,expireDate,issuer,extensionEntryDate,issuer },
        _ => throw  new ArgumentOutOfRangeException(nameof(level), level, null)
    };
}