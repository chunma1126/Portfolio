using UnityEngine;

public struct PointerScreenEvent
{
    public Vector2 pixelPos;
    public RenderTexture screenRT;

    public PointerScreenEvent(Vector2 pixelPos, RenderTexture screenRT)
    {
        this.pixelPos = pixelPos;
        this.screenRT = screenRT;
    }
}
