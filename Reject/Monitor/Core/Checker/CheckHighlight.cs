using UnityEngine.UI;
using UnityEngine;

public class CheckHighlight : MonoBehaviour,IRectTransform
{
    private Image image;
        
    private RectTransform rectTransform;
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
        image = GetComponent<Image>();
    }
    private void Start() => image.raycastTarget = false;
    public void SetSize(Vector2 size) => RectTransform.sizeDelta = size;
    public bool IsActive() => gameObject.activeSelf;
    public void SetActive(bool active)
    {
        image.raycastTarget = active;
        gameObject.SetActive(active);
    }
}
