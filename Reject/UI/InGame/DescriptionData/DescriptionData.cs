using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using UnityEngine;

[CreateAssetMenu(fileName = "DescriptionData", menuName = MenuNameHelper.DESCRIPTION + "/DescriptionData")]
public class DescriptionData : ScriptableObject, IDialogueContent
{
    private const char SENTENCE_SEPARATOR = '|';
        
    private string[] cachedSentences;
    
    public LocalizedString descriptionLocalizedString;
    public string this[int index] => cachedSentences[index];
    public int Length => cachedSentences.Length;
        
    private void OnEnable()
    {
        if (descriptionLocalizedString == null) return;
        descriptionLocalizedString.StringChanged += HandleStringChanged;
    }

    private void OnDisable()
    {
        if (descriptionLocalizedString == null) return;
        descriptionLocalizedString.StringChanged -= HandleStringChanged;
    }

    private void HandleStringChanged(string value)
    {
        cachedSentences = value.Split(SENTENCE_SEPARATOR);
    }
    
    public void SetKey(string key, string tableName = Local.NPC_DESCRIPTION_TABLE)
    {
        if (descriptionLocalizedString != null)
            descriptionLocalizedString.StringChanged -= HandleStringChanged;

        descriptionLocalizedString = new LocalizedString(tableName, key);
        descriptionLocalizedString.StringChanged += HandleStringChanged;
    }
    
    public string GetKeyName()
    {
        var table = LocalizationSettings.StringDatabase.GetTable(descriptionLocalizedString.TableReference);
        if (table == null)
            return null;
        var entry = table.SharedData.GetEntryFromReference(descriptionLocalizedString.TableEntryReference);
        return entry.Key;
    }
}