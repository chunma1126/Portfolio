using UnityEngine;
using VContainer;

public class OpenWindowButton : ButtonBase
{
    [Inject] private ScreenWindowManager screenWindowManager;

    [SerializeField] private WindowType windowType;

    public override void OnClick()
    {
        screenWindowManager.Open(windowType);
    }
}