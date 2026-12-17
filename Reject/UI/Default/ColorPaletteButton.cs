using UnityEngine.UI;
using UnityEngine;
using TMPro;
using Utils;

public class ColorPaletteButton : MonoBehaviour
{
    [SerializeField] private Image buttonImage;
    [SerializeField] private Image outlineImage;
    [SerializeField] private TextMeshProUGUI text;
        
    private void Awake()
    {
        buttonImage.color = ColorPalette.BUTTON_COLOR;
        outlineImage.color = ColorPalette.BUTTON_OUTLINE_COLOR;
        text.color = ColorPalette.BUTTON_TEXT_COLOR;
    }
}