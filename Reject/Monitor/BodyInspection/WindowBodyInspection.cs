using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine;
using VContainer;
using System;

public class WindowBodyInspection : WindowMonitorBase
{
    private readonly Dictionary<NPCItemPosition, BodyInspectionPoint> POINT_DICTIONARY = new();
    
    private NPCData currentNPCData;
    private RealGenderFieldSO bodyGenderField;
    private BodyInspectionWindowAnimator animator;
    private bool hasBodyItem;

    [Inject] private ItemInspectionList itemInspectionList;
    
    [SerializeField] private RectTransform[] scanners;
    [SerializeField] private BodyInspectionItemBox itemBox;
    [SerializeField] private float autoExitDelay = 3f;
    [SerializeField] private SFXPlayer sweepSound;
    [SerializeField] private SFXPlayer bootOnSound;

    [Header("Gender")]
    [SerializeField] private Image[] silhouetteImage;
    [SerializeField] private Image[] backSilhouetteImage;
    [SerializeField] private Sprite maleSprite;
    [SerializeField] private Sprite femaleSprite;
    [SerializeField] private Sprite maleBackSprite;
    [SerializeField] private Sprite femaleBackSprite;
    [SerializeField] private ScanBox[] genderScanBoxes;
                
    public NPCData CurrentNPCData => currentNPCData;
    public event Action OnClose;
        
    protected override void Awake()
    {
        base.Awake();
        bodyGenderField = RealGenderFieldSO.Create();
        foreach (var point in GetComponentsInChildren<BodyInspectionPoint>(true))
        {
            point.SetScanner(Array.Find(scanners, scanner => scanner.parent == point.transform.parent));
            POINT_DICTIONARY.Add(point.Position, point);
            point.OnOtherPointHideEvent += () =>
            {
                foreach (var item in POINT_DICTIONARY)
                {
                    if (item.Value.IsShow)
                    {
                        item.Value.Hide();
                        break;
                    }
                }
            };
        }
        
        animator = GetComponent<BodyInspectionWindowAnimator>();
    }

    protected override void OnDestroy()
    {
        Destroy(bodyGenderField);
        
        var profile = GetComponentInChildren<BodyInspectionProfile>();
        GetComponentInChildren<BodyInspectionSlotList>().OnNotificatedItemCount -= profile.SetItemCount;
        
        base.OnDestroy();
    }
        
    private void InitGender(NPCData npcData)
    {
        bool isFemale = npcData.realGender.Value == Gender.Female;
        foreach (var item in silhouetteImage)
            item.sprite = isFemale ? femaleSprite : maleSprite;
        foreach (var item in backSilhouetteImage)
            item.sprite = isFemale ? femaleBackSprite : maleBackSprite;

        bodyGenderField.Apply(npcData.realGender);
        foreach (var scanBox in genderScanBoxes)
        {
            scanBox.Clear();
            scanBox.AddData(bodyGenderField);
        }
    }
    
    private void InitItems(NPCData npcData)
    {
        itemBox.Clear();
        hasBodyItem = false;

        foreach (var point in POINT_DICTIONARY.Values)
        {
            point.SetData(default);
            point.gameObject.SetActive(false);
        }

        foreach (var slot in npcData.npcItemInventory.GetBodyInspectionItems())
        {
            if (slot.item == null)
                continue;

            POINT_DICTIONARY[slot.position].SetData(slot);
            POINT_DICTIONARY[slot.position].gameObject.SetActive(true);
            hasBodyItem = true;
        }

        foreach (var item in npcData.npcItemInventory.GetItemInspectionItems())
        {
            if (item == null || item.isStoryItem)
                continue;
            
            itemInspectionList.Enqueue(item);
        }
    }
    
    private async UniTaskVoid AutoExit()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(autoExitDelay), cancellationToken: this.GetCancellationTokenOnDestroy());
        Exit();
    }

    public void Init(NPCData npcData)
    {
        currentNPCData = npcData;
        if (TryGetComponent<DragHandler>(out var handler))
            handler.enabled = false;
        
        var profile = GetComponentInChildren<BodyInspectionProfile>();
        profile.Init(currentNPCData);
        GetComponentInChildren<BodyInspectionSlotList>().OnNotificatedItemCount += profile.SetItemCount;
                        
        InitGender(npcData);
        InitItems(npcData);

        bootOnSound.Play();
        animator.PlayOpenAnimation().Forget();
    }
    
    public void PlayScan()
    {
        animator.PlayRealScanAnimation((active) =>
        {
            if (active)
                sweepSound.Play();

            foreach (var item in POINT_DICTIONARY)
            {
                item.Value.SetScannerMove(active);
            }

            if (!active && !hasBodyItem)
                AutoExit().Forget();
        }).Forget();
    }

    public void RefreshPointStates()
    {
        foreach (var point in POINT_DICTIONARY.Values)
            point.RefreshTooltipState();
    }

    public void Exit()
    {
        OnClose?.Invoke();
        OnClose = null;
    }
}