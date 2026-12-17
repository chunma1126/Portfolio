using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Camera))]
public class LetterboxCamera : MonoBehaviour
{
    private const float TARGET_ASPECT = 16f / 9f;

    private Camera targetCamera;
    private UniversalAdditionalCameraData cameraData;
    private int lastWidth;
    private int lastHeight;

    private void Awake()
    {
        targetCamera = GetComponent<Camera>();
        cameraData = GetComponent<UniversalAdditionalCameraData>();
    }

    private void Update()
    {
        bool isSameSize = UnityEngine.Screen.width == lastWidth && UnityEngine.Screen.height == lastHeight;
        if (isSameSize)
            return;

        lastWidth = UnityEngine.Screen.width;
        lastHeight = UnityEngine.Screen.height;

        Rect letterboxRect = CalculateLetterboxRect();
        targetCamera.rect = letterboxRect;

        foreach (Camera stackCamera in cameraData.cameraStack)
            stackCamera.rect = letterboxRect;
    }

    private Rect CalculateLetterboxRect()
    {
        float heightRatio = (float)lastWidth / lastHeight / TARGET_ASPECT;

        if (heightRatio < 1f)
            return new Rect(0f, (1f - heightRatio) / 2f, 1f, heightRatio);

        float widthRatio = 1f / heightRatio;
        return new Rect((1f - widthRatio) / 2f, 0f, widthRatio, 1f);
    }
}
