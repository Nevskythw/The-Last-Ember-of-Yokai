using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float idleFidgetDelay = 8f;

    private PlayerController player;
    private int currentHash;
    private bool overlayActive;
    private float idleTimer;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void Start()
    {
        player.StateMachine.StateChanged += OnStateChanged;
        if (player.StateMachine.Current != null)
            OnStateChanged(null, player.StateMachine.Current);
    }

    private void OnDestroy()
    {
        if (player != null && player.StateMachine != null)
            player.StateMachine.StateChanged -= OnStateChanged;
    }

    private void Update()
    {
        var state = player.StateMachine.Current;

        if (overlayActive && OverlayFinished())
        {
            overlayActive = false;
            PlayLoopFor(state, null);
        }

        if (state is SwimState)
        {
            UpdateSwim();
        }
        else if (state is IdleState && !overlayActive)
        {
            idleTimer += Time.deltaTime;
            if (idleTimer >= idleFidgetDelay)
            {
                idleTimer = 0f;
                if (PlayAny(false, "IdleFidget"))
                    overlayActive = true;
            }
        }
    }

    private void OnStateChanged(PlayerState prev, PlayerState next)
    {
        player.Motor.SetOnWall(next is WallSlideState || next is WallClimbState);

        overlayActive = false;
        idleTimer = 0f;

        string transition = GetTransition(prev, next);
        if (transition != null && PlayAny(false, transition))
        {
            overlayActive = true;
            return;
        }

        PlayLoopFor(next, prev);
    }

    private string GetTransition(PlayerState prev, PlayerState next)
    {
        if ((prev is FallState || prev is GlideState) && next is IdleState)
            return "Land";
        if (prev is RunState && next is SprintState)
            return "RunToSprint";
        if (prev is SprintState && next is RunState)
            return "SprintToRun";
        if (prev is TurnState t && t.Kind == TurnKind.Idle && next is RunState)
            return "TurnToRun";
        return null;
    }

    private void PlayLoopFor(PlayerState state, PlayerState prev)
    {
        bool moving = Mathf.Abs(player.InputReader.Move.x) > player.Config.inputDeadzone;

        switch (state)
        {
            case IdleState:
                PlayAny(false, "Idle");
                break;
            case RunState:
                PlayAny(false, "Run");
                break;
            case SprintState:
                PlayAny(false, "Sprint", "Run");
                break;
            case SprintStopState:
                PlayAny(false, "SprintStop", "Idle");
                break;

            case TurnState turn:
                if (turn.Kind == TurnKind.Idle)
                    PlayAny(false, "IdleTurn", "Idle");
                else if (turn.Kind == TurnKind.Run)
                    PlayAny(false, "RunTurn", "Run");
                else
                    PlayAny(false, "SprintTurn", "Sprint", "Run");
                break;

            case JumpState:
                PlayJump(prev, moving);
                break;
            case DoubleJumpState:
                PlayAny(false, moving ? "DoubleJumpMoving" : "DoubleJumpIdle", "DoubleJump", "Jump");
                break;
            case FallState:
                PlayAny(false, "Fall", "Jump");
                break;
            case HardLandState:
                PlayAny(false, "HardLand", "Land", "Idle");
                break;
            case GlideState:
                PlayAny(false, "Glide", "Fall");
                break;

            case AirDashState dash:
                PlayAny(false, dash.IsDown ? "AirDashDown" : "AirDash", "AirDash", "Fall");
                break;

            case WallSlideState:
                PlayAny(false, "WallSlide", "WallHold", "Fall");
                break;
            case WallClimbState:
                PlayAny(false, "WallClimb", "WallSlide", "WallHold");
                break;
            case WallJumpState:
                PlayAny(false, "WallJump", "Jump");
                break;

            case HurtState:
                PlayAny(false, "Hurt");
                break;
            case DeadState:
                PlayAny(false, "Death", "Hurt");
                break;
            case SwimState:
                UpdateSwim();
                break;

            case AttackState atk:
                PlayAttack(atk.Kind);
                break;
        }
    }

    private void PlayJump(PlayerState prev, bool moving)
    {
        string prefix = "";
        if (prev is SprintState || prev is SprintStopState)
            prefix = "Sprint";
        else if (prev is RunState || (prev is TurnState t && t.Kind != TurnKind.Idle))
            prefix = "Run";

        string variant = moving ? "JumpMoving" : "JumpIdle";
        PlayAny(false, prefix + variant, variant, "Jump");
    }

    private void UpdateSwim()
    {
        var input = player.InputReader;
        bool moving = input.Move.magnitude > player.Config.inputDeadzone;

        if (!moving)
            PlayAny(true, "SwimIdle", "Swim", "Idle");
        else if (input.SprintHeld)
            PlayAny(true, "SwimFast", "Swim");
        else
            PlayAny(true, "Swim", "SwimIdle");
    }

    private bool OverlayFinished()
    {
        var info = animator.GetCurrentAnimatorStateInfo(0);
        return info.shortNameHash == currentHash && info.normalizedTime >= 1f;
    }

    private bool PlayAny(bool onlyIfChanged, params string[] names)
    {
        foreach (string n in names)
        {
            int hash = Animator.StringToHash(n);
            if (!animator.HasState(0, hash))
                continue;

            if (!onlyIfChanged || hash != currentHash)
            {
                animator.Play(hash, 0, 0f);
                currentHash = hash;
            }
            return true;
        }
        return false;
    }

    private void PlayAttack(AttackKind kind)
    {
        switch (kind)
        {
            case AttackKind.Slash1:
                PlayAny(false, "Slash1");
                break;
            case AttackKind.Slash2:
                PlayAny(false, "Slash2", "Slash1");
                break;
            case AttackKind.Slash3:
                PlayAny(false, "Slash3", "Slash1");
                break;
            case AttackKind.Up:
                PlayAny(false, "UpSlash", "Slash1");
                break;
            case AttackKind.AirSlash:
                PlayAny(false, "AirSlash", "Slash1");
                break;
            case AttackKind.AirUp:
                PlayAny(false, "AirUpSlash", "UpSlash", "AirSlash");
                break;
            case AttackKind.Down:
                PlayAny(false, "DownSlash", "AirSlash");
                break;
        }
    }
}
