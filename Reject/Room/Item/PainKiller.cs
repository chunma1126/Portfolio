using ChromaticAberration = UnityEngine.Rendering.Universal.ChromaticAberration;
using Random = UnityEngine.Random;
using Cysharp.Threading.Tasks;
using UnityEngine.Rendering;
using DG.Tweening;
using UnityEngine;
using VContainer;

public class PainKiller : Item
{
    private int animationEventIndex = 0;
    
    private ChromaticAberration chromaticAberration;
    
    [Inject] private PhaseManager phaseManager;
    [Inject] private PhoneCallWaiter phoneCallWaiter;
    [Inject] private ScreenWindowManager screenWindowManager;
    
    [SerializeField] private Transform pillTrm;
    [SerializeField] private int pillCount;
    [SerializeField] private GameObject[] pills;
    [SerializeField] private SFXPlayer takeSound;

    [Header("DrugEffect info")]
    [SerializeField] private VolumeProfile profile;
    [SerializeField] [Range(0,3)] private float startDuration;
    [SerializeField] [Range(0,3)] private float delay;
    [SerializeField] [Range(0,3)] private float endDuration;

    public override bool CanGrab => !phoneCallWaiter.IsWaiting && phaseManager.IsPhaseActive(GamePhaseState.PostInspection);
    
    protected override void Awake()
    {
        base.Awake();
        profile.TryGet(out chromaticAberration);
        Debug.Assert(chromaticAberration != null,"[PainKiller] : chromaticAberration is null");
    }
    
    private void OnDestroy()
    {
        chromaticAberration.intensity.value = 0;
    }
        
    private async UniTaskVoid ShowWindowBlack()
    {
        var windowBlack = screenWindowManager.Open<WindowBlack>(WindowType.Black);
        await UniTask.WaitForSeconds(windowBlack.ShowDuration);
        phaseManager.ChangePhase(GamePhaseState.Briefing);
    }
    
    private void GeneratePill()
    {
        for (int i = 0; i < pillCount; i++)
        {
            Vector3 spawnPosition = pillTrm.position;
            spawnPosition.x += Random.Range(-0.01f, 0.01f);
            spawnPosition.y += Random.Range(-0.01f, 0.01f);
            spawnPosition.z += Random.Range(-0.01f, 0.01f);
            Instantiate(pills[Random.Range(0, pills.Length)],spawnPosition, Quaternion.identity,pillTrm);
        }    
    }
    
    private void PlayDrugEffect()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(DOVirtual.Float(0,1,startDuration, x => chromaticAberration.intensity.value = x));
        sequence.AppendInterval(delay);
        sequence.Append(DOVirtual.Float(1,0,endDuration,x => chromaticAberration.intensity.value = x));
        sequence.SetLink(gameObject);
    }
    
    public override void AnimationEvent()
    {
        animationEventIndex++;
        switch (animationEventIndex)
        {
            case 1 :
                GeneratePill();
                takeSound.Play();
                break;
            case 2 :
                PlayDrugEffect();
                break;
            default :
                CanUse = false;
                animationEventIndex = 0;
                ShowWindowBlack().Forget();
                break;
        }
    }
    
    public override void UnGrab()
    {
        base.UnGrab();
        CanUse = true;
    }
}