using UnityEngine.Localization;
using DG.Tweening;
using UnityEngine;
using System;
using TMPro;

public class DayText : MonoBehaviour
{
    private const int VERTEX_PER_CHAR = 4;

    private TextMeshProUGUI text;
    private Tween slideTween;
    private int currentLen;
    private int numberEndIndex;
    private int charCount;
    private float alignmentShift;
    private float xShiftForNext;
    private float xShiftForSuffix;
    private float charHeight;
    private float clipTop;
    private float clipBottom;

    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField] private LocalizedString subfix;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }
    
    private void OffsetVertices(Vector3[] vertices, int vertexIndex, float x, float y)
    {
        for (int v = 0; v < VERTEX_PER_CHAR; v++)
        {
            vertices[vertexIndex + v].x += x;
            vertices[vertexIndex + v].y += y;
        }
    }

    private void ClipCharacterVertices(int vertexIndex, Vector3[] vertices, Color32[] colors, Vector4[] uvs0)
    {
        float bottom = vertices[vertexIndex].y;
        float top = vertices[vertexIndex + 1].y;

        if (bottom >= clipTop || top <= clipBottom)
        {
            for (int v = 0; v < VERTEX_PER_CHAR; v++)
                colors[vertexIndex + v].a = 0;
            return;
        }

        float invHeight = 1f / (top - bottom);

        if (top > clipTop)
        {
            float uvY = Mathf.Lerp(uvs0[vertexIndex].y, uvs0[vertexIndex + 1].y, (clipTop - bottom) * invHeight);
            vertices[vertexIndex + 1].y = clipTop;
            vertices[vertexIndex + 2].y = clipTop;
            uvs0[vertexIndex + 1].y = uvY;
            uvs0[vertexIndex + 2].y = uvY;
        }

        if (bottom < clipBottom)
        {
            float uvY = Mathf.Lerp(uvs0[vertexIndex].y, uvs0[vertexIndex + 1].y, (clipBottom - bottom) * invHeight);
            vertices[vertexIndex].y = clipBottom;
            vertices[vertexIndex + 3].y = clipBottom;
            uvs0[vertexIndex].y = uvY;
            uvs0[vertexIndex + 3].y = uvY;
        }
    }

    private void ApplyMeshChanges(TMP_TextInfo textInfo)
    {
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            TMP_MeshInfo meshInfo = textInfo.meshInfo[i];
            meshInfo.mesh.vertices = meshInfo.vertices;
            meshInfo.mesh.colors32 = meshInfo.colors32;
            meshInfo.mesh.SetUVs(0, meshInfo.uvs0);
            text.UpdateGeometry(meshInfo.mesh, i);
        }
    }

    private void MeasureLayout(int currentDay, int nextDay)
    {
        string currentStr = currentDay.ToString();
        string nextStr = nextDay.ToString();
        string subfixText = subfix.GetLocalizedString();
        currentLen = currentStr.Length;
        int nextLen = nextStr.Length;
        numberEndIndex = currentLen + nextLen;

        text.text = $"{currentStr}{subfixText}";
        text.ForceMeshUpdate();

        TMP_CharacterInfo firstChar = text.textInfo.characterInfo[0];
        clipTop = firstChar.ascender;
        clipBottom = firstChar.descender;
        float originalStartX = firstChar.origin;

        text.text = $"{currentStr}{nextStr}{subfixText}";
        text.ForceMeshUpdate();

        TMP_TextInfo textInfo = text.textInfo;
        charCount = textInfo.characterCount;
        alignmentShift = originalStartX - textInfo.characterInfo[0].origin;
        xShiftForNext = textInfo.characterInfo[currentLen - 1].xAdvance - textInfo.characterInfo[numberEndIndex - 1].xAdvance + alignmentShift;
        xShiftForSuffix = textInfo.characterInfo[currentLen - 1].xAdvance + alignmentShift - textInfo.characterInfo[numberEndIndex].origin;
        charHeight = clipTop - clipBottom;
    }

    private void ApplyFrame(float linearT)
    {
        float t = Mathf.SmoothStep(0f, 1f, linearT);

        text.ForceMeshUpdate();
        TMP_TextInfo textInfo = text.textInfo;

        for (int i = 0; i < charCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible) continue;

            int vertexIndex = charInfo.vertexIndex;
            TMP_MeshInfo meshInfo = textInfo.meshInfo[charInfo.materialReferenceIndex];

            if (i < currentLen)
            {
                OffsetVertices(meshInfo.vertices, vertexIndex, alignmentShift, -charHeight * t);
                ClipCharacterVertices(vertexIndex, meshInfo.vertices, meshInfo.colors32, meshInfo.uvs0);
            }
            else if (i < numberEndIndex)
            {
                OffsetVertices(meshInfo.vertices, vertexIndex, xShiftForNext, charHeight * (1f - t));
                ClipCharacterVertices(vertexIndex, meshInfo.vertices, meshInfo.colors32, meshInfo.uvs0);
            }
            else
            {
                OffsetVertices(meshInfo.vertices, vertexIndex, xShiftForSuffix, 0f);
            }
        }

        ApplyMeshChanges(textInfo);
    }

    public void SetText(string message)
    {
        string subfixText = subfix.GetLocalizedString();
        text.text = $"{message}{subfixText}";
    }
    
    public void PlayAnimation(int currentDay, int nextDay,Action onComplete)
    {
        if (slideTween != null)
            slideTween.Kill();
                        
        MeasureLayout(currentDay, nextDay);
        ApplyFrame(0f);

        slideTween = DOVirtual.Float(0f, 1f, animationDuration, ApplyFrame)
            .OnComplete(() =>
            {
                slideTween = null;
                onComplete?.Invoke();
            })
            .SetLink(gameObject);
    }
}