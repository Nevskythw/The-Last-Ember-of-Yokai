using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private CameraFollow cameraFollow;

    private void Start()
    {
        var data = SaveManager.Current;
        if (data == null) // scene started directly from the editor
            return;

        player.Health.SetHealth(data.health, data.maxHealth);

        if (data.hasRespawn)
        {
            var p = new Vector3(data.respawnX, data.respawnY, player.transform.position.z);
            player.transform.position = p;
            player.SetRespawnPoint(p);
            cameraFollow.Snap();
        }
    }

    private void Update()
    {
        if (SaveManager.Current != null)
            SaveManager.Current.playTime += Time.deltaTime;

        // TEMPORARY test key until checkpoints exist
        if (Keyboard.current != null && Keyboard.current.f5Key.wasPressedThisFrame)
            SaveNow();

        // TEMPORARY: F6 unlocks the next locked achievement, F7 resets them all
        if (Keyboard.current != null && AchievementManager.Database != null)
        {
            if (Keyboard.current.f6Key.wasPressedThisFrame)
            {
                foreach (var a in AchievementManager.Database.achievements)
                {
                    if (AchievementManager.IsUnlocked(a.id))
                        continue;
                    AchievementManager.Unlock(a.id);
                    break;
                }
            }
            if (Keyboard.current.f7Key.wasPressedThisFrame)
                AchievementManager.ResetAll();
        }
    }

    public void SaveNow()
    {
        var data = SaveManager.Current;
        if (data == null)
            return;

        // TEMPORARY: acts like a checkpoint until real ones exist
        player.SetRespawnPoint(player.transform.position);

        data.sceneName = SceneManager.GetActiveScene().name;
        data.health = player.Health.Current;
        data.maxHealth = player.Health.Max;
        data.hasRespawn = true;
        data.respawnX = player.RespawnPoint.x;
        data.respawnY = player.RespawnPoint.y;

        SaveManager.SaveActive();
        Debug.Log("Game saved");
    }
}
