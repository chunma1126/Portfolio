using System.Collections.Generic;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine;
using VContainer;

public class WindowTutorial : WindowBase, IPointerClickHandler
{
    private readonly List<Sprite> SPRITE_LIST = new List<Sprite>(8);

    private int currentIndex;
    private float previousTimeScale;

    [Inject] private ScreenWindowManager screenWindowManager;

    [SerializeField] private Image tutorialImage;
    [SerializeField] private SFXPlayer showSound;

    private void ShowCurrent()
    {
        tutorialImage.sprite = SPRITE_LIST[currentIndex];
        showSound.Play();
    }

    public override void Show()
    {
        base.Show();
        fadeTween?.SetUpdate(true);
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
    }

    public override void Hide()
    {
        Time.timeScale = previousTimeScale;
        base.Hide();
    }

    public void Init(Sprite[] sprites)
    {
        bool isEmpty = SPRITE_LIST.Count == 0;
        SPRITE_LIST.AddRange(sprites);

        if (isEmpty)
            ShowCurrent();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        currentIndex++;
        if (currentIndex >= SPRITE_LIST.Count)
        {
            screenWindowManager.Close(WindowType.Tutorial);
            return;
        }

        ShowCurrent();
    }
}
