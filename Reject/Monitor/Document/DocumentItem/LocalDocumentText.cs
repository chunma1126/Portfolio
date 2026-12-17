using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LocalDocumentText : DocumentText
{
    private InspectionFieldSO currentData;

    protected override void Awake()
    {
        base.Awake();
        LocalizationSettings.SelectedLocaleChanged += HandleLocaleChanged;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -= HandleLocaleChanged;
    }

    private void HandleLocaleChanged(Locale locale)
    {
        if (currentData == null)
            return;

        ForceSetText(Format(currentData));
    }

    protected override string Format(InspectionFieldSO data)
    {
        if (data == null)
            return string.Empty;
        string local = LocalizationSettings.StringDatabase.GetLocalizedString(Local.DOCUMENT_TABLE,data.ValueString.ToUpper());
        return local;
    }

    protected override void ClearText()
    {
        currentData = null;
        base.ClearText();
    }

    public override void SetText(InspectionFieldSO data)
    {
        currentData = data;
        base.SetText(data);
    }
}
