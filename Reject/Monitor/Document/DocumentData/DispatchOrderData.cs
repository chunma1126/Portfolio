using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "DispatchOrderData", menuName = MenuNameHelper.DOCUMENT + "/DispatchOrderData")]
public class DispatchOrderData : ScriptableObject,IGetFieldDataList
{
    [Header(nameof(DocumentLevel.Level1))]
    public StringFieldSO npcName;
    public DispatchOrderTypeFieldSO dispatchOrderType;
    public DateFieldSO dispatchOrderStart;
    public ExpireDateFieldSO dispatchOrderEnd;
    public DispatchOrderIssuerSO issuer;

    [Header(nameof(DocumentLevel.Level2))]
    public DispatchOrderPlaceFieldSO dispatchOrderPlace;
    public DispatchOrderSymbolSO dispatchOrderStamp;
        
    [Header(nameof(DocumentLevel.Level3))]
    public IDNumberFieldSO dispatchOrderID;

    public List<InspectionFieldSO> GetInspectionFieldList(DocumentLevel level) => level switch
    {
        DocumentLevel.Level1 => new List<InspectionFieldSO> { npcName, dispatchOrderType,dispatchOrderStart,dispatchOrderEnd,issuer },
        DocumentLevel.Level2 => new List<InspectionFieldSO> { npcName, dispatchOrderType,dispatchOrderStart,dispatchOrderEnd,dispatchOrderPlace,issuer,issuer },
        DocumentLevel.Level3 => new List<InspectionFieldSO> { npcName, dispatchOrderType,dispatchOrderStart,dispatchOrderEnd,dispatchOrderPlace,issuer,dispatchOrderID,issuer },
        _ => throw  new ArgumentOutOfRangeException(nameof(level), level, null)
    };
}