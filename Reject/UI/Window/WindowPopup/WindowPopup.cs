using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

public class WindowPopup : WindowBase
{
    private readonly Queue<string> MESSAGE_QUEUE = new Queue<string>();

    private bool isPlaying;
    private string currentMessage;
    private WindowPopupBox popupBox;
    private WindowPopupBoxText popupBoxText;

    [Inject] private ScreenWindowManager screenWindowManager;

    [SerializeField] private float autoCloseDelay = 2f;

    private async UniTaskVoid PlayFlow()
    {
        const float intervalTime = 1.2f;
        
        isPlaying = true;
        await popupBox.PlayShow();

        while (MESSAGE_QUEUE.Count > 0)
        {
            currentMessage = MESSAGE_QUEUE.Dequeue();
            await popupBoxText.Play(currentMessage);

            if (MESSAGE_QUEUE.Count > 0)
            {
                await UniTask.WaitForSeconds(intervalTime, cancellationToken: destroyCancellationToken);
                continue;
            }

            await UniTask.WaitForSeconds(autoCloseDelay, cancellationToken: destroyCancellationToken);
        }

        currentMessage = null;
        await popupBox.PlayHide();

        if (MESSAGE_QUEUE.Count > 0)
        {
            PlayFlow().Forget();
            return;
        }

        isPlaying = false;
        screenWindowManager.Close(WindowType.Popup);
    }

    public override void Init()
    {
        popupBox = GetComponentInChildren<WindowPopupBox>();
        popupBoxText = GetComponentInChildren<WindowPopupBoxText>();
    }

    public void Play(string message)
    {
        if (message == currentMessage || MESSAGE_QUEUE.Contains(message))
            return;

        MESSAGE_QUEUE.Enqueue(message);

        if (isPlaying)
            return;

        PlayFlow().Forget();
    }
}