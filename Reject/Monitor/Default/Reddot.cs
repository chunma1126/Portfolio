using Cysharp.Threading.Tasks;
using UnityEngine;

public class Reddot : MonoBehaviour
{
    private const float BLINK_OFF_DURATION = 0.3f;
    private const float IDLE_DURATION = 2;
    
    [SerializeField] private GameObject dot;
    
    private void Awake()
    {
        dot.SetActive(true);
        BlinkAsync().Forget();
    }

    private async UniTaskVoid BlinkAsync()
    {
        while (true)
        {
            await UniTask.WaitForSeconds(IDLE_DURATION, cancellationToken: destroyCancellationToken);
            dot.SetActive(false);
            await UniTask.WaitForSeconds(BLINK_OFF_DURATION, cancellationToken: destroyCancellationToken);
            dot.SetActive(true);
        }
    }
}
