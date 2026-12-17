using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IDCardData",menuName = MenuNameHelper.DOCUMENT + "/IDCardData")]
public class IDCardData : ScriptableObject,IGetFieldDataList
{
    [Header(nameof(DocumentLevel.Level1))]
    public IntFieldSO faceSeed;
    public StringFieldSO npcName;
    public GenderFieldSO gender;
    public DateFieldSO birthDate;
    public BooleanFieldSO isBeliever;
    public OriginFieldSO origin;
    public IDNumberFieldSO idNumber;

    [Header(nameof(DocumentLevel.Level3))]
    public DateFieldSO experimentDate;
    public IDCardIssuerSO issuer;
    
    public List<InspectionFieldSO> GetInspectionFieldList(DocumentLevel level) => level switch
    {
        DocumentLevel.Level1 => new List<InspectionFieldSO> {faceSeed, npcName, gender, birthDate, isBeliever, origin,idNumber},
        DocumentLevel.Level2 => new List<InspectionFieldSO> {faceSeed, npcName, gender, birthDate, isBeliever, origin,idNumber},
        DocumentLevel.Level3 => new List<InspectionFieldSO> {faceSeed, npcName, gender, birthDate, isBeliever, origin,idNumber,experimentDate,issuer,issuer},
        _ => throw  new ArgumentOutOfRangeException(nameof(level), level, null)
    };
}