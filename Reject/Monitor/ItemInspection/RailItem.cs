using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;

public class RailItem : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerMoveHandler,IBeginDragHandler,IDragHandler,IEndDragHandler,IRectTransform
{
    private const float SIZE_DELTA_DURATION = 0.5f;
    
    private readonly Vector3 ROTATION = new Vector3(0, -360f, 0);
    private readonly Vector3 DRAG_SCALE = new Vector3( 1.68f,  1.68f,  1.68f);
    
    private Image mainImage;
    private Tween rotateTween;
    private ItemFieldSO itemData;
    private Transform originParent;
    private Transform propSlot;
    private ItemPropChannel itemPropChannel;
    private WindowItemInspection window;
    private RectTransform rectTransform;

    private int originSiblingIndex;
    private bool isOverDropBox;

    [SerializeField] private GameObject frame;
    [SerializeField] private RawImage realImage;
    [SerializeField] private float timePerCircle = 4;
    
    public RectTransform RectTransform => rectTransform ??= transform as RectTransform;
        
    private void Awake()
    {
        mainImage = GetComponent<Image>();
        window = GetComponentInParent<WindowItemInspection>();
        originParent = transform.parent;
        originSiblingIndex = transform.GetSiblingIndex();
    }

    private void Start()
    {
        HideInfo();
    }

    private void OnDestroy()
    {
        rotateTween?.Kill();
        itemPropChannel.Release(propSlot);
    }

    private void ShowInfo()
    {
        frame.SetActive(true);
        window.ShowPanel(itemData);
    }
    
    private void HideInfo()
    {
        frame.SetActive(false);
        window.HidePanel();
    }
    
    public void Init(ItemFieldSO itemFieldSo, ItemPropChannel channel)
    {
        itemData = itemFieldSo;
        itemPropChannel = channel;
        propSlot = itemPropChannel.Spawn(itemFieldSo.prop, out Rect uvRect);
        realImage.texture = itemPropChannel.OutputTexture;
        realImage.uvRect = uvRect;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        rotateTween = propSlot.DOLocalRotate(ROTATION, timePerCircle, RotateMode.FastBeyond360).SetRelative().SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart).SetLink(gameObject);
        ShowInfo();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rotateTween?.Kill();
        propSlot.localRotation = Quaternion.identity;

        HideInfo();
    }
    
    public void OnPointerMove(PointerEventData eventData)
    {
        window.MovePanel(eventData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        transform.SetParent(window.transform);
        transform.SetAsLastSibling();
        transform.localScale = DRAG_SCALE;

        HideInfo();
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransform.anchoredPosition += eventData.delta;

        isOverDropBox = !itemData.isStoryItem && RectTransformUtility.RectangleContainsScreenPoint(window.DropBox, eventData.position,eventData.pressEventCamera);
        if (isOverDropBox)
            window.ShowDropBox();
        else
            window.HideDropBox();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isOverDropBox)
        {
            transform.SetParent(window.DropBox.transform);
            mainImage.raycastTarget = false;
            rectTransform.DOSizeDelta(Vector2.zero, SIZE_DELTA_DURATION).OnComplete(()=>
            {
                Destroy(gameObject);
            }).SetLink(gameObject);
            
            window.HideDropBox();
            window.PlayStowSound();
            window.CheckCanImpound(itemData);
            window.RemoveInNPCInventory(itemData);
        }
        else
        {
            transform.SetParent(originParent);
            transform.SetSiblingIndex(originSiblingIndex);
            transform.localScale = Vector3.one;
        }
    }
}