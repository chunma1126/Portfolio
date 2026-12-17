using UnityEngine;
using MessagePipe;
using VContainer;
using System;
using Utils;

public class MonitorController : MonoBehaviour
{
    private IDisposable subscriptions;

    private Scanner scanner;
    private RealGenderFieldSO lookGenderField;
    private MonitorWindowManager monitorWindowManager;
    
    [SerializeField] private DocumentItem faceScanBox;
    [SerializeField] private InputReader inputReader;
        
    [SerializeField] private SerializableDictionary<WindowLayer,RectTransform> windowParent;
        
    public MonitorWindowManager MonitorWindowManager => monitorWindowManager;
    public Scanner Scanner => scanner;
    
    [Inject]
    private void Configure(ISubscriber<WindowMonitorBase> monitorWindowSubscriber, ISubscriber<JudgmentType> judgmentSubscriber,ISubscriber<NPCData> npcDataSubscriber,ISubscriber<BooleanEventType,bool> scanSubscriber,IObjectResolver resolver,PlayerHandController playerHandController)
    {
        scanner = new Scanner(GetComponentInChildren<Checker>(),gameObject,playerHandController,inputReader);
        lookGenderField = RealGenderFieldSO.Create();
        monitorWindowManager = new MonitorWindowManager(monitorWindowSubscriber,judgmentSubscriber,windowParent,GetComponentInChildren<TaskList>(),resolver,inputReader);

        var bag = DisposableBag.CreateBuilder();
        npcDataSubscriber.Subscribe(HandleNpcData).AddTo(bag);
        scanSubscriber.Subscribe(BooleanEventType.Scan, HandleScan).AddTo(bag);
        subscriptions = bag.Build();
    }

    private void OnDestroy()
    {
        subscriptions?.Dispose();
        monitorWindowManager?.Dispose();
        Destroy(lookGenderField);
    }

    private void HandleScan(bool canInteract)
    {
        inputReader.SetScanLock(!canInteract);
    }

    private void HandleNpcData(NPCData npcData)
    {
        if (npcData == null)
        {
            faceScanBox.ClearData();
            return;
        }

        lookGenderField.Apply(npcData.lookGender);
        faceScanBox.SetData(npcData.faceSeed);
        faceScanBox.AddData(lookGenderField);
    }
}