using Cysharp.Text;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "IDNumberFieldSO", menuName = MenuNameHelper.INSPECTION_DATA + "/IDNumberFieldSO")]
public class IDNumberFieldSO : StringFieldSO
{
    [SerializeField] private int guid;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(this, out var guidID, out var localId))
        {
            int newGuid = Hash128.Compute(ZString.Concat(guidID,localId)).GetHashCode();
            if (guid != newGuid)
            {
                guid = newGuid;
                EditorUtility.SetDirty(this);
            }
        }
    }
#endif
    
    private void OnEnable()
    {
        SetValue(IDNumberFieldCreator.CreateNewID(guid));
    }
}