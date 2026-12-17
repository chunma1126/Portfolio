using UnityEngine.Localization.Components;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;
using System;
using Utils;

[RequireComponent(typeof(LocalizeStringEvent))]
public class CheckerText : BaseText<string>
{
    private Image background;
    private LocalizeStringEvent localizeEvent;

    [SerializeField] [Range(0f, 5f)] private float blinkDuration = 1f;
    [SerializeField] [Range(1, 20)] private int blinkCount = 4;
    [SerializeField] private float hideDelay;

    protected override void Awake()
    {
        base.Awake();
        background = GetComponent<Image>();
        background.color = background.color.CreateAlpha0Color();
        localizeEvent = GetComponent<LocalizeStringEvent>();
        localizeEvent.OnUpdateString.AddListener(HandleUpdateString);
    }

    private void OnDestroy()
    {
        localizeEvent.OnUpdateString.RemoveListener(HandleUpdateString);
    }

    protected override string Format(string data) => data;

    private void HandleUpdateString(string value)
    {
        Display(value);
        background.rectTransform.sizeDelta = text.GetPreferredValues();
    }

    private void SetTextAlpha(float a)
    {
        Color c = text.color;
        c.a = a;
        text.color = c;
    }

    public override void SetText(string key)
    {
        localizeEvent.StringReference.SetReference(Local.MONITOR_CANVAS_TABLE, key);
    }

    public void SetColor(Color color) => text.color = color;

    public void Blink(Action onComplete = null)
    {
        background.color = background.color.CreateAlpha1Color();

        int steps = Mathf.Max(blinkCount * 2, 2);
        float stepTime = blinkDuration / steps;

        Sequence seq = DOTween.Sequence();
        for (int i = 0; i < steps; i++)
        {
            float from = (i % 2 == 0) ? 1f : 0f;
            float to = (i % 2 == 0) ? 0f : 1f;
            seq.Append(DOVirtual.Float(from, to, stepTime, SetTextAlpha));
        }

        seq.AppendInterval(hideDelay);
        if (onComplete != null)
        {
            seq.OnComplete(onComplete.Invoke);
        }
        seq.SetLink(gameObject);
    }
}
