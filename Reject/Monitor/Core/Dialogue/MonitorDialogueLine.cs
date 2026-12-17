using Cysharp.Threading.Tasks;
using System.Threading;
using Cysharp.Text;
using UnityEngine;
using DG.Tweening;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class MonitorDialogueLine : MonoBehaviour
{
    private int prefixLength;
    private Tween visibleTween;
    private Utf16ValueStringBuilder zstringBuilder;
    private TMP_Text text;
    private TextAutoResizer textAutoResizer;
    
    [Range(0.01f, 0.5f)]
    [SerializeField] private float typingSpeed = 0.05f;

    [Header("Backspace Clear")]
    [Range(0.005f, 0.1f)]
    [SerializeField] private float backspaceCharDelay = 0.02f;
    [Range(0.1f, 3f)]
    [SerializeField] private float maxClearDuration = 0.6f;

    public float TypingSpeed => typingSpeed;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        textAutoResizer = GetComponent<TextAutoResizer>();
        zstringBuilder = ZString.CreateStringBuilder();
    }

    private void OnDestroy()
    {
        zstringBuilder.Dispose();
    }

    public void SetStyle(Color lineColor, string prefix)
    {
        text.color = lineColor;
        prefixLength = prefix.Length;
        zstringBuilder.Clear();
        zstringBuilder.Append(prefix);
        text.SetText(zstringBuilder);
    }
    
    public async UniTask TypeAsync(string line, CancellationToken token)
    {
        zstringBuilder.Append(line);
        text.SetText(zstringBuilder);
        text.textWrappingMode = TextWrappingModes.Normal;

        // 타이핑 중에 박스가 흔들리지 않도록 최종 크기를 먼저 확정하고, 글자만 하나씩 드러낸다.
        textAutoResizer.SetResizer(zstringBuilder.ToString());

        visibleTween?.Kill();
        Tween tween = text.DOTyping(typingSpeed, prefixLength);
        visibleTween = tween;

        await UniTask.WaitWhile(() => tween.IsActive(), cancellationToken: token);
        await UniTask.WaitForSeconds(typingSpeed * line.Length, cancellationToken: token);
    }

    public async UniTask BackspaceAsync(CancellationToken token)
    {
        visibleTween?.Kill();
        Tween tween = text.DOBackspace(backspaceCharDelay, maxClearDuration);
        visibleTween = tween;

        await UniTask.WaitWhile(() => tween.IsActive(), cancellationToken: token);
    }
}
