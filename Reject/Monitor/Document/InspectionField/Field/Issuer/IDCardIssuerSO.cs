using UnityEngine;

[CreateAssetMenu(fileName = "IDCardIssuer", menuName = MenuNameHelper.INSPECTION_DATA + "/Issuer/IDCardIssuer")]
public class IDCardIssuerSO : IssuerFieldSO
{
    private const string KEY = "CIVILREGISTRY";

    protected override string Key => KEY;
}
