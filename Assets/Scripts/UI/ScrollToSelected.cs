using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ScrollToSelected : MonoBehaviour
{
    [SerializeField] private float margin = 20f;

    private ScrollRect scroll;
    private GameObject last;
    private readonly Vector3[] item = new Vector3[4];
    private readonly Vector3[] view = new Vector3[4];

    private void Awake()
    {
        scroll = GetComponent<ScrollRect>();
    }

    private void LateUpdate()
    {
        var es = EventSystem.current;
        GameObject sel = es != null ? es.currentSelectedGameObject : null;
        if (sel == null || sel == last)
            return;
        last = sel;

        if (!sel.transform.IsChildOf(scroll.content))
            return;

        ((RectTransform)sel.transform).GetWorldCorners(item);
        scroll.viewport.GetWorldCorners(view);

        float scale = scroll.content.lossyScale.y;
        float m = margin * scale;
        float delta = 0f;

        if (item[1].y + m > view[1].y)      // item above the view
            delta = view[1].y - (item[1].y + m);
        else if (item[0].y - m < view[0].y) // item below the view
            delta = view[0].y - (item[0].y - m);

        if (delta != 0f)
            scroll.content.position += new Vector3(0f, delta, 0f);
    }
}
