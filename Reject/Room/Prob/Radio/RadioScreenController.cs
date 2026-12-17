using System.Threading;
using UnityEngine;
using DG.Tweening;

public class RadioScreenController : ScreenMaterialController
{
    private bool isOn;
    private Tween powerTween;
    private CancellationTokenSource cts;

    [SerializeField] private float powerDuration = 0.5f;
    [SerializeField] private SFXPlayer staticSound;

    protected override void Awake()
    {
        base.Awake();
        base.SetProgress(0f);
    }
    
    public override void SetProgress(float target)
    {
        powerTween?.Kill();
        float current = GetProgress();
        powerTween = DOVirtual.Float(current, target, powerDuration, base.SetProgress).SetLink(gameObject);
    }

    public void On()
    {
        isOn = true;
        SetProgress(1f);
    }

    public void Off()
    {
        isOn = false;
        staticSound.Stop();
        SetProgress(0f);
    }

    public void ShowChannel(RadioAnimation image, float noiseValue = 0)
    {
        StopChannel();
        staticSound.Stop();
        cts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        image.Play(this,cts.Token);
        SetNoiseProgress(noiseValue);
    }

    public void StopChannel()
    {
        if (cts == null)
            return;

        cts.Cancel();
        cts.Dispose();
        cts = null;
    }

    public void ShowNoise()
    {
        StopChannel();
        SetNoiseProgress(1);

        if (isOn)
            staticSound.Play();
    }
}
