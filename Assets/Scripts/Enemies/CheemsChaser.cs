using UnityEngine;

/// <summary>
/// AI Chó Cheems ứng dụng Finite State Machine (FSM 5 trạng thái)
/// kết hợp Raycast Line-of-Sight (tầm nhìn không xuyên tường).
/// Trạng thái: Patrol -> Alert -> Chase -> Search -> Slip.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class CheemsChaser : MonoBehaviour
{
    public enum AIState
    {
        Patrol,
        Alert,
        Chase,
        Search,
        Slip
    }

    [Header("Movement & Patrol")]
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private float patrolSpeed = 2.0f;
    [SerializeField] private float chaseSpeed = 5.4f;
    [SerializeField] private float searchSpeed = 3.2f;

    [Header("AI Perception (Raycast Vision)")]
    [SerializeField] private float detectionRange = 8.0f;
    [SerializeField] private float verticalSightTolerance = 3.5f;
    [SerializeField] private float alertDuration = 0.3f;
    [SerializeField] private float searchDuration = 2.2f;
    [SerializeField] private LayerMask obstacleMask = 1 << 6; // Ground layer

    public AIState CurrentState { get; private set; } = AIState.Patrol;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Transform playerTransform;
    private Vector3 startPos;
    private Vector3 lastKnownPlayerPos;
    private int dir = 1;
    private float stateTimer;
    private Color baseColor = Color.white;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) baseColor = sr.color;
        startPos = transform.position;
    }

    private void Start()
    {
        var p = GameObject.Find("Player");
        if (p != null) playerTransform = p.transform;
    }

    private void FixedUpdate()
    {
        bool seesPlayer = CanSeePlayer();

        switch (CurrentState)
        {
            case AIState.Slip:
                UpdateSlipState();
                break;

            case AIState.Patrol:
                if (seesPlayer)
                {
                    EnterState(AIState.Alert, alertDuration);
                    break;
                }
                UpdatePatrolState();
                break;

            case AIState.Alert:
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                FaceTowards(lastKnownPlayerPos.x);
                stateTimer -= Time.fixedDeltaTime;
                if (stateTimer <= 0f)
                {
                    EnterState(seesPlayer ? AIState.Chase : AIState.Search, searchDuration);
                }
                break;

            case AIState.Chase:
                if (seesPlayer)
                {
                    lastKnownPlayerPos = playerTransform.position;
                    FaceTowards(lastKnownPlayerPos.x);
                    rb.linearVelocity = new Vector2(dir * chaseSpeed, rb.linearVelocity.y);
                }
                else
                {
                    EnterState(AIState.Search, searchDuration);
                }
                break;

            case AIState.Search:
                if (seesPlayer)
                {
                    EnterState(AIState.Chase, 0f);
                    break;
                }
                UpdateSearchState();
                break;
        }

        if (sr != null) sr.flipX = dir > 0;
    }

    private bool CanSeePlayer()
    {
        if (playerTransform == null) return false;
        Vector2 origin = (Vector2)transform.position + new Vector2(0f, 0.25f);
        Vector2 target = (Vector2)playerTransform.position + new Vector2(0f, 0.25f);
        Vector2 diff = target - origin;

        if (Mathf.Abs(diff.x) > detectionRange || Mathf.Abs(diff.y) > verticalSightTolerance)
            return false;

        // Raycast obstacle check: cannot see through solid Ground walls
        RaycastHit2D wallHit = Physics2D.Linecast(origin, target, obstacleMask);
        if (wallHit.collider != null)
            return false;

        lastKnownPlayerPos = playerTransform.position;
        return true;
    }

    private void UpdatePatrolState()
    {
        if (transform.position.x >= startPos.x + patrolDistance) dir = -1;
        else if (transform.position.x <= startPos.x - patrolDistance) dir = 1;
        rb.linearVelocity = new Vector2(dir * patrolSpeed, rb.linearVelocity.y);
    }

    private void UpdateSearchState()
    {
        stateTimer -= Time.fixedDeltaTime;
        float dx = lastKnownPlayerPos.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.45f)
        {
            dir = dx >= 0f ? 1 : -1;
            rb.linearVelocity = new Vector2(dir * searchSpeed, rb.linearVelocity.y);
        }
        else
        {
            // Reached last known position: scan left/right briefly
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (Mathf.FloorToInt(stateTimer * 3f) % 2 == 0) dir = 1;
            else dir = -1;
        }

        if (stateTimer <= 0f)
        {
            EnterState(AIState.Patrol, 0f);
        }
    }

    private void UpdateSlipState()
    {
        stateTimer -= Time.fixedDeltaTime;
        transform.Rotate(0f, 0f, -360f * Time.fixedDeltaTime);
        if (stateTimer <= 0f)
        {
            transform.rotation = Quaternion.identity;
            EnterState(AIState.Patrol, 0f);
        }
    }

    private void EnterState(AIState next, float duration)
    {
        CurrentState = next;
        stateTimer = duration;
        if (sr == null) return;

        switch (next)
        {
            case AIState.Alert:
                sr.color = new Color(1f, 0.85f, 0.35f, 1f);
                break;
            case AIState.Chase:
                sr.color = new Color(1f, 0.62f, 0.62f, 1f);
                break;
            case AIState.Search:
                sr.color = new Color(0.75f, 0.9f, 1f, 1f);
                break;
            default:
                sr.color = baseColor;
                break;
        }
    }

    private void FaceTowards(float targetX)
    {
        dir = targetX >= transform.position.x ? 1 : -1;
    }

    public void TriggerSlip(float slideImpulse)
    {
        EnterState(AIState.Slip, 2.2f);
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
        if (CurrentState == AIState.Slip) return;
        var player = target.GetComponent<PlayerSkillsAndHealth>();
        if (player != null)
        {
            player.TakeHit(transform.position);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = CurrentState == AIState.Chase ? Color.red :
                       CurrentState == AIState.Alert || CurrentState == AIState.Search ? Color.yellow : Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        if (CurrentState == AIState.Chase || CurrentState == AIState.Search)
        {
            Gizmos.DrawLine(transform.position, lastKnownPlayerPos);
            Gizmos.DrawSphere(lastKnownPlayerPos, 0.2f);
        }
    }
}
