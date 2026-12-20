using System;
using UnityEngine;

public class SpiritBall : MonoBehaviour
{
    private Vector3 target;
    private float speed;
    private Action onArrived;
    private bool moving;

    public void Launch(Vector2 targetPosition, float moveSpeed, float facing, Action arrived)
    {
        target = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);
        speed = moveSpeed;
        onArrived = arrived;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(facing);
        transform.localScale = scale;

        moving = true;
    }

    private void Update()
    {
        if (!moving)
            return;

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if ((transform.position - target).sqrMagnitude < 0.0001f)
        {
            moving = false;
            onArrived?.Invoke();
        }
    }
}
