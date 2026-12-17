using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class WindowLocalizationReport : WindowBase
{
    private string activeKey;
            
    [SerializeField] private LocalizationReportSubmitButton localizationReportSubmitButton;
    
    [Space] 
    [Header("Main")]
    [SerializeField] private GameObject main;
    [SerializeField] private Toggle typoToggle;
    [SerializeField] private Toggle unnaturalPhrasingToggle;
    [SerializeField] private Toggle uiIssueToggle;
    [SerializeField] private TMP_InputField inputField;

    [Header("Progress")]
    [SerializeField] private GameObject progress;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private Slider progressSlider;
    
    [Header("Complete")] 
    [SerializeField] private GameObject complete;
    [SerializeField] private CloseCountText closeText;
    
    public override void Init()
    {
        localizationReportSubmitButton.OnBeginProgressEvent += OnSubmitStarted;
        localizationReportSubmitButton.OnProgressEvent += OnSubmitProgress;
        localizationReportSubmitButton.OnEndProgressEvent += OnSubmitCompleted;
    }
    
    private void OnDestroy()
    {
        localizationReportSubmitButton.OnBeginProgressEvent -= OnSubmitStarted;
        localizationReportSubmitButton.OnProgressEvent -= OnSubmitProgress;
        localizationReportSubmitButton.OnEndProgressEvent -= OnSubmitCompleted;
    }
    
    private void OnSubmitStarted()
    {
        main.gameObject.SetActive(false);
        progress.gameObject.SetActive(true);
    }
    
    private void OnSubmitProgress(float obj)
    {
        progressSlider.value = obj;
    }
    
    private void OnSubmitCompleted()
    {
        progress.gameObject.SetActive(false);
        complete.gameObject.SetActive(true);
        
        closeText.Play();
    }
    
    public string GetKey() => activeKey;
    
    public bool[] GetToggles() => new bool[3]{ typoToggle.isOn, unnaturalPhrasingToggle.isOn, uiIssueToggle.isOn };
    
    public string GetInputFieldText() => inputField.text;
    
    public void AddKey(string key)
    {
        activeKey = key;
    }
    
    public void RemoveKey(string key)
    {
        activeKey = string.Empty;
    }
}