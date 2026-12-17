using UnityEngine;
using Utils;

public class ItemText : BaseText<string>
{
    private bool isActive;

    private void Update()
    {
        if (!isActive)
            return;

        Transform cameraTransform = CameraControl.CurrentCamera;
        if (cameraTransform == null)
            return;

        transform.rotation = cameraTransform.rotation;
    }

    protected override string Format(string data)
    {
        return data;
    }

    public void SetActive(bool active)
    {
        isActive = active;
        text.color = active ? Color.white : Color.clear;
    }
}
