using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine;
using System;

public enum PhoneSelectType
{
    None,
    Negative,
    Positive,
    InspectionRelease
}

public enum PhoneCaller
{
    None,
    Kalix,
    Vera,
    Graham,
    Dismas
}

public class PlayerPhoneSelectData
{
    public PhoneSelectType selectType;
    public DescriptionData playerContent;
    public PhoneDescriptionData response;
    public GameEventType gameEvent;
}

public class PhoneDescriptionData : IDialogueContent
{
    public const char SENTENCE_SEPARATOR = '|';

    private string[] cachedSentences = Array.Empty<string>();
    private LocalizedString sentences;

    public PlayerPhoneSelectData[] playerSelectDataList;
    public int dayAnimationLine;
    public Sprite image;
    public List<string> tutorialImageKeys = new List<string>();
    public PhoneCaller caller;
    public string this[int index] => cachedSentences[index];
    public int Length => cachedSentences.Length;

    private void HandleStringChanged(string value)
    {
        cachedSentences = value.Split(SENTENCE_SEPARATOR);
    }

    public void SetRuntimeData(LocalizedString newSentences, PlayerPhoneSelectData[] selects)
    {
        if (sentences != null)
            sentences.StringChanged -= HandleStringChanged;

        sentences = newSentences;
        playerSelectDataList = selects;

        if (sentences != null)
            sentences.StringChanged += HandleStringChanged;
    }
}
