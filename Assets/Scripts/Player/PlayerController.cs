using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerCollisionChecker))]
public class PlayerController : MonoBehaviour
{
    public PlayerInputReader InputReader { get; private set; }
    public PlayerCollisionChecker Collisions { get; private set; }
    public PlayerStateMachine StateMachine { get; private set; }

    public IdleState Idle { get; private set; }

    private void Awake()
    {
        InputReader = GetComponent<PlayerInputReader>();
        Collisions = GetComponent<PlayerCollisionChecker>();

        StateMachine = new PlayerStateMachine();
        Idle = new IdleState(this);
    }

    private void Start()
    {
        StateMachine.Initialize(Idle);
    }

    private void Update() => StateMachine.Tick();
    private void FixedUpdate() => StateMachine.FixedTick();
}
