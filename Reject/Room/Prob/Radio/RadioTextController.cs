using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using VContainer;
using System;

public class RadioTextController : MonoBehaviour, IVisible
{
    private float dwellTimer;
    private bool isShow;
    private bool isTextShown;
    private List<RadioData> radioDataList;
    
    private RadioData activeChannel;
    private RadioText radioText;
    private RadioScreenController radioScreenController;
    private CancellationTokenSource revealCts;

    [Inject] private ScreenWindowManager screenWindowManager;
    
    [Header("Tuning")]
    [SerializeField] private float toleranceAngle = 10f;
    [SerializeField] private float dwellDuration = 1.5f;
    [SerializeField] private float revealHoldDuration = 2f;
    
    [SerializeField] private InputReader inputReader;
    
    
    public bool IsShow => isShow;
    public Func<float> GetCurrentHandleAngle;
    public Action OnRevealStart;
    public Action OnRevealEnd;

    private void Awake()
    {
        radioText = GetComponentInChildren<RadioText>();
        radioScreenController = GetComponent<RadioScreenController>();
    }

    private void Update()
    {
        if (!IsShow || isTextShown || radioDataList == null || radioDataList.Count == 0)
            return;

        RadioData nearest = GetNearestChannel();
        if (nearest == null)
            return;

        float delta = Mathf.Abs(Mathf.DeltaAngle(GetCurrentHandleAngle(), nearest.targetAngle));
        bool isInChannel = delta <= toleranceAngle;

        if (isInChannel)
            TuneIn(nearest);
        else
            TuneOut();
    }
    
    private RadioData GetNearestChannel()
    {
        RadioData nearest = null;
        float minDelta = float.MaxValue;
        foreach (var channel in radioDataList)
        {
            if (channel.targetAngle < 0f)
                continue;

            float delta = Mathf.Abs(Mathf.DeltaAngle(GetCurrentHandleAngle(), channel.targetAngle));
            if (delta < minDelta)
            {
                minDelta = delta;
                nearest = channel;
            }
        }
        return nearest;
    }

    private void TuneIn(RadioData channel)
    {
        if (isTextShown && channel == activeChannel)
            return;

        if (channel != activeChannel)
        {
            activeChannel = channel;
            isTextShown = false;
            dwellTimer = 0f;

            if (channel.isSolved)
                radioScreenController.ShowNoise();
            else
            {
                radioScreenController.SetTexture(channel.radioAnimation.FirstFrame);
                radioScreenController.SetNoiseProgress(0.5f);
            }
        }

        if (channel.isSolved)
            return;
        
        dwellTimer += Time.deltaTime;
        if (dwellTimer >= dwellDuration)
        {
            radioScreenController.ShowChannel(channel.radioAnimation);
            channel.isSolved = true;
            //questBoardData.Add(channel.message);
            StartReveal(channel, false);
        }
    }

    private void TuneOut()
    {
        if (activeChannel == null)
            return;

        LeaveChannel();
    }

    private void LeaveChannel()
    {
        activeChannel = null;
        dwellTimer = 0f;
        radioScreenController.ShowNoise();
        HideText();
    }

    private void StartReveal(RadioData channel, bool isForced)
    {
        CancelReveal();
        revealCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        RevealAsync(channel, isForced, revealCts.Token).Forget();
    }
    
    private async UniTaskVoid RevealAsync(RadioData channel, bool isForced, CancellationToken cancellationToken)
    {
        isTextShown = true;
        OnRevealStart?.Invoke();

        try
        {
            await radioText.Play(channel, cancellationToken);
            await UniTask.WaitForSeconds(revealHoldDuration, cancellationToken: cancellationToken);

            FinishReveal();
        }
        finally
        {
            if (isForced)
                inputReader.SetInput(true);
        }
    }

    private void CancelReveal()
    {
        if (revealCts != null)
        {
            revealCts.Cancel();
            revealCts.Dispose();
            revealCts = null;
        }
    }

    private void FinishReveal()
    {
        radioScreenController.ShowNoise();
        radioText.Hide();
        isTextShown = false;

        if (AllSolved())
        {
            radioScreenController.Off();
            var window = screenWindowManager.Open<WindowPopup>(WindowType.Popup);
            window.Play("더이상 볼 수 있는게 없을거 같다.");
        }
        
        OnRevealEnd?.Invoke();
    }
    
    private void HideText()
    {
        if (!isTextShown)
            return;

        CancelReveal();
        isTextShown = false;
        radioText.Hide();
    }

    public void ForcePlay(RadioData channel)
    {
        inputReader.SetInput(false);

        activeChannel = channel;
        dwellTimer = 0f;
        channel.isSolved = true;
        radioScreenController.ShowChannel(channel.radioAnimation);
        StartReveal(channel, true);
    }
    
    public bool AllSolved()
    {
        if (radioDataList == null)
            return true;
        
        foreach (var channel in radioDataList)
        {
            if (!channel.isSolved)
                return false;
        }
        return true;
    }
    
    public void Show(List<RadioData> dataList)
    {
        radioDataList = dataList;
        Show();
    }
    
    public void Show()
    {
        activeChannel = null;
        dwellTimer = 0f;
        isTextShown = false;

        if (AllSolved())
            radioScreenController.Off();
        else
            radioScreenController.On();

        radioScreenController.ShowNoise();
        isShow = true;
    }
    
    public void Hide()
    {
        CancelReveal();
        radioScreenController.Off();
        radioScreenController.ShowNoise();
        radioText.Hide();
        
        isShow = false;
        activeChannel = null;
        isTextShown = false;
        dwellTimer = 0f;
    }
}