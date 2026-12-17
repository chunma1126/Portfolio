using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using System;

[CreateAssetMenu(fileName = "WeaponPermitData", menuName = MenuNameHelper.DOCUMENT + "/WeaponPermitData")]
public class WeaponPermitData : ScriptableObject, IGetFieldDataList
{
    [Header(nameof(DocumentLevel.Level1))]
    public StringFieldSO npcName;
    public WeaponTypeFieldSO weaponType;
    public DateFieldSO weaponStartDate;
    public ExpireDateFieldSO expireDate;
    
    [Header(nameof(DocumentLevel.Level2))]
    [FormerlySerializedAs("weaponIDNumber")] public IDNumberFieldSO itemIdNumber;
    public IDNumberFieldSO weaponPermitNumber;

    [Header(nameof(DocumentLevel.Level3))]
    public WeaponAreaFieldSO weaponArea;
    public WeaponPermitIssuerSO issuer;
    
    public List<InspectionFieldSO> GetInspectionFieldList(DocumentLevel level) => level switch
    {
        DocumentLevel.Level1 => new List<InspectionFieldSO>{npcName,weaponType,weaponStartDate,expireDate},
        DocumentLevel.Level2 => new List<InspectionFieldSO>{npcName,weaponType,weaponStartDate,expireDate,itemIdNumber,weaponPermitNumber},
        DocumentLevel.Level3 => new List<InspectionFieldSO>{npcName,weaponType,weaponStartDate,expireDate,itemIdNumber,weaponPermitNumber,weaponArea,issuer,issuer},
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, null)
    };
}