using UnityEngine;

public class PepeTurret : MonoBehaviour
{
    [SerializeField] private Sprite tearSprite;
    [SerializeField] private float fireInterval = 2.4f;
    [SerializeField] private float launchSpeedX = -5.5f;
    [SerializeField] private float launchSpeedY = 6.5f;

    private float timer;
    private Transform playerTransform;

    private void Start()
    {
        var p = GameObject.Find("Player");
        if (p != null) playerTransform = p.transform;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= fireInterval)
        {
            timer = 0f;
            FireParabolicTear();
        }
    }

    private void FireParabolicTear()
    {
        var bullet = new GameObject("PepeTear");
        bullet.transform.position = transform.position + new Vector3(0f, 0.3f, 0f);
        bullet.transform.localScale = new Vector3(0.45f, 0.45f, 1f);

        var sr = bullet.AddComponent<SpriteRenderer>();
        sr.sprite = tearSprite;
        sr.sortingLayerName = "Player";
        sr.sortingOrder = 6;

        var rb = bullet.AddComponent<Rigidbody2D>();
        rb.gravityScale = 1.4f;
        float dirX = (playerTransform != null && playerTransform.position.x > transform.position.x) ? Mathf.Abs(launchSpeedX) : -Mathf.Abs(launchSpeedX);
        rb.linearVelocity = new Vector2(dirX, launchSpeedY);

        var col = bullet.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.4f;

        bullet.AddComponent<ProjectileHazard>();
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
}
