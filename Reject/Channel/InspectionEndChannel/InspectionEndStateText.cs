using Cysharp.Threading.Tasks;
using UnityEngine;

public class InspectionEndStateText : InspectionEndText
{
    private float autoDelayTime = 0;
    
    public void SetAutoDelayTime(float value)
    {
        autoDelayTime = value;
    }
    
    public override async UniTaskVoid Play(float duration)
    {
        base.Play(duration).Forget();
        await UniTask.WaitForSeconds(duration);
        while (autoDelayTime > 0)
        {
            await UniTask.WaitForSeconds(1);
            autoDelayTime--;
            text.text = $"{Mathf.RoundToInt(autoDelayTime)}초 뒤에 자동으로 종료 됩니다.";
        }
    }
}