using UnityEngine;

public class Item : MonoBehaviour, IGrabAble,IUseable
{
    private Transform originalParent;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;
    
    [SerializeField] private Vector3 holdPosition;
    [SerializeField] private Vector3 holdRotation;
    [SerializeField] private Vector3 holdScale = Vector3.one;
    
    public virtual bool CanGrab => true;
    public virtual bool CanUse { get; protected set; } = true;
    public int animationType = 0;
    
    
    protected virtual void Awake()
    {
        SaveOriginal();
    }

    private void SaveOriginal()
    {
        originalParent = transform.parent;
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
        originalScale = transform.localScale;
    }

    public void Grab(Transform hand)
    {
        SaveOriginal();
        transform.SetParent(hand);
        ApplyHoldTransform();
    }

    public virtual void UnGrab()
    {
        ReturnToOriginal();
    }
    
    public virtual void ApplyHoldTransform()
    {
        transform.localPosition = holdPosition;
        transform.localRotation = Quaternion.Euler(holdRotation);
        transform.localScale = holdScale;
    }
    
    public virtual void ReturnToOriginal()
    {
        transform.SetParent(originalParent);
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
        transform.localScale = originalScale;
    }
    
    public virtual void Use()
    {
        //Debug.Log($"[Item] : {gameObject.name}을 사용 하였습니다");
    }

    public virtual void Cancel() { }
    
    public virtual void AnimationEvent() { }
}
