using Cysharp.Threading.Tasks;
using Cysharp.Text;
using UnityEngine;
using VContainer;
using TMPro;

public class InspectionEndBox : MonoBehaviour,IInspectionEndPlayable
{
    [Inject] private Day day;
    
    public async UniTaskVoid Play(float duration)
    {
        var texts = GetComponentsInChildren<TextMeshProUGUI>();
        foreach (var text in texts)
            text.text = string.Empty;
        
        float waitTime = duration / texts.Length;

        Utf8ValueStringBuilder builder = ZString.CreateUtf8StringBuilder();
        
        //TODO : 다른 내용으로 바꿔야 함.
        builder.Append("올바른 시민 : ");
        int approveCount = 99;//await DataManager.LoadInGameInt(day.DisplayDay, Column.INGAME_CORRECT_NPC_COUNT);
        builder.Append(approveCount);
        builder.Append('명');
        texts[0].SetText(builder);
        builder.Clear();
        await UniTask.WaitForSeconds(waitTime); 
                
        builder.Append("잘못된 시민 : ");
        int missCount = 99;//await DataManager.LoadInGameInt(day.DisplayDay, Column.INGAME_MISS_NPC_COUNT);
        builder.Append(missCount);
        builder.Append('명');
        texts[1].SetText(builder);
        builder.Clear();
        await UniTask.WaitForSeconds(waitTime); 
    }
}