using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class WindowStoryImage : WindowBase
{
    private const float SLIDE_IMAGE_SCALE = 1.5f;

    private readonly UniTaskCompletionSource COMPLETION_SOURCE = new UniTaskCompletionSource();
    private readonly List<RectTransform> SHOWN_IMAGES = new List<RectTransform>();

    private bool isNextLocked;
    private Sprite[] sprites;
    private Sequence slideSequence;

    [SerializeField] private Image mainImage;
    [SerializeField] private float slideDuration = 0.4f;
    [SerializeField] private Vector2 stackOffset = new Vector2(30f, -30f);

    public UniTask WaitForClose => COMPLETION_SOURCE.Task;

    private void OnDestroy()
    {
        inputReader.OnUseEvent -= HandleNext;
        inputReader.OnEnterEvent -= HandleNext;
    }

    private void HandleNext()
    {
        if (!isShow || isNextLocked || slideSequence.IsActive())
            return;

        if (SHOWN_IMAGES.Count >= sprites.Length)
        {
            Hide();
            return;
        }

        ShowNextImage();
    }

    private void ShowNextImage()
    {
        Image image = Instantiate(mainImage, mainImage.transform.parent);
        image.sprite = sprites[SHOWN_IMAGES.Count];
        image.SetNativeSize();
        image.rectTransform.sizeDelta *= SLIDE_IMAGE_SCALE;
        image.gameObject.SetActive(true);

        RectTransform imageRect = image.transform as RectTransform;
        RectTransform windowRect = transform as RectTransform;
        imageRect.anchoredPosition = new Vector2(windowRect.rect.xMin - imageRect.rect.xMax, 0f);

        slideSequence = DOTween.Sequence().SetLink(gameObject);
        foreach (RectTransform shownImage in SHOWN_IMAGES)
            slideSequence.Join(shownImage.DOAnchorPos(shownImage.anchoredPosition + stackOffset, slideDuration));
        slideSequence.Join(imageRect.DOAnchorPos(Vector2.zero, slideDuration));

        SHOWN_IMAGES.Add(imageRect);
    }

    protected override void Awake()
    {
        base.Awake();
        mainImage.gameObject.SetActive(false);
        inputReader.OnUseEvent += HandleNext;
        inputReader.OnEnterEvent += HandleNext;
    }

    public void SetData(Sprite newSprite, bool isNextLocked = false)
    {
        this.isNextLocked = isNextLocked;
        sprites = System.Array.Empty<Sprite>();
        mainImage.sprite = newSprite;
        mainImage.gameObject.SetActive(true);
    }

    public void SetData(Sprite[] newSprites)
    {
        sprites = newSprites;
        ShowNextImage();
    }

    public override void Hide()
    {
        COMPLETION_SOURCE.TrySetResult();
        base.Hide();
    }
}
