using UnityEngine;

public class GrabableHandler
{
    private IGrabAble heldItem;
    private int lastGrabFrame = -1;
        
    public IGrabAble HeldItem => heldItem;
    public bool IsHeldItemAlive => heldItem != null && ((MonoBehaviour)heldItem) != null;
    public bool IsGrabbedThisFrame => lastGrabFrame == Time.frameCount;
    
    public void Grab(IGrabAble target, Transform hand)
    {
        if (IsHeldItemAlive)
            heldItem.UnGrab();

        heldItem = target;
        heldItem.Grab(hand);
        lastGrabFrame = Time.frameCount;
    }

    public void UnGrab()
    {
        if (!IsHeldItemAlive)
            return;
                
        heldItem.UnGrab();
        heldItem = null;
    }
    
    public void Print()
    {
        string log = $"[GrabAbleHandler] : ";
        log += (heldItem != null) ? heldItem : "No Item";
        Debug.Log(log);
    }
}