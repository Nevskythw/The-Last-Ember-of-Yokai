using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AkariDefeatHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AkariHealth health;
    [SerializeField] private AkariMovement movement;
    [SerializeField] private AkariCombatController combat;
    [SerializeField] private AkariSpiritStep spiritStep;
    [SerializeField] private AkariAttackHitbox attackHitbox;

    private Rigidbody2D rb;
    private bool isDefeated;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (health == null)
            health = GetComponent<AkariHealth>();

        if (movement == null)
            movement = GetComponent<AkariMovement>();

        if (combat == null)
            combat = GetComponent<AkariCombatController>();

        if (spiritStep == null)
            spiritStep = GetComponent<AkariSpiritStep>();

        if (attackHitbox == null)
            attackHitbox = GetComponentInChildren<AkariAttackHitbox>();
    }

    private void OnEnable()
    {
        if (health != null)
            health.Defeated += HandleDefeat;
    }

    private void Start()
    {
        if (health != null && health.CurrentHealth <= 0)
            HandleDefeat();
    }

    private void OnDisable()
    {
        if (health != null)
            health.Defeated -= HandleDefeat;
    }

    private void HandleDefeat()
    {
        if (isDefeated)
            return;

        isDefeated = true;

        if (attackHitbox != null)
            attackHitbox.Deactivate();

        if (combat != null)
            combat.enabled = false;

        if (movement != null)
            movement.enabled = false;

        if (spiritStep != null)
            spiritStep.enabled = false;

        rb.linearVelocity = Vector2.zero;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;

        Debug.Log("Akari's controls have been disabled.");
    }
}
