using UnityEngine.Localization.Settings;
using Cysharp.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;

public class TutorialObject : MonoBehaviour
{
    private const string KOREAN_LOCALE_CODE = "ko";

    [Inject] private TutorialRecord tutorialRecord;
    [Inject] private CinemachineBrain cinemachineBrain;
    [Inject] private ScreenWindowManager screenWindowManager;

    [SerializeField] private TutorialType tutorialType;
    [SerializeField] private bool isPlayOnEnable;
    [SerializeField] private bool isWaitBlend = true;
    [SerializeField] private Sprite[] koSprites;
    [SerializeField] private Sprite[] enSprites;

    private void OnEnable()
    {
        TryPlayOnEnable();
    }

    private void Start()
    {
        TryPlayOnEnable();
    }

    private void TryPlayOnEnable()
    {
        bool isInjected = tutorialRecord != null;
        if (isPlayOnEnable && isInjected)
            Play();
    }

    private void Open()
    {
        if (!tutorialRecord.TryRecord(tutorialType))
            return;

        bool isKorean = LocalizationSettings.SelectedLocale.Identifier.Code == KOREAN_LOCALE_CODE;
        Sprite[] sprites = isKorean ? koSprites : enSprites;
        screenWindowManager.Open<WindowTutorial>(WindowType.Tutorial).Init(sprites);
    }

    private async UniTaskVoid OpenAfterBlendAsync()
    {
        await UniTask.NextFrame(destroyCancellationToken);
        await UniTask.WaitWhile(() => cinemachineBrain.IsBlending, cancellationToken: destroyCancellationToken);

        Open();
    }

    public void Play()
    {
        if (tutorialRecord.Has(tutorialType))
            return;

        if (isWaitBlend)
            OpenAfterBlendAsync().Forget();
        else
            Open();
    }
}
