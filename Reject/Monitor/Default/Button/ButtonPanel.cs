using UnityEngine;

public class ButtonPanel : MonoBehaviour
{
    [SerializeField] private GameObject startInspectionButton;
    [SerializeField] private GameObject scanButton;

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        //startInspectionButton.SetActive(true);
        //scanButton.SetActive(false);
    }
    
    public void ClickStartInspectionButton()
    {
        startInspectionButton.SetActive(false);
        scanButton.SetActive(true);
    }
}