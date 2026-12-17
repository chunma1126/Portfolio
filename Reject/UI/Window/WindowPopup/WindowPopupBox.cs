using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class WindowPopupBox : MonoBehaviour, IRectTransform
{
    private RectTransform rectTransform;

    [SerializeField] private float startPosY = -170;
    [SerializeField] private float targetPosY = 10;
    [SerializeField] private float moveDuration = 0.5f;

    public RectTransform RectTransform
    {
        get
        {
            rectTransform ??= transform as RectTransform;
            return rectTransform;
        }
    }

    private async UniTask MoveY(float posY)
    {
        await RectTransform.DOLocalMoveY(posY, moveDuration).SetLink(gameObject).ToUniTask(TweenCancelBehaviour.CompleteAndCancelAwait,destroyCancellationToken);
    }

    public UniTask PlayShow()
    {
        return MoveY(targetPosY);
    }

    public UniTask PlayHide()
    {
        return MoveY(startPosY);
    }
}