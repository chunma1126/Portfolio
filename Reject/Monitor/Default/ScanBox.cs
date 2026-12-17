using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Cysharp.Text;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using MessagePipe;
using UnityEngine;
using VContainer;

public class ScanBox : MonoBehaviour,IPointerClickHandler,IRectTransform
{
    private const int FILL_ORIGIN_LEFT = 0;
    private const int FILL_ORIGIN_RIGHT = 1;
    private const float SCAN_DURATION = 0.4f;

    private readonly List<ICheckTarget> DATA_LIST = new List<ICheckTarget>();

    private Image box;
    private Tween scanTween;
    private IPublisher<CheckData> checkPublisher;

    private RectTransform rectTransform;
    public RectTransform RectTransform
    {
        get
        {
            rectTransform ??= transform as RectTransform;
            return rectTransform;
        }
    }
        
    [Inject]
    private void Configure(IPublisher<CheckData> publisher)
    {
        checkPublisher = publisher;
    }
    
    private void Awake()
    {
        box = GetComponent<Image>();
    }
    
    private void Start()
    {
        box.fillOrigin = FILL_ORIGIN_RIGHT;
        box.fillAmount = 0;
    }
    
    private void HandleBoxFill(float value)
    {
        box.fillOrigin = value < 1f ? FILL_ORIGIN_RIGHT : FILL_ORIGIN_LEFT;
        box.fillAmount = value < 1f ? value : 2f - value;
    }
    
    public void Clear()
    {
        DATA_LIST.Clear();
    }
    
    public void AddData(ICheckTarget data)
    {
        if (data == null)
            return;

        DATA_LIST.Add(data);
    }
    
    public virtual void Scan()
    {
        scanTween?.Kill();
        scanTween = DOVirtual.Float(0f, 2f, SCAN_DURATION, HandleBoxFill)
            .SetEase(Ease.Linear)
            .SetLink(gameObject);
    }
        
    public void OnPointerClick(PointerEventData eventData)
    {
        CheckData checkData = new CheckData
        {
            rectTransform = RectTransform,
            dataList = DATA_LIST.ToArray()
        };
        
        checkPublisher.Publish(checkData);
    }
    
    [ContextMenu("Print")]
    public void Print()
    {
        Utf8ValueStringBuilder builder = ZString.CreateUtf8StringBuilder();
        builder.Append("갯수");
        builder.Append(": ");
        builder.Append(DATA_LIST.Count);
        foreach (var item in DATA_LIST)
        {
            builder.AppendLine();
            builder.Append(item.GetType().Name);
            AppendFields(ref builder, item, 1);
        }
        Debug.Log(builder.ToString());
        builder.Clear();
    }
    
    private static void AppendFields(ref Utf8ValueStringBuilder builder, object target, int depth)
    {
        const BindingFlags FLAGS = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        for (Type type = target.GetType(); type != null && type != typeof(ScriptableObject) && type != typeof(object); type = type.BaseType)
        {
            foreach (FieldInfo field in type.GetFields(FLAGS))
            {
                bool isSerialized = field.IsPublic || field.IsDefined(typeof(SerializeField));
                if (!isSerialized)
                    continue;

                builder.AppendLine();
                builder.Append(' ', depth * 2);
                builder.Append(field.Name);
                builder.Append(": ");
                AppendValue(ref builder, field.GetValue(target), depth);
            }
        }
    }

    private static void AppendValue(ref Utf8ValueStringBuilder builder, object value, int depth)
    {
        switch (value)
        {
            case null:
                builder.Append("null");
                break;
            case UnityEngine.Object obj:
                builder.Append(obj.name);
                builder.Append(" (");
                builder.Append(obj.GetType().Name);
                builder.Append(')');
                break;
            case string or Enum:
                builder.Append(value.ToString());
                break;
            case IEnumerable list:
                int index = 0;
                foreach (object element in list)
                {
                    builder.AppendLine();
                    builder.Append(' ', (depth + 1) * 2);
                    builder.Append('[');
                    builder.Append(index++);
                    builder.Append("] ");
                    AppendValue(ref builder, element, depth + 1);
                }
                break;
            default:
                if (value.GetType().IsPrimitive || value is decimal)
                    builder.Append(value.ToString());
                else
                    AppendFields(ref builder, value, depth + 1);
                break;
        }
    }
}