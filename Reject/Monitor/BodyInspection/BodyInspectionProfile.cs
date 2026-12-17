using UnityEngine.Localization.SmartFormat.PersistentVariables;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine;
using TMPro;

public class BodyInspectionProfile : MonoBehaviour
{
    private const string COUNT_VARIABLE = "count";

    private readonly IntVariable itemCount = new IntVariable();

    [SerializeField] private TextMeshProUGUI genderText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private LocalizeStringEvent itemCountText;

    private void Awake()
    {
        itemCountText.StringReference.Add(COUNT_VARIABLE, itemCount);
    }

    public void Init(NPCData data)
    {
        genderText.SetText(LocalizationSettings.StringDatabase.GetLocalizedString(Local.DOCUMENT_TABLE, data.realGender.ValueString.ToUpper()));
        nameText.SetText(data.npcDocumentInventory.GetData(InspectionCategory.Name).ValueString);
        SetItemCount(0);
    }

    public void SetItemCount(int count)
    {
        itemCount.Value = count;
    }
}
