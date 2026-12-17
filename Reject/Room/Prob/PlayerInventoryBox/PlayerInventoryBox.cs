using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using VContainer;

public class PlayerInventoryBox : MonoBehaviour,IUseable
{
    private Light pointLight;
    private Sequence sequence;
    private ProbFocus probFocus;
    private PlayerInventoryBoxPanel panel;
    
    private List<PlayerInventoryBoxItem> activeItemList = new List<PlayerInventoryBoxItem>(20);

    [Inject] private PlayerInventory playerInventory;

    [SerializeField] private PlayerInventoryBoxItem inventoryBoxItem;
    [SerializeField] private Transform inventoryItemContentParent;
    
    [Header("Cover info")]
    [SerializeField] private Transform coverTrm;
    [SerializeField] private float coverTargetRotate;
    [SerializeField] private float coverRotateDuration;
    
    [Header("Light info")]
    [SerializeField] private float lightIntensity;
    [SerializeField] private float lightShowDuration;
    [SerializeField] private float lightHideDuration;

    public bool CanUse => !playerInventory.IsEmpty();

    private void Awake()
    {
        probFocus = GetComponent<ProbFocus>();
        pointLight = GetComponentInChildren<Light>();
        panel = GetComponentInChildren<PlayerInventoryBoxPanel>();
    }

    private void Start()
    {
        panel.SetPanel(null,string.Empty,0,string.Empty);
    }
    
    private void OnDestroy()
    {
        foreach (var item in activeItemList)
        {
            item.OnHoverEvent -= panel.SetPanel;
        }
    }
    
    private void CreateItem(ItemFieldSO item, int count)
    {
        var newItem = Instantiate(inventoryBoxItem,inventoryItemContentParent);
        newItem.Set(item, count);
        newItem.OnHoverEvent += panel.SetPanel;
        
        activeItemList.Add(newItem);
    }
    
    private void Refresh()
    {
        foreach (var item in activeItemList)
        {
            item.OnHoverEvent -= panel.SetPanel;
            Destroy(item.gameObject);
        }
        activeItemList.Clear();

        foreach (var (item, count) in playerInventory.GetAllItemList())
            CreateItem(item, count);
    }
        
    public void Use()
    {
        Refresh();

        sequence?.Kill();
        sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);
        sequence.Append(coverTrm.DOLocalRotate(new Vector3(coverTargetRotate, 0, 0), coverRotateDuration));
        sequence.Join(DOVirtual.Float(pointLight.intensity,lightIntensity, lightShowDuration, x =>
        {
            pointLight.intensity = x;
        }));

        probFocus.Enter();
    }
    
    public void Cancel()
    {
        sequence?.Kill();
        sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);
        sequence.Append(coverTrm.DOLocalRotate(Vector3.zero, coverRotateDuration));
        sequence.Join(DOVirtual.Float(pointLight.intensity,0, lightHideDuration, x =>
        {
            pointLight.intensity = x;  
        }));
                
        probFocus.Exit();
    }
}