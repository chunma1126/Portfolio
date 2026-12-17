using Cysharp.Text;
using UnityEngine;
using TMPro;

public class TextAutoResizer : MonoBehaviour,IRectTransform
{
    private RectTransform rectTransform;
        
    [SerializeField] protected TextMeshProUGUI text;
    [SerializeField] private bool isAuto = false;

    public RectTransform RectTransform
    {
        get
        {
            rectTransform ??= transform as RectTransform;
            return rectTransform;
        }
    }

    private void Awake()
    {
        text ??= GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        if(isAuto)
            SetResizer(text.text);
    }
    
    public virtual void SetResizer(string str)
    {
        if(text == null)
            text = GetComponent<TextMeshProUGUI>();
        
        text.ForceMeshUpdate();
        Vector2 size = text.GetPreferredValues(str);
        RectTransform.sizeDelta = size;
    }
    
    public void SetResizer(Utf8ValueStringBuilder str)
    {
        SetResizer(str.ToString());
    }
}