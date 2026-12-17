using System.Collections.Generic;
using MessagePipe;
using UnityEngine;
using UnityEngine.Localization;
using VContainer;

[System.Serializable]
public class ControlGuideData
{
    public LocalizedString localizedControlName;
    public Sprite controlSprite;
}

[System.Serializable]
public class ControlGuide
{
    private static readonly Dictionary<ControlGuide, ControlGuideData[]> ACTIVE_GUIDE_DICT = new Dictionary<ControlGuide, ControlGuideData[]>();

    [Inject] private IPublisher<ControlGuideData[]> controlGuidePublisher;

    [SerializeField] private ControlGuideData[] controlGuideDataList;

    public void Apply()
    {
        ACTIVE_GUIDE_DICT[this] = controlGuideDataList;
        controlGuidePublisher.Publish(controlGuideDataList);
    }

    public void UnApply()
    {
        if (!ACTIVE_GUIDE_DICT.Remove(this))
            return;

        ControlGuideData[] remainDataList = null;
        foreach (var dataList in ACTIVE_GUIDE_DICT.Values)
        {
            remainDataList = dataList;
            break;
        }
        controlGuidePublisher.Publish(remainDataList);
    }
}