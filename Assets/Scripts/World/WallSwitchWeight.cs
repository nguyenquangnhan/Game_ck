using UnityEngine;

public class WallSwitchWeight : MonoBehaviour
{
    [SerializeField] private Sprite weightSprite;
    [SerializeField] private Vector3 dropPosition;
    [SerializeField] private float cooldown = 3.5f;

    private float nextUseTime;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (sr != null)
            sr.color = Time.time >= nextUseTime ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (Time.time < nextUseTime) return;
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        nextUseTime = Time.time + cooldown;
        DropIronWeight();
    }

    private void DropIronWeight()
    {
        var w = new GameObject("IronWeight");
        w.transform.position = dropPosition;
        w.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

        var wsr = w.AddComponent<SpriteRenderer>();
        wsr.sprite = weightSprite;
        wsr.sortingLayerName = "Player";
        wsr.sortingOrder = 6;

        var rb = w.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3.2f;

        var col = w.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.1f, 0.9f);

        w.AddComponent<FallingWeightImpact>();
    }
}

public class FallingWeightImpact : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject, 4f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var boss = other.GetComponent<PopCatBoss>();
        if (boss != null)
        {
            boss.TakeWeightDamage();
            Destroy(gameObject);
        }
    }
}
