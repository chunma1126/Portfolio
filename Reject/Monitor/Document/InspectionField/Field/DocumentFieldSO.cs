using UnityEngine;

[CreateAssetMenu(fileName = "DocumentFieldSO", menuName = MenuNameHelper.INSPECTION_DATA + "/DocumentFieldSO")]
public class DocumentFieldSO : InspectionFieldSO<bool>
{
    [SerializeField] private DocumentType documentType;

    public DocumentType DocumentType => documentType;
}
