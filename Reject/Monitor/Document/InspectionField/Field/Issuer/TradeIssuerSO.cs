using UnityEngine;

[CreateAssetMenu(fileName = "TradeIssuerSO", menuName = MenuNameHelper.INSPECTION_DATA + "/Issuer/Dispatch/TradeIssuerSO")]
public class TradeIssuerSO : DispatchOrderIssuerSO
{
    private const string KEY = "TRADECENTER";
    protected override string Key => KEY;
}