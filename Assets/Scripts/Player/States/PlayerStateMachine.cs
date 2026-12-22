using System;

public class PlayerStateMachine
{
    public PlayerState Current { get; private set; }

    // (previous state, new state)
    public event Action<PlayerState, PlayerState> StateChanged;

    public void Initialize(PlayerState startState)
    {
        Current = startState;
        Current.Enter();
        StateChanged?.Invoke(null, startState);
    }

    public void ChangeState(PlayerState next, bool allowReenter = false)
    {
        if (next == Current && !allowReenter)
            return;

        PlayerState previous = Current;
        Current.Exit();
        Current = next;
        Current.Enter();
        StateChanged?.Invoke(previous, next);
    }

    public void Tick() => Current?.Tick();
    public void FixedTick() => Current?.FixedTick();
}
