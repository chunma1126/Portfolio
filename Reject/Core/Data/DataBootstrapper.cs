using UnityEngine;
using Data;

[DefaultExecutionOrder(-10000)] // VContainer LifetimeScope(-5000)보다 먼저 Init 보장
public class DataBootstrapper : MonoBehaviour
{
    [SerializeField] private DataboxFacade databox;
    
    private void Awake()
    {
        DataManager.Init(databox);
    }
}