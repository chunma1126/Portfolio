using UnityEngine;
using UnityEngine.Serialization;

public class ScreenMaterialController : MonoBehaviour
{
    protected static readonly int PROGRESS_ID = Shader.PropertyToID("_Progress");
    protected static readonly int NOISE_PROGRESS_ID = Shader.PropertyToID("_NoiseProgress");
    protected static readonly int MAIN_TEX_ID = Shader.PropertyToID("_MainTex");

    protected Material screenMaterial;

    [FormerlySerializedAs("meshRenderer")]
    [SerializeField] private MeshRenderer screenRenderer;

    protected virtual void Awake()
    {
        screenMaterial = screenRenderer.material;
    }

    public virtual void SetProgress(float progress)
    {
        screenMaterial.SetFloat(PROGRESS_ID, progress);
    }

    public float GetProgress()
    {
        return screenMaterial.GetFloat(PROGRESS_ID);
    }

    public void SetNoiseProgress(float progress)
    {
        screenMaterial.SetFloat(NOISE_PROGRESS_ID, progress);
    }

    public void SetTexture(Texture texture)
    {
        screenMaterial.SetTexture(MAIN_TEX_ID, texture);
    }
}