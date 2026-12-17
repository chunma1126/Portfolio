using UnityEngine.EventSystems;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using System;

public class FaxMachine : MonoBehaviour,IUseable,IAutoCanceler
{
    #region LightInfo
    private enum LightType
    {
        Blue,
        Green,
        Red
    }
    
    [Serializable]
    private struct LightInfo
    {
        private const string EMISSION = "_EMISSION";
        private Material material;
        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private LightType type;

        public LightType Type => type;
        
        public void Init()
        {
            material = meshRenderer.material;
            
            Off();
        }

        public void On()
        {
            material.EnableKeyword(EMISSION);
        }
        
        public void Off()
        {
            material.DisableKeyword(EMISSION);
        }
    }
    #endregion
        
    //private bool canPrintPrice;
    private bool isFocused;
    private bool hasPrintedExpense;
    
    private Quaternion paperLocalRotation;
    private Vector3 paperLocalPosition;
    
    private ExpensePaper expensePaper;
    private BoxCollider paperBoxCollider;
    private UseableProbFocus useableProbFocus;
    
    private FaxMachineAnimator faxMachineAnimator;
        
    [Inject] private Day day;
    [Inject] private MoneyData moneyData;
    [Inject] private PhaseManager phaseManager;
    [Inject] private BriefingPhase briefingPhase;
    [Inject] private PlayerInventory playerInventory;
    [Inject] private PostInspectionPhase postInspectionPhase;
    [Inject] private PlayerAutoAnimator playerAutoAnimator;
    [Inject] private PhoneCallWaiter phoneCallWaiter;

    [SerializeField] private InputReader inputReader;
    [Space]
    [SerializeField] private Transform pricePaper;
    [SerializeField] private Transform expensePaperTrm;
    [SerializeField] private LightInfo[] lightInfoList;
    
    [Header("Sound")]
    [SerializeField] private SoundPlayer printSoundPlayer;
    [SerializeField] private SoundPlayer printCompleteSoundPlayer;
    [SerializeField] private SoundPlayer paperTrayTransferPlayer;
        
    public bool CanUse
    {
        get
        {
            /*if (phaseManager.IsPhaseActive(GamePhaseState.Briefing))
                return canPrintPrice;*/
            
            return !phoneCallWaiter.IsWaiting && phaseManager.IsPhaseActive(GamePhaseState.PostInspection);
        }
    }
    
    private void Awake()
    {
        pricePaper.GetLocalPositionAndRotation(out paperLocalPosition, out paperLocalRotation);
        paperBoxCollider = pricePaper.GetComponent<BoxCollider>();

        faxMachineAnimator = GetComponent<FaxMachineAnimator>();
        expensePaper = GetComponent<ExpensePaper>();
        useableProbFocus = GetComponent<UseableProbFocus>();
        
        briefingPhase.SetFaxMachine(this);
        postInspectionPhase.SetFaxMachine(this);
        
        for (int i = 0; i < lightInfoList.Length; i++)
            lightInfoList[i].Init();

        inputReader.OnUseEvent += HandleUse;
    }
    
    [Inject]
    private void Configure()
    {
        day.OnEnterDay += Init;
    }

    private void Start()
    {
        hasPrintedExpense = false;
    }

    private void OnDestroy()
    {
        day.OnEnterDay -= Init;
        inputReader.OnUseEvent -= HandleUse;
    }

    private void HandleUse()
    {
        if (!isFocused || EventSystem.current.IsPointerOverGameObject())
            return;

        faxMachineAnimator.ClickNext();
    }
    
    private void OnLight(LightType type)
    {
        //ColorLog.Log($"{type}을 키라고 호출 받았다는!",Color.cornflowerBlue);
        for (int i = 0; i < lightInfoList.Length; i++)
        {
            if (lightInfoList[i].Type == type)
                lightInfoList[i].On();
            else
                lightInfoList[i].Off();
        }
        
        printCompleteSoundPlayer.Play();
    }
        
    private void PrintPrice()
    {
        OnLight(LightType.Green);
        //canPrintPrice = false;
        inputReader.SetScreenLock(true);
        inputReader.SetInput(false);

        faxMachineAnimator.PlayPricePrint();
    }
        
    private void PrintExpense()
    {
        EnterFocus();
        if (!hasPrintedExpense)
        {
            hasPrintedExpense = true;
            OnLight(LightType.Green);
            
            bool hasConfiscate = playerInventory.GetExpenseItemList().Count > 0;
            expensePaper.Init();
            if (!hasConfiscate)
                expensePaper.CreateDept();
                
            paperBoxCollider.enabled = false;
            faxMachineAnimator.PlayExpensePrint(hasConfiscate);
        }
    }
    
    private void EnterFocus()
    {
        isFocused = true;
        useableProbFocus.Enter();
    }

    private void ExitFocus()
    {
        if (!isFocused)
            return;
        
        isFocused = false;
        useableProbFocus.Exit();
    }

    private async UniTaskVoid PlayPainKillerAfterPhoneAsync()
    {
        await phoneCallWaiter.WaitAsync(destroyCancellationToken);
        playerAutoAnimator.PlayPainKillerAnimation();
    }
            
    public void Init()
    {
        //TODO : DataManager에서 테이블에서 정보 받아오는거 추가.
        hasPrintedExpense = false;
        paperBoxCollider.enabled = false;
        //canPrintPrice = true;
        faxMachineAnimator.Init();
                
        pricePaper.SetLocalPositionAndRotation(paperLocalPosition, paperLocalRotation);
    }
        
    public void EndPrintPrice()
    {
        inputReader.SetScreenLock(false);
        inputReader.SetInput(true);
        paperBoxCollider.enabled = true;
        
        OnLight(LightType.Red);
    }
    
    public void EndExpenseAnimation()
    {
        Cancel();
        OnLight(LightType.Red);
        faxMachineAnimator.DisableAnimator();
        PlayPainKillerAfterPhoneAsync().Forget();
    }
    
    public bool IsTrigger()
    {
        return !isFocused;
    }
    
    public void Use()
    {
        /*if (phaseManager.IsPhaseActive(GamePhaseState.Briefing))
            PrintPrice();*/
        if (phaseManager.IsPhaseActive(GamePhaseState.PostInspection))
            PrintExpense();
    }

    public void Cancel()
    {
        ExitFocus();
    }
        
    public void OnBlueLight()
    {
        OnLight(LightType.Blue);
    }
    
    public void OnRedLight()
    {
        OnLight(LightType.Red);
    }
    
    public void PlayPrintSound()
    {
        printSoundPlayer.Play();
    }
        
    public void PlayPaperTrayTransfer()
    {
        paperTrayTransferPlayer.Play();
    }
}