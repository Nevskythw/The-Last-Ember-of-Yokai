using UnityEngine;

public class AkariAnimationEvents : MonoBehaviour
{
    [SerializeField] private AkariSpiritStep spiritStep;

    private void Awake()
    {
        if (spiritStep == null)
            spiritStep = GetComponentInParent<AkariSpiritStep>();
    }

    public void SpiritStepLaunchBall() => spiritStep.LaunchBall();
    public void SpiritStepDashFinished() => spiritStep.OnDashClipFinished();
}
