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

        StateMachine = new AkariStateMachine();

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

    private void UpdateActiveState()
    {
        if (combatController != null && combatController.IsAttacking)
        {
            switch (combatController.CurrentAttack)
            {
                case AkariCombatAttackType.CrescentDance:
                    StateMachine.ChangeState(CrescentDanceState);
                    break;

                case AkariCombatAttackType.FallingMoon:
                    StateMachine.ChangeState(FallingMoonState);
                    break;

                case AkariCombatAttackType.Moonfall:
                    StateMachine.ChangeState(MoonfallState);
                    break;

                case AkariCombatAttackType.PassingReaper:
                    StateMachine.ChangeState(PassingReaperState);
                    break;
            }

            return;
        }

        switch (movement.CurrentState)
        {
            case AkariMovementState.Idle:
                StateMachine.ChangeState(IdleState);
                break;

            case AkariMovementState.Run:
                StateMachine.ChangeState(RunState);
                break;

            case AkariMovementState.Jump:
                StateMachine.ChangeState(JumpState);
                break;

            case AkariMovementState.Fall:
                StateMachine.ChangeState(FallState);
                break;

            case AkariMovementState.WallSlide:
                StateMachine.ChangeState(WallSlideState);
                break;

            case AkariMovementState.WallCling:
                StateMachine.ChangeState(WallClingState);
                break;

            case AkariMovementState.WallJump:
                StateMachine.ChangeState(WallJumpState);
                break;

            case AkariMovementState.VerticalWallJump:
                StateMachine.ChangeState(VerticalWallJumpState);
                break;

            case AkariMovementState.SpiritStep:
                StateMachine.ChangeState(SpiritStepState);
                break;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        UpdateActiveState();
        StateMachine.Update();
    }

    private void FixedUpdate()
    {
        if (Time.timeScale == 0f)
            return;

        StateMachine.FixedUpdate();
    }
}
