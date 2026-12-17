using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.UI;
using UnityEngine;

public class InspectionEndButton : MonitorButton, IInspectionEndPlayable
{
    private CancellationTokenSource cts;
    
    [SerializeField] private Color activeColor;
    [SerializeField] private Color inActiveColor;

    public void SetCancellation(CancellationTokenSource source)
    {
        cts = source;
    }
    
    public async UniTaskVoid Play(float duration)
    {
        image = GetComponent<Image>();
        image.raycastTarget = true;
        image.color = inActiveColor;
        
        canClick = false;
        await UniTask.WaitForSeconds(duration,cancellationToken: cts.Token);
        
        canClick = true;
        image.color = activeColor;
    }
    
    protected override void OnClick()
    {
        if(CanClick)
            cts.Cancel();
    }
}