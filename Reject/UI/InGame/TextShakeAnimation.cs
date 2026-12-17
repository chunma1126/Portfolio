using TMPro;
using UnityEngine;

public class TextShakeAnimation : MonoBehaviour
{
    private TMP_Text tmpText;
    
    [SerializeField] private bool isActive;
    [SerializeField] private float shakeIntensity = 1.2f;
    
    private void Awake()
    {
        tmpText = GetComponent<TMP_Text>();
    }

    private void LateUpdate()
    {
        if (!isActive) return;

        tmpText.ForceMeshUpdate();

        TMP_TextInfo textInfo = tmpText.textInfo;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            if (!charInfo.isVisible)
                continue;

            Vector3[] vertices = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;
            int vertexIndex = charInfo.vertexIndex;

            float intensity = shakeIntensity * Mathf.Min(tmpText.fontSize,1);
            float offsetX = Random.Range(-intensity, intensity);
            float offsetY = Random.Range(-intensity, intensity);
            Vector3 offset = new Vector3(offsetX, offsetY, 0f);

            vertices[vertexIndex + 0] += offset;
            vertices[vertexIndex + 1] += offset;
            vertices[vertexIndex + 2] += offset;
            vertices[vertexIndex + 3] += offset;
        }

        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            TMP_MeshInfo meshInfo = textInfo.meshInfo[i];
            meshInfo.mesh.vertices = meshInfo.vertices;
            tmpText.UpdateGeometry(meshInfo.mesh, i);
        }
    }

    public void SetActive(bool value)
    {
        isActive = value;
    }
}
