using UnityEngine;

[CreateAssetMenu(fileName = "CameraShakeData", menuName = MenuNameHelper.CAMERA + "/CameraShakeData")]
public class CameraShakeData : ScriptableObject
{
    [Range(0f, 1f)] public float force = 0.5f;
    [Range(0.01f, 2f)] public float duration = 0.2f;
    public Vector3 direction = Vector3.one;
    public AnimationCurve impulseShape = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
}
