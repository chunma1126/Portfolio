using UnityEngine;

[CreateAssetMenu(fileName = "EntryPermitIssuer", menuName = MenuNameHelper.INSPECTION_DATA + "/Issuer/EntryPermitIssuer")]
public class EntryPermitIssuerSO : IssuerFieldSO
{
    private const string KEY = "PORTADMINISTRATION";

    protected override string Key => KEY;
}
