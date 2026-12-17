using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;
using System;

[RequireComponent(typeof(NPCDialogueBox), typeof(PlayerDialogueBox))]
public class MonitorDialogueBox : MonoBehaviour,IRectTransform
{
    private readonly struct PendingLine
    {
        public readonly IDialogueContent content;
        public readonly Color color;
        public readonly string prefix;
        public readonly Action<MonitorDialogueLine> onLineSpawned;

        public PendingLine(IDialogueContent content, Color color, string prefix, Action<MonitorDialogueLine> onLineSpawned)
        {
            this.content = content;
            this.color = color;
            this.prefix = prefix;
            this.onLineSpawned = onLineSpawned;
        }
    }

    private const float SCROLL_RECT_AUTO_DURATION = 0.2f;

    private bool isTyping;
    private bool isClearing;

    private Queue<MonitorDialogueLine> spawnedLines;
    private Queue<PendingLine> pendingLines;
    private CancellationTokenSource typingCts;

    private ScrollRect scrollRect;
    private RectTransform rectTransform;

    [Header("Line")]
    [SerializeField] private MonitorDialogueLine linePrefab;
    [SerializeField] private RectTransform lineRoot;

    [Header("Speed")]
    [Range(0f, 3f)]
    [SerializeField] private float lineDelay = 0.5f;

    public RectTransform RectTransform
    {
        get
        {
            rectTransform ??= transform as RectTransform;
            return rectTransform;
        }
    }

    private void Awake()
    {
        scrollRect = GetComponentInChildren<ScrollRect>();
        spawnedLines = new Queue<MonitorDialogueLine>();
        pendingLines = new Queue<PendingLine>();
    }

    private void Start()
    {
        ClearLines();
    }

    private void OnDestroy()
    {
        CancelTyping();
    }

    private void CancelTyping()
    {
        if (typingCts == null)
            return;

        typingCts.Cancel();
        typingCts.Dispose();
        typingCts = null;
    }

    private async UniTaskVoid ProcessQueueAsync(CancellationToken token)
    {
        isTyping = true;

        while (pendingLines.Count > 0)
        {
            PendingLine pending = pendingLines.Dequeue();
            await TypeLinesAsync(pending, token);
        }

        isTyping = false;
    }

    private async UniTask TypeLinesAsync(PendingLine pending, CancellationToken token)
    {
        IDialogueContent content = pending.content;
        for (int i = 0; i < content.Length; i++)
        {
            MonitorDialogueLine line = SpawnLine(pending.color, pending.prefix);
            pending.onLineSpawned?.Invoke(line);
            await line.TypeAsync(content[i], token);

            if (i < content.Length - 1)
                await UniTask.WaitForSeconds(lineDelay, cancellationToken: token);
        }
    }

    private MonitorDialogueLine SpawnLine(Color lineColor, string prefix)
    {
        MonitorDialogueLine line = Instantiate(linePrefab, lineRoot);
        line.gameObject.SetActive(true);
        line.SetStyle(lineColor, prefix);

        spawnedLines.Enqueue(line);

        LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransform);
        scrollRect.DOVerticalNormalizedPos(0f, SCROLL_RECT_AUTO_DURATION);

        return line;
    }

    private async UniTaskVoid ClearLinesAsync(CancellationToken token)
    {
        isClearing = true;

        foreach (MonitorDialogueLine line in spawnedLines)
        {
            await line.BackspaceAsync(token);
        }

        ClearLines();
        isClearing = false;
    }

    private void ClearLines()
    {
        foreach (MonitorDialogueLine line in spawnedLines)
        {
            if (line != null)
                Destroy(line.gameObject);
        }

        spawnedLines.Clear();
    }

    public void EnqueueDialogue(IDialogueContent content, Color lineColor, string prefix, Action<MonitorDialogueLine> onLineSpawned = null)
    {
        if (isClearing)
        {
            CancelTyping();
            isClearing = false;
            ClearLines();
        }

        pendingLines.Enqueue(new PendingLine(content, lineColor, prefix, onLineSpawned));

        if (isTyping)
            return;

        typingCts ??= new CancellationTokenSource();
        ProcessQueueAsync(typingCts.Token).Forget();
    }

    public void Clear()
    {
        if (isClearing)
            return;

        CancelTyping();
        isTyping = false;
        pendingLines.Clear();

        typingCts = new CancellationTokenSource();
        ClearLinesAsync(typingCts.Token).Forget();
    }
}
