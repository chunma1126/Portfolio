using Cysharp.Threading.Tasks;
using System.Threading;
using Cysharp.Text;
using UnityEngine;
using DG.Tweening;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class DialogueText : BaseText<string>
{
    private Utf16ValueStringBuilder zstringBuilder = ZString.CreateStringBuilder();
    private Tween typingTween;
    
    [Header("Backspace Clear")]
    [Range(0.005f, 0.1f)]
    [SerializeField] private float backspaceCharDelay = 0.02f;
    [Range(0.1f, 3f)]
    [SerializeField] private float maxClearDuration = 0.6f;

    private void HandleBackspaceComplete()
    {
        text.SetText(string.Empty);
        text.maxVisibleCharacters = int.MaxValue;
        zstringBuilder.Clear();
        typingTween = null;
    }

    private void KillTypingTween()
    {
        if (typingTween == null)
            return;

        if (typingTween.IsActive())
            typingTween.Kill();

        typingTween = null;
    }

    protected override string Format(string data)
    {
        return string.Empty;
    }

    public void Clear()
    {
        KillTypingTween();
        zstringBuilder.Clear();
        text.maxVisibleCharacters = int.MaxValue;
        text.SetText(string.Empty);
    }

    public async UniTask TypeLineAsync(string line, float charInterval, CancellationToken token)
    {
        KillTypingTween();

        text.ForceMeshUpdate();
        int fromCount = text.textInfo.characterCount;

        zstringBuilder.Append(line);
        text.SetText(zstringBuilder);

        Tween tween = text.DOTyping(charInterval, fromCount);
        typingTween = tween;
        await UniTask.WaitWhile(() => tween.IsActive(), cancellationToken: token);

        zstringBuilder.AppendLine();
    }
    
    public void CompleteTyping()
    {
        if (typingTween != null && typingTween.IsActive())
            typingTween.Complete();
    }

    public Vector2 GetPreferredSize(string line)
    {
        return text.GetPreferredValues(line);
    }
    
    public void PlayBackspaceClear()
    {
        KillTypingTween();
        typingTween = text.DOBackspace(backspaceCharDelay, maxClearDuration).OnComplete(HandleBackspaceComplete);
    }
}