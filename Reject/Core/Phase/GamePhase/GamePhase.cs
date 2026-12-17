public abstract class GamePhase
{
    public abstract GamePhaseState PhaseState { get; }
    public abstract void Enter();
    public abstract void Exit();
}
