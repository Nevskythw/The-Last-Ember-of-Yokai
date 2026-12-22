using UnityEngine;

public enum AttackKind
{
    Slash1,
    Slash2,
    Slash3,
    Up,
    AirSlash,
    AirUp,
    Down
}

[System.Serializable]
public class AttackData
{
    public int damage = 1;
    public float windup = .06f;
    public float active = .08f;
    public float recovery = .14f;
    public Vector2 hitboxSize = new Vector2(3.5f, 3f);
    public Vector2 hitboxOffset = new Vector2(2.2f, 1.5f);
    public float lunge = 0f;

    public float Total => windup + active + recovery;
}

[CreateAssetMenu(fileName = "ScytheConfig", menuName = "Player/Scythe Config")]
public class ScytheConfig : ScriptableObject
{
    public float comboResetTime = .35f;
    public float pogoSpeed = 24f;

    public AttackData slash1 = new AttackData { lunge = 2f };
    public AttackData slash2 = new AttackData { lunge = 2f, windup = .05f };
    public AttackData slash3 = new AttackData
    {
        damage = 2,
        windup = .14f,
        active = .1f,
        recovery = .3f,
        lunge = 5f,
        hitboxSize = new Vector2(4.5f, 3.5f),
        hitboxOffset = new Vector2(2.6f, 1.6f)
    };
    public AttackData upSlash = new AttackData
    {
        hitboxSize = new Vector2(3.5f, 3f),
        hitboxOffset = new Vector2(0.3f, 3.2f)
    };
    public AttackData airSlash = new AttackData();
    public AttackData airUpSlash = new AttackData
    {
        hitboxSize = new Vector2(3.5f, 3f),
        hitboxOffset = new Vector2(0.3f, 3.2f)
    };
    public AttackData downSlash = new AttackData
    {
        windup = .05f,
        hitboxSize = new Vector2(2.6f, 2.2f),
        hitboxOffset = new Vector2(0, -.9f)
    };

    public AttackData Get(AttackKind kind)
    {
        switch (kind)
        {
            case AttackKind.Slash1:
                return slash1;
            case AttackKind.Slash2:
                return slash2;
            case AttackKind.Slash3:
                return slash3;
            case AttackKind.Up:
                return upSlash;
            case AttackKind.AirUp:
                return airUpSlash;
            case AttackKind.Down:
                return downSlash;
            default:
                return airSlash;
        }
    }
}
