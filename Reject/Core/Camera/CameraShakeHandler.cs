using Unity.Cinemachine;
using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class CameraShakeHandler : MonoBehaviour
{
    private CinemachineImpulseSource impulseSource;
    private IDisposable cameraShakeSubscription;
    
    /*[Inject]
    private void Configure(ISubscriber<CameraShakeData> subscriber)
    {
        cameraShakeSubscription = subscriber.Subscribe(HandleShake);
    }*/
    
    private void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    private void OnDestroy()
    {
        //cameraShakeSubscription.Dispose();
    }

    private void HandleShake(CameraShakeData data)
    {
        impulseSource.DefaultVelocity = data.direction * data.force;
        impulseSource.ImpulseDefinition.ImpulseDuration = data.duration;
        impulseSource.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Custom;
        impulseSource.ImpulseDefinition.CustomImpulseShape = data.impulseShape;
        impulseSource.GenerateImpulse();
    }
}
