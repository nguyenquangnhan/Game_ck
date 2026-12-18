using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 offset = new Vector2(1.5f, 0.5f);
    [SerializeField] private float smoothTime = 0.18f;

    [Header("Map Bounds")]
    [SerializeField] private bool clampToBounds = true;
    [SerializeField] private Vector2 minBounds = new Vector2(-87f, -8f);
    [SerializeField] private Vector2 maxBounds = new Vector2(-37f, 3f);

    private Camera cam;
    private Vector3 velocity;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (target == null)
        {
            var player = GameObject.Find("Player");
            if (player != null) target = player.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            transform.position.z
        );

        Vector3 smoothed = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);

        if (clampToBounds && cam != null && cam.orthographic)
        {
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;

            float minX = minBounds.x + halfW;
            float maxX = maxBounds.x - halfW;
            float minY = minBounds.y + halfH;
            float maxY = maxBounds.y - halfH;

            smoothed.x = (minX <= maxX) ? Mathf.Clamp(smoothed.x, minX, maxX) : (minBounds.x + maxBounds.x) * 0.5f;
            smoothed.y = (minY <= maxY) ? Mathf.Clamp(smoothed.y, minY, maxY) : (minBounds.y + maxBounds.y) * 0.5f;
        }

        transform.position = smoothed;
    }
}
