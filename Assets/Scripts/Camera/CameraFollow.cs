using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private PlayerController player;
    [SerializeField] private Collider2D levelBounds;
    [SerializeField] private float pixelsPerUnit = 16f;

    [Header("Horizontal")]
    [SerializeField] private float xSmoothTime = .15f;
    [SerializeField] private float lookAheadDistance = 3f;
    [SerializeField] private float lookAheadSmoothTime = .35f;

    [Header("Vertical")]
    [SerializeField] private float yOffset = 1.5f;
    [SerializeField] private float groundedSmoothTime = .25f;
    [SerializeField] private float airSmoothTime = .12f;
    [SerializeField] private float airDeadzone = 3f;
    [SerializeField] private float fallLookThreshold = 12f;
    [SerializeField] private float fallLookMax = 4f;
    [SerializeField] private float fallLookSmoothTime = .3f;

    [Header("Look up / down")]
    [SerializeField] private float lookDistance = 5f;
    [SerializeField] private float lookHoldTime = .6f;
    [SerializeField] private float lookSmoothTime = .25f;

    private Camera cam;

    private float baseX, baseY;
    private float lead, look, fallLead;
    private float baseXVel, baseYVel, leadVel, lookVel, fallLeadVel;
    private float lookTimer;

    private float shakeMagnitude, shakeDuration, shakeTimeLeft;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Start()
    {
        player.Respawned += Snap;
        player.Health.Damaged += OnPlayerDamaged;
        Snap();
    }

    private void OnDestroy()
    {
        if (player == null)
            return;

        player.Respawned -= Snap;
        player.Health.Damaged -= OnPlayerDamaged;
    }

    public void Snap()
    {
        Vector3 p = player.transform.position;
        baseX = p.x;
        baseY = p.y + yOffset;
        lead = look = fallLead = 0f;
        baseXVel = baseYVel = leadVel = lookVel = fallLeadVel = 0f;
        lookTimer = 0f;
        ApplyPosition();
    }

    public void Shake(float magnitude, float duration)
    {
        if (!GameSettings.CameraShake)
            return;

        shakeMagnitude = magnitude;
        shakeDuration = duration;
        shakeTimeLeft = duration;
    }

    private void OnPlayerDamaged(Vector2 source)
    {
        Shake(0.3f, 0.25f);
    }

    private void LateUpdate()
    {
        Vector3 p = player.transform.position;
        var motor = player.Motor;
        var input = player.InputReader;
        var state = player.StateMachine.Current;

        // horizontal base + look-ahead
        baseX = Mathf.SmoothDamp(baseX, p.x, ref baseXVel, xSmoothTime);

        bool moving = Mathf.Abs(motor.Velocity.x) > .5f;
        float leadTarget = moving ? motor.Facing * lookAheadDistance : 0f;
        lead = Mathf.SmoothDamp(lead, leadTarget, ref leadVel, lookAheadSmoothTime);

        // vertical base
        float desiredY = p.y + yOffset;
        bool freeFollow = player.Collisions.IsGrounded || state is WallSlideState || state is WallClimbState || state is SwimState;

        float targetY;
        float smooth;
        if (freeFollow)
        {
            targetY = desiredY;
            smooth = groundedSmoothTime;
        }
        else
        {
            smooth = airSmoothTime;
            targetY = baseY;
            if (desiredY > baseY + airDeadzone)
                targetY = desiredY - airDeadzone;
            else if (desiredY < baseY - airDeadzone)
                targetY = desiredY - airDeadzone;
        }
        baseY = Mathf.SmoothDamp(baseY, targetY, ref baseYVel, smooth);

        // look further down on long falls
        float vy = motor.Velocity.y;
        float fallTarget = vy < -fallLookThreshold ? -Mathf.Min(fallLookMax, (-vy - fallLookThreshold) * .25f) : 0f;
        fallLead = Mathf.SmoothDamp(fallLead, fallTarget, ref fallLeadVel, fallLookSmoothTime);

        // look up / down while standing still
        float lookTarget = 0f;
        if (state is IdleState && Mathf.Abs(input.Move.y) > .5f)
        {
            lookTimer += Time.deltaTime;
            if (lookTimer >= lookHoldTime)
                lookTarget = Mathf.Sign(input.Move.y) * lookDistance;
        }
        else
        {
            lookTimer = 0;
        }
        look = Mathf.SmoothDamp(look, lookTarget, ref lookVel, lookSmoothTime);

        ApplyPosition();
    }

    private void ApplyPosition()
    {
        Vector2 pos = new Vector2(baseX + lead, baseY + look + fallLead);
        pos = ClampToBounds(pos);

        if (shakeTimeLeft > 0f)
        {
            shakeTimeLeft -= Time.deltaTime;
            float strength = shakeMagnitude * Mathf.Clamp01(shakeTimeLeft / shakeDuration);
            pos += Random.insideUnitCircle * strength;
        }

        pos.x = Mathf.Round(pos.x * pixelsPerUnit) / pixelsPerUnit;
        pos.y = Mathf.Round(pos.y * pixelsPerUnit) / pixelsPerUnit;
        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
    }

    private Vector2 ClampToBounds(Vector2 p)
    {
        if (levelBounds == null)
            return p;

        Bounds b = levelBounds.bounds;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        p.x = b.size.x <= halfW * 2f ? b.center.x : Mathf.Clamp(p.x, b.min.x + halfW, b.max.x - halfW);
        p.y = b.size.y <= halfH * 2f ? b.center.y : Mathf.Clamp(p.y, b.min.y + halfH, b.max.y - halfH);
        return p;
    }
}
