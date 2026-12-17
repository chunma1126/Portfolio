using UnityEngine.Localization;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using TMPro;

public class CloseCountText : MonoBehaviour
{
    private const float COUNT_INTERVAL = 1f;

    [Inject] private ScreenWindowManager screenWindowManager;

    [SerializeField] private LocalizedString localizedString;
    [SerializeField] private int closeTime = 3;
    [SerializeField] private TextMeshProUGUI closeCountText;

    private async UniTaskVoid CloseCountAsync()
    {
        for (int count = closeTime; count >= 0; count--)
        {
            localizedString.Arguments = new object[] { count };
            closeCountText.text = localizedString.GetLocalizedString();
            await UniTask.WaitForSeconds(COUNT_INTERVAL, cancellationToken: destroyCancellationToken);
        }

        screenWindowManager.Close(WindowType.LocalizationReport);
    }
    
    public void Play()
    {
        CloseCountAsync().Forget();
    }
}
