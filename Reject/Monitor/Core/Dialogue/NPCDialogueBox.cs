using VContainer.Unity;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;
using Utils;

public class NPCDialogueBox : MonoBehaviour
{
    private MonitorDialogueBox monitorDialogueBox;
    private IDisposable dialogueSubscription;

    [Inject] private IObjectResolver resolver;

    [Header("Npc Dialogue")]
    [SerializeField] private Color npcColor = Color.white;
    [SerializeField] private ScanBox scanbox;
    [SerializeField] private SerializableDictionary<VisitPurposeType,VisitTypeFieldSO> visitTypeFieldDictionary;

    [Inject]
    private void Configure(ISubscriber<DialogueChannel, ScreenDialogueMessage> subscriber)
    {
        dialogueSubscription = subscriber.Subscribe(DialogueChannel.NpcScreen, HandleScreenDialogue);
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

        Action<MonitorDialogueLine> onLineSpawned = null;
        if (message.scanBoxData != null)
            onLineSpawned = line => HandleAddVisitPurposeScanBox(line, message.scanBoxData);

        monitorDialogueBox.EnqueueDialogue(message.FirstContent, npcColor, string.Empty, onLineSpawned);
    }

    private ScanBox CreateScanBox(MonitorDialogueLine line)
    {
        var newScanBox = Instantiate(scanbox, line.transform, false);
        resolver.InjectGameObject(newScanBox.gameObject);

        newScanBox.RectTransform.anchorMin = Vector2.zero;
        newScanBox.RectTransform.anchorMax = Vector2.one;
        newScanBox.RectTransform.offsetMin = Vector2.zero;
        newScanBox.RectTransform.offsetMax = Vector2.zero;

        return newScanBox;
    }

    private void HandleAddVisitPurposeScanBox(MonitorDialogueLine line,NPCDialogueData npcDialogueData)
    {
        if(!visitTypeFieldDictionary.TryGetValue(npcDialogueData.VisitPurpose,out VisitTypeFieldSO visitPurpose))
        {
            ColorLog.LogWarning($"[NPCDialogueBox] : {npcDialogueData.VisitPurpose}은 없습니다!");
            return;
        }
        
        CreateScanBox(line).AddData(Instantiate(visitPurpose));
    }
}