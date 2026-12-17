using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
using System;
using TMPro;

public class MonitorDialogueQuestionButton : MonitorButton
{
    private Action<bool> OnClickEvent;
    private Tween timerTween;
    
    [SerializeField] private Image mainImage;
    [Space]
    [SerializeField] private Image timeImage;
    [SerializeField] private TextMeshProUGUI timeText;
    [Space]
    [SerializeField] private Color inactiveColor;

    private void Start()
    {
        SetActive(false);
    }

    private void SetActive(bool active)
    {
        mainImage.color =  active ? Color.white : inactiveColor; 
        timeImage.gameObject.SetActive(active);
        timeText.gameObject.SetActive(active);
    }
    
    protected override void OnClick()
    {
        if (timerTween == null || !timerTween.IsActive())
            return;
                
        timerTween.Kill();
        OnClickEvent?.Invoke(true);
        
        SetActive(false);
    }

    public void Play(float autoQuestionDelay, Action<bool> callback)
    {
        SetActive(true);
        
        OnClickEvent = callback;
        timerTween?.Kill();
        timerTween = DOVirtual.Float(autoQuestionDelay, 0f, autoQuestionDelay, remainTime =>
            {
                timeImage.fillAmount = remainTime / autoQuestionDelay;
                timeText.text = Mathf.CeilToInt(remainTime).ToString();
            })
            .SetEase(Ease.Linear)
            .SetLink(gameObject)
            .OnComplete(OnClick);
    }
}
