using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class PlayerDialogueBox : MonoBehaviour
{
    private const string PLAYER_LINE_PREFIX = "> ";

    private MonitorDialogueBox monitorDialogueBox;
    private IDisposable dialogueSubscription;

    [Header("Player Dialogue")]
    [SerializeField] private Color playerColor = Color.cyan;

    [Inject]
    private void Configure(ISubscriber<DialogueChannel, ScreenDialogueMessage> subscriber)
    {
        dialogueSubscription = subscriber.Subscribe(DialogueChannel.PlayerScreen, HandleScreenDialogue);
    }

    private void Awake()
    {
        monitorDialogueBox = GetComponent<MonitorDialogueBox>();
    }

    private void OnDestroy()
    {
        dialogueSubscription?.Dispose();
    }

    private void HandleScreenDialogue(ScreenDialogueMessage message)
    {
        if (!message.HasContent)
        {
            monitorDialogueBox.Clear();
            return;
        }

        monitorDialogueBox.EnqueueDialogue(message.FirstContent, playerColor, PLAYER_LINE_PREFIX);
    }
}
