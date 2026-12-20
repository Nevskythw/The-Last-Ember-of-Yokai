using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AkariCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Rigidbody2D targetRigidbody;

    [Header("Follow")]
    [SerializeField] private Vector2 followOffset = new Vector2(0f, -0.5f);
    [SerializeField] private float followSmoothTime = 0.15f;

    [Header("Look Ahead")]
    [SerializeField] private float lookAheadDistance = 1.5f;
    [SerializeField] private float lookAheadSmoothTime = 0.2f;
    [SerializeField] private float movementThreshold = 0.1f;

    [Header("Camera Bounds")]
    [SerializeField] private BoxCollider2D cameraBounds;

    [Header("Spirit Step")]
    [SerializeField] private AkariSpiritStep spiritStep;
    [SerializeField] private float ballFollowSmoothTime = 0.08f;

    private float lastBallX;
    private bool wasFollowingBall;

    private Camera cam;

    private Vector3 smoothVelocity;

    private float currentLookAhead;
    private float lookAheadVelocity;

    private void Awake()
    {
        cam = GetComponent<Camera>();

        if (targetRigidbody == null && target != null)
        {
            targetRigidbody = target.GetComponent<Rigidbody2D>();
        }
    }

    private void LateUpdate()
    {
        if (target == null || targetRigidbody == null)
            return;

        Transform ball = spiritStep != null ? spiritStep.ActiveBallTransform : null;
        bool followingBall = ball != null;

        Vector3 followPosition = followingBall ? ball.position : target.position;

        float horizontalVelocity = targetRigidbody.linearVelocity.x;
        if (followingBall)
        {
            // Ball isn't a rigidbody, so derive its velocity from movement.
            horizontalVelocity = wasFollowingBall ? (ball.position.x - lastBallX) / Mathf.Max(Time.deltaTime, 0.0001f) : 0f;
            lastBallX = ball.position.x;
        }
        wasFollowingBall = followingBall;

        HandleLookAhead(horizontalVelocity);

        Vector3 targetPosition = new Vector3(followPosition.x + followOffset.x + currentLookAhead, followPosition.y + followOffset.y, transform.position.z);

        targetPosition = ClampToBounds(targetPosition);

        float smoothTime = followingBall ? ballFollowSmoothTime : followSmoothTime;
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, targetPosition, ref smoothVelocity, smoothTime);

        Vector3 clampedPosition = ClampToBounds(smoothedPosition);

        if (!Mathf.Approximately(smoothedPosition.x, clampedPosition.x))
            smoothVelocity.x = 0f;

        if (!Mathf.Approximately(smoothedPosition.y, clampedPosition.y))
            smoothVelocity.y = 0f;

        transform.position = clampedPosition;
    }

    private void HandleLookAhead(float horizontalVelocity)
    {
        float targetLookAhead = 0f;

        if (horizontalVelocity > movementThreshold)
            targetLookAhead = lookAheadDistance;
        else if (horizontalVelocity < -movementThreshold)
            targetLookAhead = -lookAheadDistance;

        currentLookAhead = Mathf.SmoothDamp(currentLookAhead, targetLookAhead, ref lookAheadVelocity, lookAheadSmoothTime);
    }

    private Vector3 ClampToBounds(Vector3 position)
    {
        if (cameraBounds == null)
            return position;

        Bounds bounds = cameraBounds.bounds;

        float cameraHalfHeight = cam.orthographicSize;
        float cameraHalfWidth = cameraHalfHeight * cam.aspect;

        float minX = bounds.min.x + cameraHalfWidth;
        float maxX = bounds.max.x - cameraHalfWidth;

        float minY = bounds.min.y + cameraHalfHeight;
        float maxY = bounds.max.y - cameraHalfHeight;

        if (minX > maxX)
            position.x = bounds.center.x;
        else
            position.x = Mathf.Clamp(position.x, minX, maxX);

        if (minY > maxY)
            position.y = bounds.center.y;
        else
            position.y = Mathf.Clamp(position.y, minY, maxY);

        return position;
    }
}
