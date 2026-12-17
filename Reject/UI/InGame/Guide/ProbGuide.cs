using UnityEngine;

[System.Serializable]
public class ProbGuideData
{
    public Sprite sprite;
    public string descriptionKey;
}

public class ProbGuide
{
    private InputReader inputReader;
    private ScreenWindowManager screenWindowManager;
    private ProbGuideData[] guideDataList;
    private bool isFirstFocus = true;
    
    public ProbGuide(ScreenWindowManager screenWindowManager, ProbGuideData[] guideDataList, InputReader inputReader)
    {
        this.screenWindowManager = screenWindowManager;
        this.guideDataList = guideDataList;
        this.inputReader = inputReader;
    }
                
    private void Open()
    {
        var window = screenWindowManager.Open<WindowGuide>(WindowType.Guide);
        window.SetData(guideDataList);
    }
    
    public void Enter()
    {
        if (isFirstFocus && !DebugManager.Instance.isGuideSkip)
        {
            isFirstFocus = false;
            Open();
        }
        inputReader.OnGuideEvent += Open;
    }
    
    public void Exit()
    {
        if(screenWindowManager.IsAlreadyOpenWindow(WindowType.Guide))
            screenWindowManager.Close(WindowType.Guide);
        
        inputReader.OnGuideEvent -= Open;
    }
}