using System;
using System.Collections.Generic;
using MessagePipe;
using UnityEngine;
using VContainer;

public class TrustLog : MonoBehaviour
{
    private readonly Queue<TrustLogLine> LINE_QUEUE = new Queue<TrustLogLine>();

    private IDisposable trustSubscription;

    [SerializeField] private RectTransform lineParent;
    [SerializeField] private TrustLogLine linePrefab;
    [SerializeField] private int maxLineCount;

    [Inject]
    private void Configure(ISubscriber<TrustEvent> subscriber)
    {
        trustSubscription = subscriber.Subscribe(HandleLog);
    }

    private void OnDestroy()
    {
        trustSubscription?.Dispose();
    }

    private void HandleLog(TrustEvent trustEvent)
    {
        TrustLogLine line = Instantiate(linePrefab, lineParent);
        line.Init(trustEvent);
        LINE_QUEUE.Enqueue(line);

        while (LINE_QUEUE.Count > maxLineCount)
        {
            TrustLogLine oldLine = LINE_QUEUE.Dequeue();
            if (oldLine != null)
                oldLine.Hide();
        }
    }
}