using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementConfig", menuName = "Player/Movement Config")]
public class PlayerMovementConfig : ScriptableObject
{
    [Header("Input")]
    public float inputDeadzone = .2f;

    [Header("Ground Movement")]
    public float runSpeed = 10f;
    public float groundAcceleration = 90f;
    public float groundDeceleration = 110f;
}
