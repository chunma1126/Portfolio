using UnityEngine;

public class Cigarette : Item
{
    private int animationEventIndex = 0;
    
    [SerializeField] private float openRotation;
    [SerializeField] private float closeRotation;
    [SerializeField] private Transform top;

    [Header("Effect info")] 
    [SerializeField] private Transform smokeTrm;
    [SerializeField] private ParticleSystem smokeParticles;
    [SerializeField] private Transform sparkTrm;
    [SerializeField] private ParticleSystem sparkParticles;
    
    [ContextMenu("ApplyHoldTransform")]
    public override void ApplyHoldTransform()
    {
        base.ApplyHoldTransform();
        Open();
    }

    public override void ReturnToOriginal()
    {
        base.ReturnToOriginal();
        Close();
    }

    private void Open()
    {
        top.localRotation = Quaternion.Euler(openRotation, 0f, 0f);
    }
    
    private void Close()
    {
        top.localRotation = Quaternion.Euler(closeRotation, 0f, 0f);
    }
    
    public override void AnimationEvent()
    {
        switch (animationEventIndex)
        {
            case 0 :
                Instantiate(smokeParticles,smokeTrm.position,Quaternion.identity,smokeTrm);
                break;
            case 1 :
                 Instantiate(sparkParticles,sparkTrm.position,sparkTrm.localRotation,sparkTrm);
                break;
            case 2 :
                Destroy(gameObject);
                break;
        }
        animationEventIndex++;
    }
        
}
