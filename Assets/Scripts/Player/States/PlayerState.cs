public abstract class PlayerState
{
    protected readonly PlayerController player;

    protected PlayerState(PlayerController player)
    {
        this.player = player;
    }

    public virtual void Enter() { }
    public virtual void Tick() { }          // every frame: read input, decide transitions
    public virtual void FixedTick() { }     // every physics step
    public virtual void Exit() { }
}
