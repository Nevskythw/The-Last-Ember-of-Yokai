using UnityEngine;

public class AkariAnimationEvents : MonoBehaviour
{
    private AkariMovement akariMovement;

    private void Awake()
    {
        akariMovement = GetComponentInParent<AkariMovement>();
    }

    public void UnlockWallJumpOrientation()
    {
        if (akariMovement != null)
            akariMovement.UnlockWallJumpOrientation();
    }
}
