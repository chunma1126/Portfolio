using UnityEngine.Localization.Components;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class WindowGuide : WindowBase
{
    private ProbGuideData[] guideImageList;
    private int guideImageIndex = 0;

    [Inject] private ScreenWindowManager screenWindowManager;

    [SerializeField] private Image mainImage;
    [SerializeField] private LocalizeStringEvent mainText;

    [Header("Dots info")]
    [SerializeField] private Image[] dots;
    [SerializeField] private Color activeColor;
    [SerializeField] private Color inActiveColor;

    private void SetPage(int index)
    {
        dots[guideImageIndex].color = inActiveColor;
        guideImageIndex = index;

        mainImage.sprite = guideImageList[guideImageIndex].sprite;
        mainText.StringReference.SetReference(Local.GUIDE_TABLE, guideImageList[guideImageIndex].descriptionKey);
        dots[guideImageIndex].color = activeColor;
    }

    public void SetData(ProbGuideData[] newGuideImageList)
    {
        guideImageList = newGuideImageList;

        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].color = i < guideImageList.Length ? inActiveColor : Color.clear;
        }

        guideImageIndex = 0;
        SetPage(0);
    }

    public void Next()
    {
        if (guideImageIndex >= guideImageList.Length - 1)
        {
            screenWindowManager.Close(GetWindowType());
            return;
        }

        SetPage(guideImageIndex + 1);
    }

    public void Previous()
    {
        if (guideImageIndex <= 0)
            return;

        SetPage(guideImageIndex - 1);
    }
}