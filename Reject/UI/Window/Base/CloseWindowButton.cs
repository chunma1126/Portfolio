using UnityEngine;
using VContainer;

public class CloseWindowButton : ButtonBase
{
    [Inject] private ScreenWindowManager screenWindowManager;
    
    [SerializeField] private WindowType windowType;
    
    public override void OnClick()
    {
        screenWindowManager.Close(windowType);
    }
}
