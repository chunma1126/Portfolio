using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine;
using System.Linq;

public class InspectionEndSlider : MonoBehaviour,IInspectionEndPlayable
{
    public async UniTaskVoid Play(float duration)
    {
        var list = GetComponentsInChildren<Image>().ToList();
        list.Remove(GetComponent<Image>());
                
        float timer = 0;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            int elapsed = Mathf.CeilToInt((timer / duration) * list.Count);
            for (int i = 0; i < list.Count; i++)
            {
                list[i].gameObject.SetActive(i <  elapsed);                
            }
            
            await UniTask.NextFrame(destroyCancellationToken);
        }
    }
}