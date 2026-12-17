using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class ControlGuideItem : MonoBehaviour
{
    private TextAutoResizer textAutoResizer;
    private LocalizedString currentControlName;
    [SerializeField] private Image controlGuideImage;
    [SerializeField] private TextMeshProUGUI controlGuideText;

    private void Awake()
    {
        textAutoResizer = GetComponentInChildren<TextAutoResizer>();
    }

    private void OnDisable()
    {
        UnbindControlName();
    }

    private void UnbindControlName()
    {
        if (currentControlName == null)
            return;

        currentControlName.StringChanged -= HandleControlNameChanged;
        currentControlName = null;
    }

    private void HandleControlNameChanged(string controlName)
    {
        controlGuideText.SetText(controlName);
        textAutoResizer.SetResizer(controlName);

        LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
        LayoutRebuilder.ForceRebuildLayoutImmediate(transform.parent as RectTransform);
    }

    public void SetData(ControlGuideData controlGuideData)
    {
        UnbindControlName();
        controlGuideImage.sprite = controlGuideData.controlSprite;

        currentControlName = controlGuideData.localizedControlName;
        currentControlName.StringChanged += HandleControlNameChanged;
    }
}
