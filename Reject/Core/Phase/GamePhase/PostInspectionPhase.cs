using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MessagePipe;
using System;
using Utils;
using VContainer;

public class PostInspectionPhase : GamePhase
{
    private readonly Dictionary<int, StoryScene> AFTER_WORK_SCENES = new Dictionary<int, StoryScene>
    {
        { 20, new StoryScene("StoryImage/Scene/2040_Vera_Return", "MONOLOGUE_2040") },
        { 21, new StoryScene("StoryImage/Vera/2150_Vera_Departure", null) },
        { 22, new StoryScene("StoryImage/AfterWork/2250_USB_Delivery_To_Newspaper", null) }
    };

    private readonly Dictionary<int, string> AFTER_WORK_PHONE_IDS = new Dictionary<int, string>
    {
        { 3, "330_1" },
        { 9, "950_1" },
        { 11, "1150_1" },
        { 16, "1650_1" },
        { 17, "1750_1" },
        { 20, "2041_1" },
        { 24, "2450_1" }
    };

    private Board board;
    private FaxMachine faxMachine;
    
    [Inject] private Day day;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private StoryScenePlayer storyScenePlayer;
    [Inject] private IPublisher<GameEventType> gameEventPublisher;
    [Inject] private IPublisher<BooleanEventType, bool> monitorSwitchPublisher;
    [Inject] private IPublisher<DialogueChannel, IDialogueContent> dialoguePublisher;

    public override GamePhaseState PhaseState => GamePhaseState.PostInspection;
    public event Action npcClearCallback;
    public event Action OnEnterPhase;

    private async UniTaskVoid FocusBoardAfterWorkAsync()
    {
        if (AFTER_WORK_SCENES.TryGetValue(day.DisplayDay, out StoryScene scene))
            await storyScenePlayer.PlayAsync(scene, default);

        monitorSwitchPublisher.Publish(BooleanEventType.MonitorSwitch,false);
        gameEventPublisher.Publish(GameEventType.MonitorCancel);
        gameEventPublisher.Publish(GameEventType.FocusBoard);
        faxMachine.OnBlueLight();
        await PublishAfterWorkPhoneAsync();
    }

    private async UniTask PublishAfterWorkPhoneAsync()
    {
        if (!AFTER_WORK_PHONE_IDS.TryGetValue(day.DisplayDay, out string id))
            return;

        PhoneDescriptionData phoneDescription = await DataManager.GetPhoneCallAsync(id);
        if (phoneDescription == null)
        {
            ColorLog.LogWarning($"[AfterWorkPhone] Day [{day.DisplayDay}] Id [{id}] 요청 → 없음(NULL)");
            return;
        }
        ColorLog.LogSuccess($"[AfterWorkPhone] Day [{day.DisplayDay}] Id [{id}] 문장 [{phoneDescription.Length}]개 로드");

        dialoguePublisher.Publish(DialogueChannel.PhoneIncoming, phoneDescription);
    }

    public override void Enter()
    {
        board.Setup();
        npcClearCallback?.Invoke();
        OnEnterPhase?.Invoke();
        FocusBoardAfterWorkAsync().Forget();
    }
    
    public override void Exit()
    {
        day.GoToNextDay();
        CameraControl.ResetCamera();
    }
        
    public void SetFaxMachine(FaxMachine faxMachine) => this.faxMachine = faxMachine;
    public void SetBoard(Board board) => this.board = board;}