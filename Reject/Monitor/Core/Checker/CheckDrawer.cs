using System.Collections.Generic;
using UnityEngine.UI.Extensions;
using UnityEngine;
using DG.Tweening;
using System;

public class CheckDrawer : MonoBehaviour,IRectTransform
{
    private static readonly Vector2 LINE_DISTANCE_RANGE = new Vector2(300f, 1200f);

    private UILineRenderer line1;
    private UILineRenderer line2;
    private Sequence drawSequence;
    private RectTransform canvasRt;
    private RectTransform rectTransform;
        
    [SerializeField] [Range(0, 5)] private float lineThickness = 1;
    [SerializeField] [Range(0, 1.5f)] private Vector2 lineDrawDurationRange = new Vector2(0.3f,0.7f);
    [SerializeField] private Color lineColor;
    [SerializeField] private bool isDot;
    [SerializeField] [Range(1f, 50f)] private float dotGap = 10f;
    [SerializeField] [Range(1f, 50f)] private float dotSize = 5f;
    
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
        RectTransform rt = RectTransform;
        
        var canvas = GetComponentInParent<Canvas>().rootCanvas;
        canvasRt = canvas.transform as RectTransform;
        
        line1 = CreateLineObject(rt, "CheckLine1");
        line2 = CreateLineObject(rt, "CheckLine2");
    }

    private UILineRenderer CreateLineObject(RectTransform parentRt, string objectName)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform));

        UILineRenderer lr = go.AddComponent<UILineRenderer>();
        lr.raycastTarget = false;
        lr.Points = new Vector2[] { Vector2.zero, Vector2.zero };

        RectTransform rt = go.transform as RectTransform;
        rt.SetParent(parentRt, false);

        return lr;
    }

    // Draw 시점마다 부모 rect를 다시 읽는다. Awake 시점 값은 레이아웃 전이라 다를 수 있고,
    // 다른 UI가 SetAsLastSibling으로 위로 올라온 뒤에도 라인이 맨 위에 그려져야 한다.
    private void PrepareLine(UILineRenderer lr)
    {
        RectTransform parentRt = RectTransform;
        RectTransform rt = lr.rectTransform;

        rt.SetAsLastSibling();
        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one;
        rt.sizeDelta = parentRt.sizeDelta;

        lr.LineThickness = lineThickness;
        lr.color = lineColor;
    }

    private void ApplyPoints(UILineRenderer lr, Vector2[] points)
    {
        if (!isDot)
        {
            lr.Segments = null;
            lr.Points = points;
        }
        else
        {
            lr.Points = null;
            lr.Segments = BuildDotSegments(points);
        }
        lr.SetAllDirty();
    }

    // ponytail: UILineRenderer는 Points/Segments가 둘 다 비면 vh.Clear()를 안 해서 이전 메시가 남는다.
    // 겹친 두 점 = 길이 0 라인 (CreateLineObject의 초기 상태와 동일).
    private void ClearLine(UILineRenderer lr)
    {
        lr.Segments = null;
        lr.Points = new Vector2[] { Vector2.zero, Vector2.zero };
        lr.SetAllDirty();
    }

    private List<Vector2[]> BuildDotSegments(Vector2[] points)
    {
        List<Vector2[]> segments = new List<Vector2[]>();
        float carried = 0f;

        for (int i = 0; i < points.Length - 1; i++)
        {
            Vector2 a = points[i];
            Vector2 b = points[i + 1];
            Vector2 dir = (b - a).normalized;
            float segLen = Vector2.Distance(a, b);
            float pos = carried;

            while (pos < segLen)
            {
                float dotEnd = Mathf.Min(pos + dotSize, segLen);
                segments.Add(new Vector2[] { a + dir * pos, a + dir * dotEnd });
                pos = dotEnd + dotGap;
            }

            carried = pos - segLen;
        }

        return segments;
    }

    private Sequence BuildDrawTween(UILineRenderer lr, Vector2 start, Vector2 corner, Vector2 end, float duration)
    {
        float seg1Len = Vector2.Distance(start, corner);
        float seg2Len = Vector2.Distance(corner, end);
        float total = Mathf.Max(seg1Len + seg2Len, 0.0001f);
        float duration1 = duration * (seg1Len / total);
        float duration2 = duration * (seg2Len / total);

        ApplyPoints(lr, new Vector2[] { start, start });

        Sequence seq = DOTween.Sequence();
        seq.Append(DOVirtual.Float(0f, 1f, duration1, t =>
        {
            Vector2 cur = Vector2.Lerp(start, corner, t);
            ApplyPoints(lr, new Vector2[] { start, cur });
        }));
        seq.Append(DOVirtual.Float(0f, 1f, duration2, t =>
        {
            Vector2 cur = Vector2.Lerp(corner, end, t);
            ApplyPoints(lr, new Vector2[] { start, corner, cur });
        }));
        return seq;
    }

    public void Draw(RectTransform from, RectTransform to, Action onComplete = null)
    {
        Erase();
                
        PrepareLine(line1);
        PrepareLine(line2);

        Vector2 p1 = canvasRt.InverseTransformPoint(from.position);
        Vector2 p2 = canvasRt.InverseTransformPoint(to.position);
        Vector2 mid = (p1 + p2) * 0.5f;
        
        Vector2 corner1 = new Vector2(mid.x, p1.y);
        Vector2 corner2 = new Vector2(mid.x, p2.y);

        float t = Mathf.InverseLerp(LINE_DISTANCE_RANGE.x, LINE_DISTANCE_RANGE.y, Vector2.Distance(p1, p2));
        float duration = Mathf.Lerp(lineDrawDurationRange.x, lineDrawDurationRange.y, t);
        //ColorLog.Log($"현재 스캔에 걸린 시간 : {duration}초");
                
        Sequence seq = DOTween.Sequence();
        seq.Append(BuildDrawTween(line1, p1, corner1, mid, duration));
        seq.Join(BuildDrawTween(line2, p2, corner2, mid, duration));
        if (onComplete != null)
        {
            seq.AppendInterval(0.15f).OnComplete(onComplete.Invoke);
        }
        seq.SetLink(gameObject);
        drawSequence = seq;
    }

    public void Erase()
    {
        drawSequence?.Kill();
        drawSequence = null;

        ClearLine(line1);
        ClearLine(line2);
    }

}