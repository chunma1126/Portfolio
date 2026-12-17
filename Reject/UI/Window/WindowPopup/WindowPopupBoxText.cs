using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class WindowPopupBoxText : MonoBehaviour
{
    private TMP_Text text;

    [SerializeField] private float typingSpeed = 0.05f;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        text.text = string.Empty;
        text.ClearMesh();
    }

    public async UniTask Play(string message)
    {
        text.SetText(message);

        Tween tween = text.DOTyping(typingSpeed);
        await UniTask.WaitWhile(() => tween.IsActive(), cancellationToken: destroyCancellationToken);
    }
}
