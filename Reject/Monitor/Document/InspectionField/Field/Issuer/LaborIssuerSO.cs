using UnityEngine;

[CreateAssetMenu(fileName = "LaborIssuerSO", menuName = MenuNameHelper.INSPECTION_DATA + "/Issuer/Dispatch/LaborIssuerSO")]
public class LaborIssuerSO : DispatchOrderIssuerSO
{
    private const string KEY = "LABOR";
    protected override string Key => KEY;
}