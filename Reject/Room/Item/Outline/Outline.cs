using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine;
using VContainer;

public class Outline : MonoBehaviour
{
    protected static readonly int COLOR_HASH = Shader.PropertyToID("_OutlineColor");
    protected static readonly int THICKNESS_HASH = Shader.PropertyToID("_Thickness");
    private bool isAvailable;
    private bool isHidden;
    private ItemText itemText;
    
    private IUseable useable;
    private IGrabAble grabAble;

    [Inject] private PhaseManager phaseManager;

    protected List<Material> outlineMatList = new List<Material>();

    [SerializeField] private Renderer[] meshRendererList;
    [SerializeField] [ColorUsage(true, true)] protected Color outlineColor;
    [SerializeField] protected float outlineThickness = 0.001f;
    [SerializeField] private ControlGuide controlGuide;
        
    public LocalizedString displayName;

    [Inject]
    private void Configure(IObjectResolver resolver)
    {
        resolver.Inject(controlGuide);   
    }
    
    protected virtual void Awake()
    {
        itemText = GetComponentInChildren<ItemText>();
        useable = GetComponent<IUseable>();
        grabAble = GetComponent<IGrabAble>();
        
        InitOutlineMaterial();
        SetThickness(0f);
        SetOutline(false);
    }

    private void Start()
    {
        if (displayName == null || displayName.IsEmpty)
            return;
        displayName.StringChanged += HandleStringChanged;
    }

    private void Update()
    {
        bool canInteract = useable != null && useable.CanUse || grabAble != null && grabAble.CanGrab;
        bool isTitle = phaseManager.IsPhaseActive(GamePhaseState.Title);
        bool isNowAvailable = !isHidden && !isTitle && canInteract;
        if (isNowAvailable == isAvailable)
            return;

        isAvailable = isNowAvailable;
        SetThickness(isAvailable ? outlineThickness : 0f);
    }

    private void OnDestroy()
    {
        if (displayName != null && !displayName.IsEmpty)
            displayName.StringChanged -= HandleStringChanged;

        if (itemText.gameObject.activeSelf)
        {
            SetOutline(false);
            Destroy(itemText.gameObject);
        }
    }

    private void HandleStringChanged(string value)
    {
        itemText.SetText(value);
    }

    private void InitOutlineMaterial()
    {
        const string OUTLINE_NAME = "Outline";

        foreach (var meshRenderer in meshRendererList)
        {
            foreach (Material mat in meshRenderer.materials)
            {
                if (mat.name.Contains(OUTLINE_NAME))
                {
                    mat.SetColor(COLOR_HASH, outlineColor);
                    outlineMatList.Add(mat);
                }
            }
        }
    }

    private void SetThickness(float thickness)
    {
        foreach (var mat in outlineMatList)
            mat.SetFloat(THICKNESS_HASH, thickness);
    }

    public void SetHidden(bool value)
    {
        isHidden = value;
    }

    public void SetOutline(bool value)
    {
        //useable, grabable 둘중 하나만 가지고 있는것도 있어서 null check 필요함.
        bool canInteract = value && (useable != null && useable.CanUse || grabAble != null && grabAble.CanGrab);
        itemText.SetActive(canInteract);

        if (canInteract)
            controlGuide.Apply();
        else
            controlGuide.UnApply();
    }
}