using UnityEngine;

/// <summary>
/// AI Ếch Pepe ứng dụng Predictive Ballistic Aiming (Bắn đón đầu theo quỹ đạo parabol).
/// Tự tính toán vận tốc chạy của Banana Cat để dự đoán vị trí tương lai và giải bài toán động học 2D.
/// </summary>
public class PepeTurret : MonoBehaviour
{
    [Header("Projectile & Timing")]
    [SerializeField] private Sprite tearSprite;
    [SerializeField] private float fireInterval = 2.3f;
    [SerializeField] private float launchSpeedX = -5.5f;
    [SerializeField] private float launchSpeedY = 6.5f;

    [Header("Predictive Ballistic AI")]
    [SerializeField] private bool usePredictiveAI = true;
    [SerializeField] private float aggroRange = 14f;
    [SerializeField] private float bulletGravityScale = 1.4f;
    [SerializeField] private float leadFactor = 0.72f;
    [SerializeField] private float maxLaunchSpeed = 13.5f;
    [SerializeField] private float aimJitter = 0.45f;

    private float timer;
    private Transform playerTransform;
    private Rigidbody2D playerRb;
    private Vector2 lastPredictedPos;
    private Vector2 lastLaunchVelocity;

    private void Start()
    {
        var p = GameObject.Find("Player");
        if (p != null)
        {
            playerTransform = p.transform;
            playerRb = p.GetComponent<Rigidbody2D>();
        }
    }

    private void Update()
    {
        if (playerTransform != null && Vector2.Distance(transform.position, playerTransform.position) > aggroRange)
            return;

        timer += Time.deltaTime;
        if (timer >= fireInterval)
        {
            timer = 0f;
            FireParabolicTear();
        }
    }

    private void FireParabolicTear()
    {
        Vector2 spawnPos = (Vector2)transform.position + new Vector2(0f, 0.35f);
        Vector2 velocity = ComputeBallisticVelocity(spawnPos);
        lastLaunchVelocity = velocity;

        var bullet = new GameObject("PepeTear");
        bullet.transform.position = spawnPos;
        bullet.transform.localScale = new Vector3(0.45f, 0.45f, 1f);

        var sr = bullet.AddComponent<SpriteRenderer>();
        sr.sprite = tearSprite;
        sr.sortingLayerName = "Player";
        sr.sortingOrder = 6;

        var rb = bullet.AddComponent<Rigidbody2D>();
        rb.gravityScale = bulletGravityScale;
        rb.linearVelocity = velocity;

        var col = bullet.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.4f;

        bullet.AddComponent<ProjectileHazard>();
    }

    private Vector2 ComputeBallisticVelocity(Vector2 spawnPos)
    {
        if (!usePredictiveAI || playerTransform == null)
        {
            float dirX = (playerTransform != null && playerTransform.position.x > transform.position.x)
                ? Mathf.Abs(launchSpeedX) : -Mathf.Abs(launchSpeedX);
            return new Vector2(dirX, launchSpeedY);
        }

        Vector2 targetPos = playerTransform.position;
        Vector2 targetVel = playerRb != null ? playerRb.linearVelocity : Vector2.zero;

        // 1. Estimate flight time based on distance
        float dist = Vector2.Distance(spawnPos, targetPos);
        float flightTime = Mathf.Clamp(dist / 7.5f, 0.55f, 1.35f);

        // 2. Predict future player position (with slight natural jitter so Shield/dodge feels fair)
        float jitterX = Random.Range(-aimJitter, aimJitter);
        Vector2 predicted = new Vector2(
            targetPos.x + targetVel.x * flightTime * leadFactor + jitterX,
            targetPos.y + Mathf.Clamp(targetVel.y * flightTime * 0.25f, -1.2f, 1.5f)
        );
        lastPredictedPos = predicted;

        // 3. Solve 2D projectile kinematics: x(t) = x0 + vx*t, y(t) = y0 + vy*t - 0.5*g*t^2
        float g = Mathf.Abs(Physics2D.gravity.y) * bulletGravityScale;
        float vx = (predicted.x - spawnPos.x) / flightTime;
        float vy = (predicted.y - spawnPos.y + 0.5f * g * flightTime * flightTime) / flightTime;

        Vector2 vel = new Vector2(vx, vy);
        if (vel.magnitude > maxLaunchSpeed)
            vel = vel.normalized * maxLaunchSpeed;
        return vel;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerSkillsAndHealth>();
        if (player == null) return;

        var pRb = other.GetComponent<Rigidbody2D>();
        // Stomp from above to defeat Pepe (+50 Score)!
        if (pRb != null && pRb.linearVelocity.y < -0.5f && other.transform.position.y > transform.position.y + 0.3f)
        {
            pRb.linearVelocity = new Vector2(pRb.linearVelocity.x, 12f);
            GameManager.Instance?.AddScore(50);
            Destroy(gameObject);
        }
        else
        {
            player.TakeHit(transform.position);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, aggroRange);

        if (lastLaunchVelocity.sqrMagnitude > 0.1f)
        {
            Gizmos.color = Color.cyan;
            Vector2 p = (Vector2)transform.position + new Vector2(0f, 0.35f);
            float g = Mathf.Abs(Physics2D.gravity.y) * bulletGravityScale;
            for (int i = 1; i <= 12; i++)
            {
                float t = i * 0.1f;
                Vector2 next = p + new Vector2(lastLaunchVelocity.x * t, lastLaunchVelocity.y * t - 0.5f * g * t * t);
                Vector2 prev = p + new Vector2(lastLaunchVelocity.x * (t - 0.1f), lastLaunchVelocity.y * (t - 0.1f) - 0.5f * g * (t - 0.1f) * (t - 0.1f));
                Gizmos.DrawLine(prev, next);
            }
            Gizmos.DrawSphere(lastPredictedPos, 0.18f);
        }
    }
}
