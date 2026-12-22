using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MenuSounds : MonoBehaviour
{
    public static MenuSounds Instance { get; private set; }

    [SerializeField] private AudioClip move;
    [SerializeField] private AudioClip confirm;
    [SerializeField] private AudioClip back;

    private AudioSource source;

    private void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
    }

    public static void PlayMove() => Play(Instance != null ? Instance.move : null);
    public static void PlayConfirm() => Play(Instance != null ? Instance.confirm : null);
    public static void PlayBack() => Play(Instance != null ? Instance.back : null);

    private static void Play(AudioClip clip)
    {
        if (Instance == null || clip == null)
            return;

        Instance.source.PlayOneShot(clip);
    }
}
