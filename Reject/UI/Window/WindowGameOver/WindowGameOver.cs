using UnityEngine.EventSystems;
using DG.Tweening;

public class WindowGameOver : WindowBase, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (fadeTween.IsActive())
            return;

        ReturnToTitle();
    }
}
