using UnityEngine;

public class PlayerAbilities : MonoBehaviour
{
    [field: SerializeField] public bool CanSprint { get; set; } = true;
    [field: SerializeField] public bool CanDoubleJump { get; set; } = true;
    [field: SerializeField] public bool CanGlide { get; set; } = true;
    [field: SerializeField] public bool CanAirDash { get; set; } = true;
    [field: SerializeField] public bool CanWallCling { get; set; } = true;
    [field: SerializeField] public bool CanSwim { get; set; } = true;
}
