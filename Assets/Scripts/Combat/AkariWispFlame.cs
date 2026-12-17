using UnityEngine;

public class AkariWispFlame : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AkariInputReader inputReader;
    [SerializeField] private AkariMovement movement;
    [SerializeField] private Transform firePoint;
    [SerializeField] private WispFlameProjectile projectilePrefab;

    [Header("Wisp Flame Settings")]
    [SerializeField] private int damage = 8;
    [SerializeField] private float fireCooldown = 0.35f;

    private float nextFireTime;

    private void Awake()
    {
        if (inputReader == null)
            inputReader = GetComponent<AkariInputReader>();

        if (movement == null)
            movement = GetComponent<AkariMovement>();
    }

    private void Update()
    {
        if (!inputReader.ConsumeWispFlamePressed())
            return;

        if (Time.time < nextFireTime)
            return;

        Fire();
    }

    private void Fire()
    {
        if (projectilePrefab == null || firePoint == null)
            return;

        Vector2 direction = new Vector2(
            movement.FacingDirection,
            0f
        );

        WispFlameProjectile projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        projectile.Initialize(direction, damage);

        nextFireTime = Time.time + fireCooldown;
    }
}
