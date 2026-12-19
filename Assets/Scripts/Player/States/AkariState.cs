public abstract class AkariState
{
    protected AkariController akari;
    protected AkariStateMachine stateMachine;

    protected AkariState(AkariController akari, AkariStateMachine stateMachine)
    {
        this.akari = akari;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter() { }

    public virtual void Update() { }

    public virtual void FixedUpdate() { }

    public virtual void Exit() { }
}
