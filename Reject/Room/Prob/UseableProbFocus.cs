using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

public class UseableProbFocus : ProbFocus
{
    private ScreenWindowManager screenWindowManager;
    private ProbGuide probGuide;
        
    protected Collider focusCollider;
        
    [SerializeField] private string guideType;
    [SerializeField] private ControlGuide controlGuide;
    
    [Inject]
    private void Configure(ScreenWindowManager manager,IObjectResolver resolver)
    {
        screenWindowManager = manager;
        resolver.Inject(controlGuide);
    }
    
    protected override void Awake()
    {
        base.Awake();
        focusCollider = GetComponent<Collider>();
    }
    
    private async UniTaskVoid Start()
    {
        var data = await DataManager.GetGuide(guideType);
        probGuide = new ProbGuide(screenWindowManager,data,inputReader);
    }

    public override void Enter()
    {
        base.Enter();
        focusCollider.enabled = false;
        controlGuide.Apply();
    }
    
    public override void Exit(bool isGoToOrigin = false)
    {
        base.Exit(isGoToOrigin);
        
        focusCollider.enabled = true;
        controlGuide.UnApply();
        probGuide?.Exit();
    }
}