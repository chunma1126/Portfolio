using UnityEngine;

[CreateAssetMenu(fileName = "BoatTicketIssuer", menuName = MenuNameHelper.INSPECTION_DATA + "/Issuer/BoatTicketIssuer")]
public class BoatTicketIssuerSO : IssuerFieldSO
{
    private const string KEY = "PORTTICKETOFFICE";

    protected override string Key => KEY;
}
