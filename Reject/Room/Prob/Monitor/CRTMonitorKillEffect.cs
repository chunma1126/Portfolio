using UnityEngine;

public class CRTMonitorKillEffect : MonoBehaviour
{
    private Color originMonitorLightColor;
    private Color originMonitorColor;
    private Light monitorLight;
    
    private CRTMonitorMaterialController crtMaterial;
    
    [SerializeField] private float monitorColorDelay;
    [SerializeField] private float monitorColorDuration;
    
    private void Awake()
    {
        monitorLight = GetComponentInChildren<Light>();
        crtMaterial = GetComponent<CRTMonitorMaterialController>();
    }

    private void Start()
    {
        originMonitorColor = crtMaterial.GetColor();
        
        originMonitorLightColor = monitorLight.color;
    }

    private void OnDestroy()
    {
        
    }
    
    private void HandleChangeMonitorColor()
    {
        //TODO : 연출 나오면 그때 연출에 따라 추가하기.
    }
}
