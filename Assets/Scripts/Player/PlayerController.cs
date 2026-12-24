using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerCollisionChecker))]
[RequireComponent(typeof(PlayerMotor))]
[RequireComponent(typeof(PlayerAbilities))]
[RequireComponent(typeof(Health))]
public class PlayerController : MonoBehaviour
{
    public PlayerInputReader InputReader { get; private set; }
    public PlayerCollisionChecker Collisions { get; private set; }
    public PlayerStateMachine StateMachine { get; private set; }

    public PlayerMotor Motor { get; private set; }
    public PlayerAbilities Abilities { get; private set; }
    public Health Health { get; private set; }
    public Vector2 LastHitSource { get; private set; }

    public Vector3 RespawnPoint => respawnPosition;
    public void SetRespawnPoint(Vector3 point) => respawnPosition = point;

    public event System.Action Respawned;

    public IdleState Idle { get; private set; }
    public RunState Run { get; private set; }
    public JumpState Jump { get; private set; }
    public FallState Fall { get; private set; }
    public SprintState Sprint { get; private set; }
    public HardLandState HardLand { get; private set; }
    public WallSlideState WallSlide { get; private set; }
    public WallClimbState WallClimb { get; private set; }
    public WallJumpState WallJump { get; private set; }
    public DoubleJumpState DoubleJump { get; private set; }
    public GlideState Glide { get; private set; }
    public AirDashState AirDash { get; private set; }
    public TurnState Turn { get; private set; }
    public SprintStopState SprintStop { get; private set; }
    public HurtState Hurt { get; private set; }
    public DeadState Dead { get; private set; }
    public SwimState Swim { get; private set; }
    public AttackState Attack { get; private set; }

    public bool SprintMomentum { get; set; }
    public int LastWallDirection { get; set; }
    public bool DoubleJumpUsed { get; set; }
    public bool AirDashUsed { get; set; }
    public float SwimBlockedUntil { get; set; }
    public int ComboStep { get; set; }
    public float LastAttackEndTime { get; set; }
    public float? JumpVelocityOverride { get; set; }
    public LayerMask AttackMask { get; private set; }

    [SerializeField] private ScytheConfig scythe;
    public ScytheConfig Scythe => scythe;

    public float LastGroundedTime { get; set; }
    public bool CanCoyoteJump => Time.time - LastGroundedTime <= Config.coyoteTime;

    [SerializeField] private int hazardDamage = 1;
    private int hazardLayer;
    private Vector3 respawnPosition;

    private readonly HashSet<Collider2D> waters = new HashSet<Collider2D>();
    private int waterLayer;

    public bool InWater => waters.Count > 0;

    public float WaterTop
    {
        get
        {
            float top = float.MinValue;
            foreach (var w in waters)
            {
                if (w != null)
                    top = Mathf.Max(top, w.bounds.max.y);
            }
            return top;
        }
    }

    public bool Submerged => InWater && transform.position.y + Config.swimBodyOffset < WaterTop;

    [SerializeField] private PlayerMovementConfig config;
    public PlayerMovementConfig Config => config;

    private void Awake()
    {
        InputReader = GetComponent<PlayerInputReader>();
        Collisions = GetComponent<PlayerCollisionChecker>();
        Motor = GetComponent<PlayerMotor>();
        Abilities = GetComponent<PlayerAbilities>();

        StateMachine = new PlayerStateMachine();
        Idle = new IdleState(this);
        Run = new RunState(this);
        Jump = new JumpState(this);
        Fall = new FallState(this);
        Sprint = new SprintState(this);
        HardLand = new HardLandState(this);
        WallSlide = new WallSlideState(this);
        WallClimb = new WallClimbState(this);
        WallJump = new WallJumpState(this);
        DoubleJump = new DoubleJumpState(this);
        Glide = new GlideState(this);
        AirDash = new AirDashState(this);
        Turn = new TurnState(this);
        SprintStop = new SprintStopState(this);
        Hurt = new HurtState(this);
        Dead = new DeadState(this);
        Swim = new SwimState(this);

        waterLayer = LayerMask.NameToLayer("Water");

        hazardLayer = LayerMask.NameToLayer("Hazard");
        Health = GetComponent<Health>();
        Health.Damaged += OnDamaged;
        Health.Died += OnDied;

        Attack = new AttackState(this);
        AttackMask = LayerMask.GetMask("Enemy", "Hazard");
    }

    private void Start()
    {
        respawnPosition = transform.position;
        Motor.SetGravityScale(Config.gravityScale);
        StateMachine.Initialize(Idle);
    }

    private void Update()
    {
        if (Collisions.IsGrounded && Motor.Velocity.y <= .1f)
        {
            LastGroundedTime = Time.time;
            DoubleJumpUsed = false;
            AirDashUsed = false;
        }

        if (Abilities.CanSwim && Submerged && Time.time >= SwimBlockedUntil && StateMachine.Current is not (HurtState or DeadState or SwimState))
            StateMachine.ChangeState(Swim);

        StateMachine.Tick();
    }

    private void FixedUpdate() => StateMachine.FixedTick();

    private void OnDestroy()
    {
        Health.Damaged -= OnDamaged;
        Health.Died -= OnDied;
    }

    private void OnDamaged(Vector2 hitSource)
    {
        LastHitSource = hitSource;
        StateMachine.ChangeState(Hurt);
    }

    private void OnDied()
    {
        if (SaveManager.Current != null)
            SaveManager.Current.deaths++;
        StateMachine.ChangeState(Dead);
    }

    public void Respawn()
    {
        Motor.SetVelocity(Vector2.zero);
        transform.position = respawnPosition;
        Health.ResetHealth();
        DoubleJumpUsed = false;
        AirDashUsed = false;
        StateMachine.ChangeState(Idle);
        Respawned?.Invoke();
    }

    private void OnCollisionEnter2D(Collision2D c)
    {
        CheckHazard(c.collider, c.GetContact(0).point);
    }

    private void OnTriggerStay2D(Collider2D c)
    {
        CheckHazard(c, c.ClosestPoint(transform.position));
    }

    private void CheckHazard(Collider2D other, Vector2 point)
    {
        if (other.gameObject.layer != hazardLayer)
            return;

        Health.TakeDamage(hazardDamage, point);
    }

    private void OnTriggerEnter2D(Collider2D c)
    {
        if (c.gameObject.layer == waterLayer)
            waters.Add(c);
    }

    private void OnTriggerExit2D(Collider2D c)
    {
        if (c.gameObject.layer == waterLayer)
            waters.Remove(c);
    }

    public AttackKind ChooseAttack()
    {
        float y = InputReader.Move.y;
        float dz = Config.inputDeadzone;
        bool grounded = Collisions.IsGrounded;

        if (y > dz)
            return grounded ? AttackKind.Up : AttackKind.AirUp;
        if (!grounded)
            return y < -dz ? AttackKind.Down : AttackKind.AirSlash;

        if (Time.time - LastAttackEndTime > Scythe.comboResetTime)
            ComboStep = 0;
        return (AttackKind)ComboStep;
    }

    private void OnDrawGizmos()
    {
        if (Attack != null && Attack.HitboxActive)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(Attack.HitboxCenter, Attack.HitboxSize);
        }
    }
}
