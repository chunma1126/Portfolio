using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using DG.Tweening;

public enum DocumentLevel
{
    Level1 = 1,
    Level2 = 2,
    Level3 = 3,
}

public abstract class WindowDocument : WindowMonitorBase
{
    protected float slideStartY = -400f;
    
    protected List<InspectionFieldSO> fieldDataSources;
    protected List<ISetFieldData> fieldDataReceivers;
    
    public override bool CanClose => false;
    public abstract DocumentType DocumentType { get; }

    protected override void Awake()
    {
        base.Awake();
        fieldDataReceivers = GetComponentsInChildren<ISetFieldData>().ToList();
    }

    protected override void OnDestroy()
    {
        foreach (var t in fieldDataReceivers)
            t.ClearData();

        base.OnDestroy();
    }

    protected override Sequence BuildShowSequence()
    {
        float targetY = RectTransform.anchoredPosition.y;
        RectTransform.anchoredPosition = new Vector2(RectTransform.anchoredPosition.x, slideStartY);

        Sequence sequence = base.BuildShowSequence();
        sequence.Join(RectTransform.DOAnchorPosY(targetY, showDuration));
        return sequence;
    }

    protected override Sequence BuildHideSequence()
    {
        Sequence sequence = base.BuildHideSequence();
        sequence.Join(RectTransform.DOAnchorPosY(slideStartY, hideDuration));
        return sequence;
    }
    
    public abstract void Init(IGetFieldDataList data,DocumentLevel level);
}

public abstract class WindowDocument<T> : WindowDocument where T : IGetFieldDataList
{
    public override void Init(IGetFieldDataList data, DocumentLevel level)
    {
        if (data is not T)
        {
            Debug.LogError($"{GetType().Name}: {typeof(T).Name}이 아닌 {data?.GetType().Name} 전달됨");
            return;
        }
        
        fieldDataSources = data. GetInspectionFieldList(level);
        for (int index = 0; index < fieldDataReceivers.Count; index++)
        {    
            if (index < fieldDataSources.Count)
                fieldDataReceivers[index].SetData(fieldDataSources[index]);
            else
                fieldDataReceivers[index].ClearData();
        }
    }
   
}