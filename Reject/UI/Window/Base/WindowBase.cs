using UnityEngine.Serialization;
using UnityEngine.SceneManagement;
using DG.Tweening;
using UnityEngine;
using Utils;

public enum WindowType
{
    None,
    Setting,
    Day,
    Phone,
    Displaystand,
    Ending,
    LocalizationReport,
    Monitor,
    Popup,
    Guide,
    Intro,
    Title,
    Black,
    StoryImage,
    Tutorial,
    GameOver
}

public class WindowBase : MonoBehaviour, IVisible
{
    protected bool isShow = false;
    protected Tween fadeTween;
    protected CanvasGroup canvasGroup;

    [SerializeField] private int sortingOrder = 0;
    [SerializeField] private WindowType windowType;
    [SerializeField] private bool isInputLock;
    [SerializeField] private bool isScreenLock;
    [SerializeField] private bool isCursorVisible;
    [SerializeField] protected InputReader inputReader;
    [Space]
    [SerializeField] [Range(0, 3)] protected float showFadeDuration = 0f;
    [SerializeField] [Range(0, 3)] protected float hideFadeDuration = 0f;
    [SerializeField] protected float hideDelay = 0f;

    public bool IsShow => isShow;
    public int SortingOrder => sortingOrder;

    protected virtual void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }
    
    public virtual void Init() { }

    private void SetLock(bool isLocked)
    {
        if (isInputLock)
            inputReader.SetInput(!isLocked);

        if (isScreenLock)
            inputReader.SetScreenLock(isLocked);

        if (isCursorVisible)
        {
            if (isLocked)
                CursorControl.Request(this, true);
            else
                CursorControl.Release(this);
        }
    }

    protected virtual void DestroySelf()
    {
        SetLock(false);
        Destroy(gameObject);
    }

    protected void ReturnToTitle()
    {
        inputReader.ResetState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public virtual void Show()
    {
        isShow = true;
        SetLock(true);

        bool hasFade = canvasGroup != null && showFadeDuration > 0f;
        if (hasFade)
        {
            canvasGroup.alpha = 0f;
            fadeTween = canvasGroup.DOFade(1f, showFadeDuration).SetLink(gameObject);
        }
    }

    public virtual void Hide()
    {
        isShow = false;

        bool hasFade = canvasGroup != null && hideFadeDuration > 0f;
        if (hasFade)
        {
            fadeTween?.Kill();
            fadeTween = canvasGroup.DOFade(0f, hideFadeDuration)
                .SetDelay(hideDelay)
                .SetLink(gameObject)
                .OnComplete(DestroySelf);
            return;
        }

        DestroySelf();
    }

    public WindowType GetWindowType()
    {
        return windowType;
    }
}