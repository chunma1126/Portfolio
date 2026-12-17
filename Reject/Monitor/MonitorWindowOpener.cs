using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using System;

public class MonitorWindowOpener : MonoBehaviour
{
    [Serializable]
    private struct DocumentWindowLevelInfo
    {
        [SerializeField] private WindowDocument level1Window;
        [SerializeField] private WindowDocument level2Window;
        [SerializeField] private WindowDocument level3Window;
        
        public WindowDocument GetWindow(DocumentLevel level) => level switch
        {
            DocumentLevel.Level1 => level1Window,
            DocumentLevel.Level2 => level2Window,
            DocumentLevel.Level3 => level3Window,
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "레벨은 1~3만 가능합니다.")
        };
    }

    private readonly SearchValueFields DEPARTURE_PERMIT_FIELDS = new SearchValueFields();
    private readonly SearchValueFields RETURN_GUARANTEE_FIELDS = new SearchValueFields();
    private readonly SearchValueFields EXPORT_PERMIT_FIELDS = new SearchValueFields();

    [Inject] private EventScheduler eventScheduler;
    [Inject] private MonitorWindowManager monitorWindowManager;
    [Inject] private DocumentLevelController documentLevelController;
        
    [SerializeField] private DocumentWindowLevelInfo idCardWindow;
    [SerializeField] private DocumentWindowLevelInfo boatTicketWindow;
    [SerializeField] private DocumentWindowLevelInfo dispatchOrderWindow;
    [SerializeField] private DocumentWindowLevelInfo entryPermitWindow;
    [SerializeField] private DocumentWindowLevelInfo weaponPermitWindow;
    [SerializeField] private WindowDocument departurePermitWindow;
    [SerializeField] private WindowDocument returnGuaranteeWindow;
    [SerializeField] private WindowDocument exportPermitWindow;
    [Space]
    [SerializeField] private WindowBodyInspection bodyInspectionWindow;
    [SerializeField] private WindowItemInspection itemInspectionWindow;
    [SerializeField] private InspectionEffect inspectionEffect;

    private void OnDestroy()
    {
        DEPARTURE_PERMIT_FIELDS.Clear();
        RETURN_GUARANTEE_FIELDS.Clear();
        EXPORT_PERMIT_FIELDS.Clear();
    }

    private PermitPaperData CreatePermitPaper(NPCData npcData, DocumentType documentType, SearchValueFields valueFields)
    {
        return new PermitPaperData(npcData.npcPermitPaper.GetFields(documentType, npcData, valueFields));
    }

    private IGetFieldDataList GetDocumentData(NPCData currentNpcData,DocumentType documentType) => documentType switch
    {
        DocumentType.IDCard => currentNpcData.npcDocumentInventory.idCard,
        DocumentType.BoatTicket => currentNpcData.npcDocumentInventory.boatTicket,
        DocumentType.DispatchOrder => currentNpcData.npcDocumentInventory.dispatchOrder,
        DocumentType.EntryPermit => currentNpcData.npcDocumentInventory.entryPermit,
        DocumentType.WeaponPermit => currentNpcData.npcDocumentInventory.weaponPermit,
        DocumentType.DeparturePermit => CreatePermitPaper(currentNpcData, documentType, DEPARTURE_PERMIT_FIELDS),
        DocumentType.ReturnGuarantee => CreatePermitPaper(currentNpcData, documentType, RETURN_GUARANTEE_FIELDS),
        DocumentType.ExportPermit => CreatePermitPaper(currentNpcData, documentType, EXPORT_PERMIT_FIELDS),
        _ => throw new ArgumentOutOfRangeException(nameof(documentType), documentType, null)
    };
        
    private WindowDocument GetDocumentWindow(DocumentType documentType,DocumentLevel level) => documentType switch
    {
        DocumentType.IDCard => idCardWindow.GetWindow(level),
        DocumentType.BoatTicket => boatTicketWindow.GetWindow(level),
        DocumentType.DispatchOrder => dispatchOrderWindow.GetWindow(level),
        DocumentType.EntryPermit => entryPermitWindow.GetWindow(level),
        DocumentType.WeaponPermit => weaponPermitWindow.GetWindow(level),
        DocumentType.DeparturePermit => departurePermitWindow,
        DocumentType.ReturnGuarantee => returnGuaranteeWindow,
        DocumentType.ExportPermit => exportPermitWindow,
        _ => throw new ArgumentOutOfRangeException(nameof(documentType), documentType, null)
    };
        
    private async UniTaskVoid PlayInspectionEffectAsync(TutorialObject tutorialObject)
    {
        await inspectionEffect.Play();
        if (tutorialObject != null)
            tutorialObject.Play();
    }

    public void OpenBodyInspection(NPCData npcData)
    {
       var window = monitorWindowManager.Open(bodyInspectionWindow, null, w => w.Init(npcData),WindowLayer.Top);
       PlayInspectionEffectAsync(window.GetComponent<TutorialObject>()).Forget();

       window.OnClose += () =>
       {
           OpenItemInspection(npcData);
           monitorWindowManager.Close(window);
       };
    }

    public void OpenItemInspection(NPCData npcData)
    {
        monitorWindowManager.Open(itemInspectionWindow, null,(w)=> w.Init(npcData),WindowLayer.Top);
        PlayInspectionEffectAsync(null).Forget();
    }
    
    public void OpenDocument(NPCData npcData,DocumentType documentType)
    {
        DocumentLevel level = documentLevelController.GetDocumentLevel(documentType);
        WindowDocument window = GetDocumentWindow(documentType, level);
        
        monitorWindowManager.Open(window, null, 
            w => w.Init(GetDocumentData(npcData,documentType),level));
        eventScheduler.HandleDocumentSubmitted(documentType);
    }
}