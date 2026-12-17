using UnityEngine.Localization.Components;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Cysharp.Text;
using DG.Tweening;
using UnityEngine;
using MessagePipe;
using VContainer;
using TMPro;

public class WindowItemInspection : WindowMonitorBase
{
    private const int ITEM_COUNT = 6;
    private const int CONVEYOR_OPEN_DISPLAY_DAY = 3;
    private const float HIDE_DELAY_TIME = 1.5f;
    private const string PASS_KEY = "PASS";
    private const string COMPLETE_KEY = "COMPLETE";
    
    private readonly Vector2 PANEL_OFFSET = new Vector2(15, 5);
    
    private bool isEmpty;

    private Color passButtonTextOriginColor;
    private LocalizeStringEvent passButtonLocalize;
    private NPCData currentNPCData;
    private ItemInspectionWindowAnimator itemInspectionWindowAnimator;
    private ItemInspectionManual itemInspectionManual;
    private TutorialObject tutorialObject;

    [Inject] private ItemInspectionList itemInspectionList;
    [Inject] private MonitorWindowManager monitorWindowManager;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private ToDayScoreCounter toDayScoreCounter;
    [Inject] private JudgmentController judgmentController;
    [Inject] private ItemPropChannel itemPropChannel;
    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    [Inject] private Day day;

    [SerializeField] private RectTransform panel;
    [SerializeField] private TextMeshProUGUI panelText;
    [Space]
    [SerializeField] private Image dropBoxImage;
    [SerializeField] private RectTransform dropBox;
    [SerializeField] private SFXPlayer stowSound;
    [SerializeField] private SFXPlayer arriveSound;
    [SerializeField] private SFXPlayer infoPopupSound;
    [SerializeField] private SFXPlayer bootOnSound;
    [Space]
    [SerializeField] private Image passButtonImage;
    [SerializeField] private TextMeshProUGUI passButtonText;
    [SerializeField] private Color passButtonDisableColor;
    [SerializeField] private Color passButtonTextDisableColor;

    [Header("RailItem info")] 
    [SerializeField] private Transform railItemParent;
    [SerializeField] private RailItem railItemPrefab;
    
    public RectTransform DropBox => dropBox;
    public override float HideDuration => hideDuration + (isEmpty ? 0 : HIDE_DELAY_TIME);
        
    protected override void Awake()
    {
        base.Awake();
        itemInspectionWindowAnimator = GetComponent<ItemInspectionWindowAnimator>();
        itemInspectionManual = GetComponentInChildren<ItemInspectionManual>(true);
        tutorialObject = GetComponent<TutorialObject>();
        passButtonTextOriginColor = passButtonText.color;
        passButtonLocalize = passButtonText.GetComponent<LocalizeStringEvent>();
        
        if (TryGetComponent<DragHandler>(out var handler))
            handler.enabled = false;
    }

    private void Start()
    {
        itemPropChannel.gameObject.SetActive(true);

        if (day.DisplayDay < CONVEYOR_OPEN_DISPLAY_DAY)
            itemInspectionList.Clear();

        HidePanel();
        HandleActivePassButton();
        HandleClearRailItem();

        isEmpty = itemInspectionList.Count <= 0;
        bootOnSound.Play();
        PlayScrollAnimation();

        passButtonLocalize.StringReference.SetReference(Local.MONITOR_CANVAS_TABLE, itemInspectionList.Count <= ITEM_COUNT ? COMPLETE_KEY : PASS_KEY);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (itemPropChannel != null)
            itemPropChannel.gameObject.SetActive(false);
    }

    private void HandleActivePassButton()
    {
        passButtonImage.raycastTarget = true;
        passButtonImage.color = Color.white;
        passButtonText.color = passButtonTextOriginColor;
    }
    
    private void HandleScrollComplete()
    {
        HandleActivePassButton();
        tutorialObject.Play();
    }

    private void HandleClearRailItem()
    {
        for (int i = railItemParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(railItemParent.GetChild(i).gameObject);
        }
    }
    
    private void HandleMakeRailItem()
    {
        arriveSound.Play();
        foreach (var item in itemInspectionList.Get(ITEM_COUNT))
        {
            if (item == null)
                break;
            
            var newRailItem = Instantiate(railItemPrefab, railItemParent);   
            newRailItem.Init(item, itemPropChannel);
        }
    }

    protected override Sequence BuildHideSequence()
    {
        var seq = DOTween.Sequence();
        seq.SetLink(gameObject);
        seq.AppendCallback(() =>
        {
            for (int i = 0; i< dropBox.childCount; i++)
                dropBox.GetChild(i).gameObject.SetActive(false); 
        });
        seq.JoinCallback(itemInspectionWindowAnimator.LockBucket);
        if (!isEmpty)
            seq.AppendInterval(HIDE_DELAY_TIME);
        seq.Append(base.BuildHideSequence());
        seq.AppendCallback(() =>
        {
            var window = screenWindowManager.Open<WindowMonitor>(WindowType.Monitor);
            window.ClickDownButton();
            gameEventPublisher.Publish(GameEventType.JudgmentUnlock);
        });
        
        return seq;
    }

    public void Init(NPCData npcData)
    {
        currentNPCData = npcData;
    }
    
    public void ShowPanel(ItemFieldSO itemFieldSo)
    {
        infoPopupSound.Play();
        panelText.SetText(itemFieldSo.GetItemInspectionDescription());
        panel.gameObject.SetActive(true);
    }

    public void MovePanel(PointerEventData eventData)
    {
        RectTransform parent = (RectTransform)panel.parent;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position, eventData.enterEventCamera, out Vector2 local);
        panel.anchoredPosition = local + PANEL_OFFSET;
    }
    
    public void HidePanel()
    {
        panel.gameObject.SetActive(false);
    }

    public void ShowDropBox()
    {
        dropBoxImage.gameObject.SetActive(true);
    }
    
    public void HideDropBox()
    {
        dropBoxImage.gameObject.SetActive(false);
    }
    
    public void PlayStowSound()
    {
        stowSound.Play();
    }

    public void RemoveInNPCInventory(ItemFieldSO item)
    {
        currentNPCData.npcItemInventory.RemoveItem(item);
    }
    
    public void ChangePassButton()
    {
        passButtonImage.raycastTarget = false;
        passButtonImage.color = passButtonDisableColor;
        passButtonText.color = passButtonTextDisableColor;

        if (itemInspectionList.Count <= ITEM_COUNT)
        {
            passButtonLocalize.StringReference.SetReference(Local.MONITOR_CANVAS_TABLE, COMPLETE_KEY);
        }
    }

    public void CheckCanImpound(ItemFieldSO itemFieldSo)
    {
        if (!itemInspectionManual.CanImpound(itemFieldSo, currentNPCData))
        {
            toDayScoreCounter.AddWrongImpound();
            return;
        }

        toDayScoreCounter.CorrectCount.AddTrustScore(1, TrustLogType.Impound);
        toDayScoreCounter.ItemImpoundCount.Increase();
        judgmentController.ReportIllegalItem();
    }
    
    public void PlayScrollAnimation()
    {
        if (itemInspectionList.Count <= 0)
            monitorWindowManager.Close(this);
        else
            itemInspectionWindowAnimator.PlayScroll(HandleClearRailItem,HandleMakeRailItem,HandleScrollComplete);
    }
}