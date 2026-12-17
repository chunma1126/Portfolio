using UnityEngine;
using TMPro;

public class MaxTextAutoResizer : TextAutoResizer
{
    private const float MAX_MARGIN = 32767f; 

    [SerializeField] private Vector2 maxSize;

        
    public override void SetResizer(string str)
    {
        if(text == null)
            text = GetComponent<TextMeshProUGUI>();
                               
        float width = Mathf.Min(text.GetPreferredValues(str).x, maxSize.x);
        float height = Mathf.Min(text.GetPreferredValues(str, width, MAX_MARGIN).y, maxSize.y);
        RectTransform.sizeDelta = new Vector2(width, height);
    }
}