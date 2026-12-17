using UnityEngine.Localization.Components;
using UnityEngine.UI;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class StartBodyInspectionButton : MonitorButton
{
    private const int XRAY_OPEN_DISPLAY_DAY = 2;
    private const string BODY_SEARCH_KEY = "BODY_SEARCH";
    private const string DECISION_KEY = "DECISION";

    private IDisposable npcDataSubscription;
    private TutorialObject judgmentTutorialObject;

    [Inject] private IPublisher<CheckReport> publisher;
    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private Day day;

    [SerializeField] private Image iconImage;
    [SerializeField] private Sprite bodySearchSprite;
    [SerializeField] private Sprite decisionSprite;
    [SerializeField] private LocalizeStringEvent labelText;
    [SerializeField] private SFXPlayer clickSound;
    [SerializeField] private InputReader inputReader;

    private bool IsXrayLocked => day.DisplayDay < XRAY_OPEN_DISPLAY_DAY;
    protected override bool CanClick => base.CanClick && !inputReader.IsCancelLocked;

    private void Awake()
    {
        judgmentTutorialObject = GetComponent<TutorialObject>();
    }

    [Inject]
    private void ConfigureNpcData(ISubscriber<NPCData> subscriber)
    {
        npcDataSubscription = subscriber.Subscribe(HandleNpcData);
    }

    protected override void OnDestroy()
    {
        npcDataSubscription?.Dispose();
        base.OnDestroy();
    }

    private void HandleNpcData(NPCData npcData)
    {
        iconImage.sprite = IsXrayLocked ? decisionSprite : bodySearchSprite;
        labelText.StringReference.SetReference(Local.MONITOR_CANVAS_TABLE, IsXrayLocked ? DECISION_KEY : BODY_SEARCH_KEY);
    }

    protected override void OnClick()
    {
        clickSound.Play();
        if (IsXrayLocked)
        {
            screenWindowManager.Open<WindowMonitor>(WindowType.Monitor).ClickDownButton();
            judgmentTutorialObject.Play();
            gameEventPublisher.Publish(GameEventType.JudgmentUnlock);
            return;
        }

        publisher.Publish(new CheckReport()
        {
            inquiry = DescriptionKey.REQUIRE_BODY_INSPECTION
        });
    }
}
