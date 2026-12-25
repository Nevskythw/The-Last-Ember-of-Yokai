using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuCursor : MonoBehaviour
{
    [SerializeField] private RectTransform leftMarker;
    [SerializeField] private RectTransform rightMarker;
    [SerializeField] private float padding = 40f;
    [SerializeField] private float followSpeed = 30f;

    private readonly Vector3[] corners = new Vector3[4];

    private GameObject lastSelected;
    private bool wasVisible;

    private void LateUpdate()
    {
        var es = EventSystem.current;
        GameObject sel = es != null ? es.currentSelectedGameObject : null;

        TMP_Text label = null;
        if (sel != null && sel.GetComponent<Button>() != null)
            label = sel.GetComponentInChildren<TMP_Text>();

        bool visible = label != null;
        leftMarker.gameObject.SetActive(visible);
        rightMarker.gameObject.SetActive(visible);

        if (!visible)
        {
            wasVisible = false;
            lastSelected = sel;
            return;
        }

        // "move" sound when going between buttons in the same list
        if (lastSelected != null && sel != lastSelected && sel.transform.parent == lastSelected.transform.parent)
        {
            MenuSounds.PlayMove();
        }
        lastSelected = sel;

        Vector3 leftTarget;
        Vector3 rightTarget;

        var custom = sel.GetComponent<MenuCursorTarget>();
        if (custom != null)
        {
            // flank the whole rectangle (used by achievement rows)
            RectTransform box = custom.Target;
            box.GetWorldCorners(corners);
            float s = box.lossyScale.x;
            Vector3 mid = (corners[0] + corners[2]) * .5f;
            leftTarget = new Vector3(corners[0].x - padding * s, mid.y, mid.z);
            rightTarget = new Vector3(corners[2].x + padding * s, mid.y, mid.z);
        }
        else
        {
            RectTransform rt = label.rectTransform;
            Vector3 center = rt.TransformPoint(rt.rect.center);
            float half = (label.preferredWidth * 0.5f + padding) * rt.lossyScale.x;
            leftTarget = center + Vector3.left * half;
            rightTarget = center + Vector3.right * half;
        }

        if (!wasVisible)
        {
            leftMarker.position = leftTarget;
            rightMarker.position = rightTarget;
            wasVisible = true;
        }
        else
        {
            float k = 1f - Mathf.Exp(-followSpeed * Time.unscaledDeltaTime);
            leftMarker.position = Vector3.Lerp(leftMarker.position, leftTarget, k);
            rightMarker.position = Vector3.Lerp(rightMarker.position, rightTarget, k);
        }
    }
}
