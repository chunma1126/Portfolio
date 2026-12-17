using UnityEngine;
using Utils;

public class ExitButton : ButtonBase
{
    public override void OnClick()
    {
#if !UNITY_EDITOR
        Application.Quit();
#endif
        ColorLog.Log("게임 종료 됨",Color.darkRed);
    }
}