using UnityEngine;

[RequireComponent(typeof(DocumentImage))]
public class StaticDocumentImage : MonoBehaviour
{
    [SerializeField] private SpriteFieldSO field;

    private void Start()
    {
        GetComponent<DocumentImage>().SetData(field);
    }
}