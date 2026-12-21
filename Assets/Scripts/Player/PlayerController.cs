using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerCollisionChecker))]
[RequireComponent(typeof(PlayerMotor))]
public class PlayerController : MonoBehaviour
{
    public PlayerInputReader InputReader { get; private set; }
    public PlayerCollisionChecker Collisions { get; private set; }
    public PlayerStateMachine StateMachine { get; private set; }

    public IdleState Idle { get; private set; }
    public RunState Run { get; private set; }
    public PlayerMotor Motor { get; private set; }

    [SerializeField] private PlayerMovementConfig config;
    public PlayerMovementConfig Config => config;

    private void Awake()
    {
        InputReader = GetComponent<PlayerInputReader>();
        Collisions = GetComponent<PlayerCollisionChecker>();
        Motor = GetComponent<PlayerMotor>();

        StateMachine = new PlayerStateMachine();
        Idle = new IdleState(this);
        Run = new RunState(this);
    }

    private void Start()
    {
        StateMachine.Initialize(Idle);
    }

    private void Update() => StateMachine.Tick();
    private void FixedUpdate() => StateMachine.FixedTick();
}
