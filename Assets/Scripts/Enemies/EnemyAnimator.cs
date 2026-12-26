using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public bool Has(string state)
    {
        return animator != null && animator.HasState(0, Animator.StringToHash(state));
    }

    public bool Play(string state)
    {
        if (!Has(state))
            return false;
        animator.Play(Animator.StringToHash(state), 0, 0f);
        return true;
    }

    // Length in seconds of the state that is playing now
    // (read one from after Play, so the Animator has switched to it)
    public float CurrentLength
    {
        get
        {
            var info = animator.GetCurrentAnimatorStateInfo(0);
            return info.length / Mathf.Max(.01f, info.speed * animator.speed);
        }
    }
}
