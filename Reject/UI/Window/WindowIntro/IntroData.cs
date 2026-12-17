using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[CreateAssetMenu(menuName = MenuNameHelper.DATA + "/IntroData")]
public class IntroData : ScriptableObject
{
    [System.Serializable]
    private struct IntroDataInfo
    {
        public Sprite sprite;
        public LocalizedString description;
    }
    
    [SerializeField] private IntroDataInfo[] introData;
    
    public int Length => introData.Length;
        
    public Sprite GetSprite(int index) => introData[index].sprite;
    public string GetDescription(int index) => introData[index].description.GetLocalizedString();
}