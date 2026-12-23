using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SelectorClickCycle : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        var slider = GetComponent<Slider>();
        if (!slider.interactable)
            return;

        float next = slider.value + 1f;
        slider.value = next > slider.maxValue ? slider.minValue : next;
    }
}
