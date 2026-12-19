public class AkariStateMachine
{
    public AkariState CurrentState { get; private set; }

    public void Initialize(AkariState startingState)
    {
        CurrentState = startingState;
        CurrentState?.Enter();
    }

    public void ChangeState(AkariState newState)
    {
        if (newState == null || newState == CurrentState)
            return;

        CurrentState?.Exit();

        CurrentState = newState;
        CurrentState.Enter();
    }

    public void Update()
    {
        CurrentState?.Update();
    }

    public void FixedUpdate()
    {
        CurrentState?.FixedUpdate();
    }
}
