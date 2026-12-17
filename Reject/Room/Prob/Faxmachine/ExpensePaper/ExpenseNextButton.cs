using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine;
using TMPro;

public class ExpenseNextButton : MonoBehaviour,IPointerClickHandler,IPointerEnterHandler,IPointerExitHandler
{
    private Color originColor;
    private TextMeshProUGUI text;
    private bool isClick;
    
    [SerializeField] private Color hoverColor;
    [SerializeField] private Color clickColor;
    
    public UnityEvent OnClick;
    
    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        
        originColor = text.color;
    }

    private void Start()
    {
        Init();
    }

    private void OnDestroy()
    {
        OnClick = null;
    }

    public void Init()
    {
        isClick = false;
        text.color = originColor;
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        Click();
    }

    public void Click()
    {
        if (isClick)
            return;
        
        text.color = clickColor;
        isClick = true;
        OnClick.Invoke();
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isClick)
            return;
            
        text.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isClick)
            return;
        
        text.color = originColor;
    }
}