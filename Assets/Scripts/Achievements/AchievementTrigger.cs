using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AchievementTrigger : MonoBehaviour
{
    [SerializeField] private string achievementId;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            AchievementManager.Unlock(achievementId);
    }
}
