using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Localization.Settings;
using System.Collections.Generic;
using UnityEngine.Localization;
using System.Globalization;
using UnityEngine;
using TMPro;

public class LocalizationDropdown : MonoBehaviour
{
    private readonly List<Locale> AVAILABLE_LOCALES = new List<Locale>();
    private bool isSyncing;

    [SerializeField] private TMP_Dropdown dropdown;

    private void Awake()
    {
        dropdown.onValueChanged.AddListener(HandleDropdownChanged);
        LocalizationSettings.SelectedLocaleChanged += HandleLocaleChanged;
    }

    private void Start()
    {
        AsyncOperationHandle<LocalizationSettings> handle = LocalizationSettings.InitializationOperation;
        if (handle.IsDone)
        {
            PopulateDropdown();
            return;
        }

        handle.Completed += HandleInitialized;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -= HandleLocaleChanged;
        if (dropdown != null)
            dropdown.onValueChanged.RemoveListener(HandleDropdownChanged);
    }

    private void HandleInitialized(AsyncOperationHandle<LocalizationSettings> handle)
    {
        PopulateDropdown();
    }

    private void PopulateDropdown()
    {
        AVAILABLE_LOCALES.Clear();
        // AVAILABLE_LOCALES.AddRange(LocalizationSettings.AvailableLocales.Locales);
        foreach (Locale locale in LocalizationSettings.AvailableLocales.Locales)
        {
            string code = locale.Identifier.Code;
            if (code == "ko" || code == "en")
                AVAILABLE_LOCALES.Add(locale);
        }

        List<string> options = new List<string>(AVAILABLE_LOCALES.Count);
        foreach (Locale locale in AVAILABLE_LOCALES)
            options.Add(GetLocaleDisplayName(locale));

        isSyncing = true;
        dropdown.ClearOptions();
        dropdown.AddOptions(options);

        Locale selected = LocalizationSettings.SelectedLocale;
        int selectedIndex = AVAILABLE_LOCALES.IndexOf(selected);
        if (selectedIndex < 0)
            selectedIndex = 0;

        dropdown.SetValueWithoutNotify(selectedIndex);
        dropdown.RefreshShownValue();
        isSyncing = false;
    }

    private void HandleDropdownChanged(int index)
    {
        if (isSyncing)
            return;

        if (index < 0 || index >= AVAILABLE_LOCALES.Count)
            return;

        LocalizationSettings.SelectedLocale = AVAILABLE_LOCALES[index];
    }

    private void HandleLocaleChanged(Locale locale)
    {
        int index = AVAILABLE_LOCALES.IndexOf(locale);
        if (index < 0)
            return;

        isSyncing = true;
        dropdown.SetValueWithoutNotify(index);
        isSyncing = false;
    }

    private string GetLocaleDisplayName(Locale locale)
    {
        CultureInfo cultureInfo = locale.Identifier.CultureInfo;
        if (cultureInfo == null)
            return locale.LocaleName;

        return cultureInfo.NativeName;
    }
}
