using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class MonitorWindowTitleBar : MonoBehaviour
{
    [SerializeField] private UnityEventMonitorButton closeButton;
    [SerializeField] private UnityEventMonitorButton minimumButton;
    
    [SerializeField] private Image backgroundImage;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private RectTransform titleIcon;
        
    public void Init(string titleName)
    {
        titleText.SetText(titleName);
    }
    
    public void Init(string titleName,Color color)
    {
        titleText.SetText(titleName);
        backgroundImage.color = color;
    }
    
    public void Init(UnityAction monitorHideAction,UnityAction minimumAction)
    {
        closeButton?.unityEvent.AddListener(monitorHideAction);
        minimumButton?.unityEvent.AddListener(minimumAction);
    }
}