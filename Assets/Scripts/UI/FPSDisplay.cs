using TMPro;
using UnityEngine;

public class FPSDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;

    private const string ShowFPSKey = "ShowFPS";

    private float elapsedTime;
    private int frameCount;

    private void Start()
    {
        bool showFPS = PlayerPrefs.GetInt(ShowFPSKey, 1) == 1;
        fpsText.gameObject.SetActive(showFPS);
    }

    private void Update()
    {
        elapsedTime += Time.unscaledDeltaTime;
        frameCount++;

        if (elapsedTime >= 0.25f)
        {
            int fps = Mathf.RoundToInt(frameCount / elapsedTime);
            fpsText.text = fps + " FPS";

            elapsedTime = 0f;
            frameCount = 0;
        }
    }
}
