using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
using System;

public class BodyInspectionPointBlinker : MonoBehaviour
{
    private readonly Image[] IMAGES = new Image[Enum.GetValues(typeof(NPCItemPosition)).Length];
    
    [Space] 
    [SerializeField] private Vector2 blinkRange;
    [Range(0,1)] [SerializeField] private float blinkDelay;
    [Range(0,1)] [SerializeField] private float blinkDuration;
    
    private void Awake()
    {
        int index = 0;
        foreach (var item in GetComponentsInChildren<BodyInspectionPoint>())
        {
            IMAGES[index++] = item.GetComponent<Image>();
        }
    }
    
    private void OnEnable()
    {
        Blink();
    }
    
    private void Blink()
    {
        Sequence sequence = DOTween.Sequence();
        AppendFade(sequence, blinkRange.x);
        sequence.AppendInterval(blinkDelay);
        AppendFade(sequence, blinkRange.y);
        sequence.SetLoops(-1).SetLink(gameObject, LinkBehaviour.KillOnDisable);
    }
    
    private void AppendFade(Sequence sequence, float value)
    {
        sequence.Append(IMAGES[0].DOFade(value, blinkDuration));
        for (int i = 1; i < IMAGES.Length; i++)
        {
            sequence.Join(IMAGES[i].DOFade(value, blinkDuration));
        }
    }
}