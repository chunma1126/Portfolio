using System.Collections.Generic;
using MessagePipe;

public class MouseModeController
{
    private readonly HashSet<object> OWNERS = new HashSet<object>();

    private bool isMouseMode;
    private IPublisher<BooleanEventType, bool> mouseModePublisher;

    public MouseModeController(IPublisher<BooleanEventType, bool> mouseModePublisher)
    {
        this.mouseModePublisher = mouseModePublisher;
    }

    private void Apply()
    {
        OWNERS.RemoveWhere(owner => owner is UnityEngine.Object unityObject && unityObject == null);

        bool isActive = OWNERS.Count > 0;
        if (isActive == isMouseMode)
            return;

        isMouseMode = isActive;
        mouseModePublisher.Publish(BooleanEventType.MouseMode, isMouseMode);
    }

    public void Request(object owner)
    {
        OWNERS.Add(owner);
        Apply();
    }

    public void Release(object owner)
    {
        OWNERS.Remove(owner);
        Apply();
    }
}
