using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hive : Enemy
{
    [Header("Spawning")]
    [SerializeField] private Wasp waspPrefab;
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, -1.2f);
    [SerializeField] private float activateRange = 14f;
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxAlive = 3;
    [SerializeField, Range(0f, 1f)] private float spawnAt = .7f;
    [SerializeField] private float produceFallback = .9f;

    private readonly List<Wasp> alive = new List<Wasp>();
    private float nextSpawnTime;

    protected override void Start()
    {
        base.Start();
        SetLoop("Idle");
        nextSpawnTime = Time.time + 1.5f;
    }

    protected override void Update()
    {
        base.Update();
        if (IsDead || Busy || Time.time < nextSpawnTime)
            return;
        if (player == null || DistanceToPlayer > activateRange)
            return;

        alive.RemoveAll(w => w == null || !w.gameObject.activeSelf);
        if (alive.Count >= maxAlive)
        {
            nextSpawnTime = Time.time + 1f;
            return;
        }

        StartCoroutine(ProduceRoutine());
    }

    private IEnumerator ProduceRoutine()
    {
        Busy = true;
        yield return PlayAttack("Produce", produceFallback, spawnAt, SpawnWasp);
        nextSpawnTime = Time.time + spawnInterval;
        Busy = false;
        PlayLoop();
    }

    private void SpawnWasp()
    {
        if (waspPrefab == null)
            return;
        Vector3 offset = (Vector3)(spawnOffset * Scale) + (Vector3)(Random.insideUnitSphere * .4f * Scale);
        var wasp = Instantiate(waspPrefab, transform.position + offset, Quaternion.identity);
        alive.Add(wasp);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activateRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + (Vector3)(spawnOffset * Mathf.Abs(transform.lossyScale.y)), .2f);
    }
}
