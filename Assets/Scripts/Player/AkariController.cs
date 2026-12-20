using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariController : MonoBehaviour
{
    [Header("Core Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private AkariMovement movement;
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariGroundCheck groundCheck;
    [SerializeField] private AkariWallCheck wallCheck;
    [SerializeField] private AkariSpiritStep spiritStep;
    [SerializeField] private AkariCombatController combatController;
    [SerializeField] private AkariJumpController jumpController;

    [Header("Visual Components")]
    [SerializeField] private Transform visuals;
    [SerializeField] private Animator animator;

    public Rigidbody2D Rigidbody => rb;
    public AkariMovement Movement => movement;
    public AkariInputReader InputReader => inputReader;
    public AkariGroundCheck GroundCheck => groundCheck;
    public AkariWallCheck WallCheck => wallCheck;
    public AkariSpiritStep SpiritStep => spiritStep;
    public Transform Visuals => visuals;
    public Animator Animator => animator;
    public AkariCombatController CombatController => combatController;
    public AkariJumpController JumpController => jumpController;

    private AkariStateResolver stateResolver;

    public AkariStateMachine StateMachine { get; private set; }

    public AkariIdleState IdleState { get; private set; }
    public AkariRunState RunState { get; private set; }
    public AkariJumpState JumpState { get; private set; }
    public AkariFallState FallState { get; private set; }

    public AkariWallSlideState WallSlideState { get; private set; }
    public AkariWallClingState WallClingState { get; private set; }
    public AkariWallJumpState WallJumpState { get; private set; }
    public AkariVerticalWallJumpState VerticalWallJumpState { get; private set; }

    public AkariSpiritStepState SpiritStepState { get; private set; }
    public AkariCrescentDanceState CrescentDanceState { get; private set; }
    public AkariFallingMoonState FallingMoonState { get; private set; }
    public AkariMoonfallState MoonfallState { get; private set; }
    public AkariPassingReaperState PassingReaperState { get; private set; }

    public AkariFacingController FacingController { get; private set; }
    public AkariAnimationController AnimationController { get; private set; }

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (movement == null)
            movement = GetComponent<AkariMovement>();

        if (inputReader == null)
            inputReader = GetComponent<AkariInputReader>();

        if (groundCheck == null)
            groundCheck = GetComponent<AkariGroundCheck>();

        if (wallCheck == null)
            wallCheck = GetComponent<AkariWallCheck>();

        if (spiritStep == null)
            spiritStep = GetComponent<AkariSpiritStep>();

        if (animator == null && visuals != null)
            animator = visuals.GetComponent<Animator>();

        if (combatController == null)
            combatController = GetComponent<AkariCombatController>();

        if (jumpController == null)
            jumpController = GetComponent<AkariJumpController>();

        if (FacingController == null)
            FacingController = GetComponent<AkariFacingController>();

        if (AnimationController == null)
            AnimationController = GetComponent<AkariAnimationController>();

        StateMachine = new AkariStateMachine();
        stateResolver = new AkariStateResolver();

        IdleState = new AkariIdleState(this, StateMachine);
        RunState = new AkariRunState(this, StateMachine);
        JumpState = new AkariJumpState(this, StateMachine);
        FallState = new AkariFallState(this, StateMachine);

        WallSlideState = new AkariWallSlideState(this, StateMachine);
        WallClingState = new AkariWallClingState(this, StateMachine);
        WallJumpState = new AkariWallJumpState(this, StateMachine);
        VerticalWallJumpState = new AkariVerticalWallJumpState(this, StateMachine);

        SpiritStepState = new AkariSpiritStepState(this, StateMachine);
        CrescentDanceState = new AkariCrescentDanceState(this, StateMachine);
        FallingMoonState = new AkariFallingMoonState(this, StateMachine);
        MoonfallState = new AkariMoonfallState(this, StateMachine);
        PassingReaperState = new AkariPassingReaperState(this, StateMachine);

        StateMachine.Initialize(IdleState);
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        AkariState resolvedState = stateResolver.Resolve(this);
        StateMachine.ChangeState(resolvedState);

        StateMachine.Update();
    }

    private void FixedUpdate()
    {
        if (Time.timeScale == 0f)
            return;

        StateMachine.FixedUpdate();
    }
}
