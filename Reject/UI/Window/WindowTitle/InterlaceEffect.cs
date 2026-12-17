using System;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine;
using VContainer;

public class InterlaceEffect : MonoBehaviour
{
    private Image[] imageList;
    
    [Inject] private TitlePhase titlePhase;
    
    [SerializeField] private Sprite[] interlaceEffectImageList;
    [SerializeField] private float intervalTime = 0.1f;
    
    [SerializeField] private Color titleColor;
    [SerializeField] private Color inGameColor;
    
    private void Awake()
    {
        imageList = GetComponentsInChildren<Image>();
        titlePhase.OnStateChanged += HandleChangeColor;
    }
    
    private void Start()
    {
        StartEffect().Forget();
    }

    private void OnDestroy()
    {
        titlePhase.OnStateChanged -= HandleChangeColor;
    }
    
    private void HandleChangeColor(bool obj)
    {
        foreach (var image in imageList)
            image.color = obj ? titleColor : inGameColor;
    }
    
    private async UniTaskVoid StartEffect()
    {
        while (true)
        {
            foreach (var interlaceEffectImage in interlaceEffectImageList)
            {
                foreach (var image in imageList)
                {
                    image.sprite = interlaceEffectImage;
                }
                
                await UniTask.WaitForSeconds(intervalTime,cancellationToken:destroyCancellationToken);
            }
        }
    }
}