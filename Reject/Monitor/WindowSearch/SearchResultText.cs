using Cysharp.Text;
using UnityEngine;
using UnityEngine.Localization.Components;

public class SearchResultText : LocalDocumentText
{
    private const string LABEL_KEY_PREFIX = "SEARCH_LABEL_";

    [SerializeField] private LocalizeStringEvent labelText;

    protected override void ClearText()
    {
        labelText.gameObject.SetActive(false);
        base.ClearText();
    }

    protected override string Format(InspectionFieldSO data)
    {
        if (data is GenderFieldSO or OriginFieldSO or BooleanFieldSO or VisitTypeFieldSO or IssuerFieldSO or DispatchOrderTypeFieldSO or DispatchOrderPlaceFieldSO or DestinationPortFieldSO or PermitStatusFieldSO or ExportItemFieldSO or WeaponTypeFieldSO or IssuingDepartmentFieldSO or LocalKeyFieldSO or { Category: InspectionCategory.BoatName })
            return base.Format(data);

        return data == null ? string.Empty : data.ValueString;
    }

    public override void SetText(InspectionFieldSO data)
    {
        base.SetText(data);
        if (data == null)
            return;

        labelText.gameObject.SetActive(true);
        labelText.SetEntry(ZString.Concat(LABEL_KEY_PREFIX, data.Category.ToString().ToUpper()));
    }
}
