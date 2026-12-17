using UnityEngine;

[CreateAssetMenu(fileName = "IntelligenceIssuerSO", menuName = MenuNameHelper.INSPECTION_DATA + "/Issuer/Dispatch/IntelligenceIssuerSO")]
public class IntelligenceIssuerSO :DispatchOrderIssuerSO
{
    private const string KEY = "INTELLIGENCE";
    protected override string Key => KEY;
}