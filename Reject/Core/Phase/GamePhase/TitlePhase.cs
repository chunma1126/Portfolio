using System.Collections.Generic;
using UnityEngine;
using VContainer;
using System;

public class TitlePhase : GamePhase
{
    private HashSet<Collider> allColliderList;
    
    [Inject] private Day day;
    [Inject] private ScreenWindowManager screenWindowManager;
    [Inject] private MouseModeController mouseModeController;
        
    public override GamePhaseState PhaseState => GamePhaseState.Title;
    public event Action<bool> OnStateChanged; 
    
    public override void Enter()
    {
        mouseModeController.Request(this);
        screenWindowManager.Open(WindowType.Title);
        day.GoToNextDay();
        
        allColliderList = new HashSet<Collider>(5);
        foreach (var item in GameObject.FindObjectsByType<Collider>(FindObjectsSortMode.None))
        {
            if (item.enabled)
            {
                item.enabled = false;
                allColliderList.Add(item);
            }
        }
        
        OnStateChanged?.Invoke(true);
    }
    
    public override void Exit()
    {
        mouseModeController.Release(this);
        
        foreach (var item in allColliderList)
            item.enabled = true;
        allColliderList.Clear();
        
        OnStateChanged?.Invoke(false);
    }
}