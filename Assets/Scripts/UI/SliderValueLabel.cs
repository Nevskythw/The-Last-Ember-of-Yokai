using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderValueLabel : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text label;

    private void Update()
    {
        if (slider == null || label == null)
            return;
        label.text = Mathf.RoundToInt(slider.value * 100f) + "%";
    }
}
