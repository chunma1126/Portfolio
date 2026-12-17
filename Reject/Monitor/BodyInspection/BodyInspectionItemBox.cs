using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;
using TMPro;

public class BodyInspectionItemBox : MonoBehaviour
{
    private const string REQUEST_SUBMIT_KEY = "REQUEST_SUBMIT";
    private const string REQUEST_DONE_KEY = "REQUEST_DONE";
    private const string REQUEST_DISABLE_KEY = "REQUEST_DISABLE";

    private ItemFieldSO currentItem;
    private IDisposable itemSubscription;
    private Color originConfiscateButtonColor;
    private WindowBodyInspection bodyInspectionWindow;
    
    [Inject] private ItemInspectionList itemInspectionList;
    [Inject] private ToDayScoreCounter toDayScoreCounter;
    [Inject] private IPublisher<StringEventType, string> storyEventPublisher;
    
    [SerializeField] private Image itemImage;
    [SerializeField] private ScanBox scanBox;
    [SerializeField] private SFXPlayer requestSound;
    [SerializeField] private ManualCheckData weaponImpoundManual;

    [Header("Confiscate Button")] 
    [SerializeField] private Image confiscateButtonImage;
    [SerializeField] private LocalizeStringEvent confiscateButtonText;
    [SerializeField] private Color pressConfiscateButtonColor;
    [SerializeField] private Color disableConfiscateButtonColor;
    
    [Header("Item info")] 
    [SerializeField] private TextMeshProUGUI itemCategoryText;
    [SerializeField] private TextMeshProUGUI itemPositionText;
        
    [Inject]
    private void Configure(ISubscriber<NpcBodyInspectionItemSlot> subscriber)
    {
        itemSubscription = subscriber.Subscribe(HandleSetItem);
    }

    private void Awake()
    {
        bodyInspectionWindow = GetComponentInParent<WindowBodyInspection>();
        originConfiscateButtonColor = confiscateButtonImage.color;
    }

    private void Start()
    {
        Clear();
    }

    private void OnDestroy()
    {
        itemSubscription?.Dispose();
    }

    private void SetActiveConfiscateButton(bool active)
    {
        confiscateButtonImage.color = active ? originConfiscateButtonColor : pressConfiscateButtonColor;
        confiscateButtonText.StringReference.SetReference(Local.BODY_INSPECTION_WINDOW_TABLE, active ? REQUEST_SUBMIT_KEY : REQUEST_DONE_KEY);
        confiscateButtonImage.raycastTarget = active;
    }

    private void SetDisableConfiscateButton()
    {
        confiscateButtonImage.color = disableConfiscateButtonColor;
        confiscateButtonText.StringReference.SetReference(Local.BODY_INSPECTION_WINDOW_TABLE, REQUEST_DISABLE_KEY);
        confiscateButtonImage.raycastTarget = false;
    }

    private void Show()
    {
        itemImage.gameObject.SetActive(true);
        itemImage.sprite = currentItem.sprite;

        confiscateButtonImage.gameObject.SetActive(true);
        if (currentItem.isStoryItem)
        {
            if (bodyInspectionWindow.CurrentNPCData.npcDialogueInfo.dialogueData.SubmitItem == null)
                SetDisableConfiscateButton();
            else
                SetActiveConfiscateButton(true);
        }
        else
            SetActiveConfiscateButton(!itemInspectionList.Contains(currentItem));
    }

    private void Hide()
    {
        itemImage.gameObject.SetActive(false);
        itemImage.sprite = null;
        confiscateButtonImage.gameObject.SetActive(false);
    }
    
    private void HandleSetItem(NpcBodyInspectionItemSlot slot)
    {
        currentItem = slot.item;
        if (currentItem == null)
            Hide();
        else
        {
            Show();
            itemCategoryText.SetText(currentItem.LocalizedCategory);
            var localString = LocalizationSettings.StringDatabase.
                GetLocalizedString(Local.BODY_INSPECTION_WINDOW_TABLE,slot.position.ToString().ToUpper());
            itemPositionText.SetText(localString);
        }
        
        scanBox.Clear();
        scanBox.AddData(currentItem);
    }

    public void Clear()
    {
        Hide();
        scanBox.Clear();
    }
    
    public void ConfiscateItem()
    {
        requestSound.Play();

        if (currentItem != null && currentItem.isStoryItem)
        {
            if (!itemInspectionList.Contains(currentItem))
                itemInspectionList.Enqueue(currentItem);
            bodyInspectionWindow.RefreshPointStates();

            storyEventPublisher.Publish(StringEventType.StoryEvent, DescriptionKey.SUBMIT_ITEM);
            SetActiveConfiscateButton(false);
            return;
        }

        if(currentItem != null && !itemInspectionList.Contains(currentItem))
            itemInspectionList.Enqueue(currentItem);
        bodyInspectionWindow.RefreshPointStates();

        bool isWeapon = currentItem != null && currentItem.itemCategory == NPCItemCategory.Weapon;
        bool canImpound = weaponImpoundManual.CompareTo(currentItem, bodyInspectionWindow.CurrentNPCData, out _) == CheckResult.Correct;
        if (canImpound)
        {
            toDayScoreCounter.CorrectCount.AddTrustScore(1, TrustLogType.Impound);
            toDayScoreCounter.BodyImpoundCount.Increase();
        }
        else if (!isWeapon)
            toDayScoreCounter.AddWrongImpound();

        SetActiveConfiscateButton(false);
    }
    
}