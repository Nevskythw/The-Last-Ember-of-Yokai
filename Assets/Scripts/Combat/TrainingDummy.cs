using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class TrainingDummy : MonoBehaviour
{
    private Health health;
    private SpriteRenderer sr;

    private void Awake()
    {
        health = GetComponent<Health>();
        sr = GetComponent<SpriteRenderer>();
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    private void OnDestroy()
    {
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    private void OnDamaged(Vector2 source)
    {
        Debug.Log("Dummy hit! HP " + health.Current + "/" + health.Max);
        StartCoroutine(Flash());
    }

    private void OnDied()
    {
        Debug.Log("Dummy died");
        gameObject.SetActive(false);
    }

    private IEnumerator Flash()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(.08f);
        sr.color = Color.white;
    }
}
