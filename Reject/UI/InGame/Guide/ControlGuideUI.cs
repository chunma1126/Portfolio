using UnityEngine.UI;
using UnityEngine;
using MessagePipe;
using VContainer;
using System;

public class ControlGuideUI : MonoBehaviour
{
    private IDisposable controlGuideSubscription;
    private ControlGuideItem[] controlGuideItems;
        
    [Inject]
    private void Configure(ISubscriber<ControlGuideData[]> subscriber)
    {
        controlGuideSubscription = subscriber.Subscribe(HandleControlGuideData);
    }
    
    private void Awake()
    {
        controlGuideItems = GetComponentsInChildren<ControlGuideItem>(true);
    }

    private void Start()
    {
        HandleControlGuideData(null);
    }

    private void OnDestroy()
    {
        controlGuideSubscription?.Dispose();
    }
    
    private void HandleControlGuideData(ControlGuideData[] controlGuideData)
    {
        if (controlGuideData == null && controlGuideItems == null)
        {
            return;
        }
        
        if (controlGuideData == null)
        {
            foreach (var item in controlGuideItems)
            {
                item.gameObject.SetActive(false);
            }
            return;
        }
        for (var index = 0; index < controlGuideItems.Length; index++)
        {
            if (index < controlGuideData.Length)
            {
                controlGuideItems[index].gameObject.SetActive(true);
                controlGuideItems[index].SetData(controlGuideData[index]);
            }
            else
            {
                controlGuideItems[index].gameObject.SetActive(false);
            }
        }

        // 자식 ContentSizeFitter가 부모 LayoutGroup보다 늦게 계산되는 문제로, 자식부터 강제 리빌드 후 부모를 리빌드한다
        foreach (var item in controlGuideItems)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(item.transform as RectTransform);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(controlGuideItems[0].transform.parent as RectTransform);
    }
}