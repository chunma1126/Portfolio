using UnityEngine;

[CreateAssetMenu(fileName = "WeaponPermitIssuer", menuName = MenuNameHelper.INSPECTION_DATA + "/Issuer/WeaponPermitIssuer")]
public class WeaponPermitIssuerSO : IssuerFieldSO
{
    private const string KEY = "WEAPONPERMITBUREAU";

    protected override string Key => KEY;
}
