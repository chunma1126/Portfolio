using UnityEngine;
using DG.Tweening;
using TMPro;
using Utils;

public class FaxMachinePaper : MonoBehaviour,IUseable
{
    private TextMeshPro[] textList;
    private UseableProbFocus useableProbFocus;
    
    [SerializeField] private Transform textParent;
    [SerializeField] private float textFadeDuration;
    
    public bool CanUse => true; 
    
    private void Awake()
    {
        useableProbFocus = GetComponent<UseableProbFocus>();
        textList = textParent.GetComponentsInChildren<TextMeshPro>();

        ClearText();
    }

    private void ClearText()
    {
        foreach (var item in textList)
            item.color = item.color.CreateAlpha0Color();
    }

    public void Use()
    {
        useableProbFocus.Enter();

        foreach (var text in textList)
            text.DOFade(1,textFadeDuration).SetLink(gameObject);
    }
    
    public void Cancel()
    {
        useableProbFocus.Exit();
        ClearText();
    }
}