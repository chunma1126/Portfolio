using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class RadioAnimation
{
    private float animationSpeed = 0.05f;
    private Sprite[] animationImages;
    
    public Texture FirstFrame => animationImages[0].texture;

    public RadioAnimation(Sprite[] animationImages)
    {
        this.animationImages = animationImages;
    }
    
    private async UniTaskVoid AnimationStart(RadioScreenController screenController, CancellationToken cts)
    {
        int index = 0;
        while (true)
        {
            await UniTask.WaitForSeconds(animationSpeed,cancellationToken: cts);
            screenController.SetTexture(animationImages[index++ % animationImages.Length].texture);
        }
    }
    
    public void Play(RadioScreenController screenController, CancellationToken cts)
    {
        AnimationStart(screenController,cts).Forget();
    }
}