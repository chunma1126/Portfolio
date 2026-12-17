using System.Collections.Generic;
using UnityEngine;
using VContainer;

public class PhaseManager : MonoBehaviour
{
    private Dictionary<GamePhaseState, GamePhase> gamePhaseStates;
    private GamePhase currentPhase;

    public GamePhaseState CurrentPhase => currentPhase.PhaseState;
    
    [Inject]
    private void Configure(IEnumerable<GamePhase> phases)
    {
        gamePhaseStates = new Dictionary<GamePhaseState, GamePhase>();
        foreach (var phase in phases)
            gamePhaseStates.Add(phase.PhaseState, phase);
    }
    
    private void Start()
    {
        currentPhase = gamePhaseStates[GamePhaseState.Title];
        currentPhase.Enter();
    }

    public void ChangePhase(GamePhaseState newPhaseState)
    {
        currentPhase.Exit();

        currentPhase = gamePhaseStates[newPhaseState];

        currentPhase.Enter();
    }

    public bool IsPhaseActive(GamePhaseState phaseState)
    {
        return currentPhase.PhaseState == phaseState;
    }
}