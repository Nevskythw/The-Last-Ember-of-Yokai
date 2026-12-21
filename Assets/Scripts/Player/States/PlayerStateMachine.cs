public class PlayerStateMachine
{
    public PlayerState Current { get; private set; }

    public void Initialize(PlayerState startState)
    {
        Current = startState;
        Current.Enter();
    }

    public void ChangeState(PlayerState next)
    {
        if (next == Current) return;

        Current.Exit();
        Current = next;
        Current.Enter();
    }

    public void Tick() => Current?.Tick();
    public void FixedTick() => Current?.FixedTick();
}
