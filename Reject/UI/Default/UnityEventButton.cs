using UnityEngine.Events;

public class UnityEventButton : ButtonBase
{
    public UnityEvent unityEvent;
    public override void OnClick()
    {
        unityEvent?.Invoke();   
    }
}