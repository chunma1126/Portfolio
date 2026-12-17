using UnityEngine.UI;
using UnityEngine;

public class SliderBox : MonoBehaviour
{
    private Image image;
    
    [SerializeField] private Sprite fillSprite;
    [SerializeField] private Sprite emptySprite;
    
    private void Awake()
    {
        image = GetComponent<Image>();
        image.sprite = emptySprite;
    }
    
    public void SetActive(bool active)
    {
        image.sprite = active ? fillSprite : emptySprite; 
    }
}