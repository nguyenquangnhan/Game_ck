using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CheemsChaser : MonoBehaviour
{
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private float patrolSpeed = 2.0f;
    [SerializeField] private float chaseSpeed = 5.4f;
    [SerializeField] private float detectionRange = 7.5f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Transform playerTransform;
    private Vector3 startPos;
    private int dir = 1;
    private bool isSlipping;
    private float slipTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.position;
    }

    private void Start()
    {
        var p = GameObject.Find("Player");
        if (p != null) playerTransform = p.transform;
    }

    private void FixedUpdate()
    {
        if (isSlipping)
        {
            slipTimer -= Time.fixedDeltaTime;
            transform.Rotate(0f, 0f, -360f * Time.fixedDeltaTime);
            if (slipTimer <= 0f)
            {
                isSlipping = false;
                transform.rotation = Quaternion.identity;
            }
            return;
        }

        bool chasing = false;
        if (playerTransform != null)
        {
            float dx = playerTransform.position.x - transform.position.x;
            float dy = Mathf.Abs(playerTransform.position.y - transform.position.y);
            if (Mathf.Abs(dx) <= detectionRange && dy <= 3.5f)
            {
                chasing = true;
                dir = dx >= 0 ? 1 : -1;
            }
        }

        if (!chasing)
        {
            if (transform.position.x >= startPos.x + patrolDistance) dir = -1;
            else if (transform.position.x <= startPos.x - patrolDistance) dir = 1;
        }

        float speed = chasing ? chaseSpeed : patrolSpeed;
        rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
        if (sr != null) sr.flipX = dir > 0;
    }

    public void TriggerSlip(float slideImpulse)
    {
        isSlipping = true;
        slipTimer = 2.2f;
        rb.linearVelocity = new Vector2(dir * slideImpulse, 2.5f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandlePlayerContact(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandlePlayerContact(other.gameObject);
    }

    private void HandlePlayerContact(GameObject target)
    {
        if (isSlipping) return;
        var player = target.GetComponent<PlayerSkillsAndHealth>();
        if (player != null)
        {
            player.TakeHit(transform.position);
        }
    }
}
