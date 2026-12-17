using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "BoatTicketData", menuName = MenuNameHelper.DOCUMENT + "/BoatTicketData")]
public class BoatTicketData : ScriptableObject, IGetFieldDataList
{
    [SerializeField] private bool isWillingToPayFine;
    
    [Header(nameof(DocumentLevel.Level1))]
    public StringFieldSO npcName;
    public DateFieldSO boardingDate;
    public DateFieldSO issueDate;
    
    [Header(nameof(DocumentLevel.Level2))]
    public StringFieldSO boatName;
    public BoatTicketIssuerSO issuer;
    public IDNumberFieldSO boatNumber;

    [NonSerialized] public DestinationPortFieldSO destinationPort;
        
    public bool IsWillingToPayFine
    {
        get => isWillingToPayFine;
        set => isWillingToPayFine = value;
    }
        
    public List<InspectionFieldSO> GetInspectionFieldList(DocumentLevel level) => level switch
    {
        DocumentLevel.Level1 => new List<InspectionFieldSO> { npcName, boardingDate, issueDate },
        DocumentLevel.Level2 => new List<InspectionFieldSO> { npcName, boardingDate, issueDate,boatName,issuer,boatNumber,issuer },
        DocumentLevel.Level3 => new List<InspectionFieldSO> { npcName, boardingDate, issueDate,boatName,issuer,boatNumber,issuer },
        _ => throw  new ArgumentOutOfRangeException(nameof(level), level, null)
    };
}