using UnityEngine;

public class MenuCursorTarget : MonoBehaviour
{
    [SerializeField] private RectTransform target;

    public RectTransform Target => target != null ? target : (RectTransform)transform;
}
