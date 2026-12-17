using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;

public class InspectionEffect : MonoBehaviour
{
    private Image image;

    [SerializeField] private Sprite[] frames;
    [SerializeField] private float duration = 1f;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    public async UniTask Play()
    {
        image.sprite = frames[0];
        image.color = Color.white;

        await DOVirtual.Int(0, frames.Length - 1, duration, i => image.sprite = frames[i])
            .SetEase(Ease.Linear)
            .SetLink(gameObject)
            .ToUniTask(cancellationToken: destroyCancellationToken);

        image.color = Color.clear;
    }
}