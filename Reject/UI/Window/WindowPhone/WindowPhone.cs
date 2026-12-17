using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using MessagePipe;
using VContainer;
using System;

public class WindowPhone : WindowBase
{
    private PhoneDialogueBoxController phoneDialogueBoxController;
    private WindowPhoneChoiceController choiceController;
    private PhoneDescriptionData descriptionData;
    
    private IPublisher<GameEventType> gameEventPublisher;
    [Inject] private InGamePlayerDialogueController playerDialogueController;
    [Inject] private MouseModeController mouseModeController;
    [Inject] private Day day;
    [Inject] private MoneyData moneyData;
    [Inject] private PhaseManager phaseManager;
    [Inject] private TodayShoppingList todayShoppingList;

    [SerializeField] [Range(1,3)] private float endConversationDelay;
    
    [Inject]
    private void Configure(IPublisher<GameEventType> publisher)
    {
        gameEventPublisher = publisher;
    }
    
    public override void Init()
    {
        choiceController = GetComponentInChildren<WindowPhoneChoiceController>();
        phoneDialogueBoxController = GetComponentInChildren<PhoneDialogueBoxController>();
        mouseModeController.Request(this);
    }
    
    public override void Hide()
    {
        phoneDialogueBoxController.Pause();
        mouseModeController.Release(this);
        base.Hide();
    }
        
    private async UniTaskVoid SelectAsync()
    {
        if (descriptionData.playerSelectDataList == null || descriptionData.playerSelectDataList.Length == 0)
        {
            DelayEndConversation().Forget();
            return;
        }

        PlayerPhoneSelectData data = await playerDialogueController.SelectAsync(descriptionData.playerSelectDataList, destroyCancellationToken);
        switch (data.selectType)
        {
            case PhoneSelectType.None:
                FinishCallAsync().Forget();
                break;
            case PhoneSelectType.InspectionRelease:
                OnInspectionReleaseButtonClicked(data);
                break;
            case PhoneSelectType.Positive:
            case PhoneSelectType.Negative:
            default:
                ButtonClicked(data);
                break;
        }
    }

    private void OnInspectionReleaseButtonClicked(PlayerPhoneSelectData data)
    {
        gameEventPublisher.Publish(data.gameEvent);
        ButtonClicked(data);
    }
    
    private async UniTaskVoid DelayEndConversation()
    {
        await UniTask.WaitForSeconds(endConversationDelay);
                
        FinishCallAsync().Forget();
    }

    private async UniTaskVoid FinishCallAsync()
    {
        if (!await CanStartFirstShoppingAsync())
        {
            EndConversation();
            return;
        }

        await phoneDialogueBoxController.EndDialogue();
        SpawnShoppingItem();
    }

    private async UniTask<bool> CanStartFirstShoppingAsync()
    {
        bool isFirstShopping = day.DisplayDay == EventScheduler.FIRST_SHOPPING_DAY && phaseManager.IsPhaseActive(GamePhaseState.Briefing) && !todayShoppingList.HasOrdered;
        if (!isFirstShopping)
            return false;

        var shoppingItems = await DataManager.GetAllShoppingData();
        return shoppingItems.Values.Any(item => moneyData.Money >= item.itemPrice);
    }
    
    private void ButtonClicked(PlayerPhoneSelectData data)
    {
        if (data.response == null)
        {
            DelayEndConversation().Forget();
            return;
        }
        
        descriptionData = data.response;
        phoneDialogueBoxController.PlayResponse(data);
    }
    
    private async UniTaskVoid EndLinesAsync(Action onEnd)
    {
        await phoneDialogueBoxController.EndDialogue();
        onEnd?.Invoke();
    }
    
    public void Play(IDialogueContent dialogueContent)
    {
        descriptionData = dialogueContent as PhoneDescriptionData;
        phoneDialogueBoxController.ResetState();
        phoneDialogueBoxController.SetCaller(descriptionData.caller);
        phoneDialogueBoxController.Play(() => SelectAsync().Forget(), dialogueContent, descriptionData.dayAnimationLine);
    }

    public void SetMonitorHold(bool isMonitorHold)
    {
        phoneDialogueBoxController.SetMonitorHold(isMonitorHold);
    }

    public void SpawnShoppingItem()
    {
        choiceController.SpawnChoiceButton().Forget();
    }
    
    public void PlayDasmas(string text, Action onEnd)
    {
        phoneDialogueBoxController.ResetState();
        phoneDialogueBoxController.SetCaller(PhoneCaller.Dismas);
        phoneDialogueBoxController.Play(() => EndLinesAsync(onEnd).Forget(), new DialogueContentWrapper(text.Split(PhoneDescriptionData.SENTENCE_SEPARATOR)));
    }
    
    public void EndConversation()
    {
        phoneDialogueBoxController.EndConversation();
    }
}