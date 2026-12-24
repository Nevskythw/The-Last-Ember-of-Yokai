using UnityEngine;

public class HudScaler : MonoBehaviour
{
    private Vector3 baseScake;

    private void Awake()
    {
        baseScake = transform.localScale;
    }

    private void OnEnable()
    {
        GameSettings.Changed += Apply;
        Apply();
    }

    private void OnDisable()
    {
        GameSettings.Changed -= Apply;
    }

    private void Apply()
    {
        transform.localScale = baseScake * GameSettings.HudScale;
    }
}
