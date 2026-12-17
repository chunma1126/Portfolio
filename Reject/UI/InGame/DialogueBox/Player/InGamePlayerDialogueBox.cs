using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class InGamePlayerDialogueBox : InGameDialogueBox,IRectTransform
{
    private RectTransform rectTransform;
    
    public RectTransform RectTransform
    {
        get
        {
            rectTransform ??= transform as RectTransform;
            return rectTransform;
        }
    }

    protected override void Awake()
    {
        base.Awake();
        OnCurrentLineSizeEvent += HandleSetSize;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        OnCurrentLineSizeEvent -= HandleSetSize;
    }

    private void HandleSetSize(Vector2 size)
    {
        RectTransform.sizeDelta = size;
    }
    
    public async UniTask Play(ScreenDialogueMessage message, CancellationToken token)
    {
        Play(message);
        await TypingTask.AttachExternalCancellation(token);
    }
}