using UnityEngine.EventSystems;
using UnityEngine;

public class TitleButtonHover : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    [SerializeField] private GameObject selectBar;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        selectBar.SetActive(true);    
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        selectBar.SetActive(false);    
    }
}