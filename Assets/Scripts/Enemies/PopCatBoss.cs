using System.Collections;
using UnityEngine;
using TMPro;

public class PopCatBoss : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite closedMouthSprite;
    [SerializeField] private Sprite openMouthSprite;
    [SerializeField] private Sprite fireballSprite;

    [Header("Audio")]
    [SerializeField] private AudioClip popClip;
    [SerializeField] private AudioClip hitClip;

    [Header("Combat")]
    [SerializeField] private int maxHP = 3;
    [SerializeField] private float fireInterval = 2.0f;
    [SerializeField] private float fireballSpeed = 7.2f;

    [Header("UI & Victory")]
    [SerializeField] private TextMeshProUGUI bossHpText;
    [SerializeField] private GameObject appleCatCage;
    [SerializeField] private GameObject victoryPanel;

    public bool IsDefeated => defeated;

    private SpriteRenderer sr;
    private int currentHP;
    private bool defeated;
    private float fireTimer;
    private Vector3 basePos;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        currentHP = maxHP;
        basePos = transform.position;
        if (closedMouthSprite != null && sr != null) sr.sprite = closedMouthSprite;
        UpdateBossUI();
    }

    private void Update()
    {
        if (defeated) return;

        // Subtle rhythmic hover
        float hover = Mathf.Sin(Time.time * 2.4f) * 0.22f;
        transform.position = new Vector3(basePos.x, basePos.y + hover, basePos.z);

        fireTimer += Time.deltaTime;
        if (fireTimer >= fireInterval)
        {
            fireTimer = 0f;
            StartCoroutine(PopAndFireRoutine());
        }
    }

    private IEnumerator PopAndFireRoutine()
    {
        // Rhythmic 2-beat "Pop! Pop!" volley
        for (int burst = 0; burst < 2; burst++)
        {
            if (defeated) yield break;
            if (openMouthSprite != null && sr != null) sr.sprite = openMouthSprite;
            if (popClip != null) AudioSource.PlayClipAtPoint(popClip, transform.position, 0.9f);

            float spreadY = (burst == 0) ? -0.35f : -1.55f;
            SpawnFireball(new Vector2(-fireballSpeed, spreadY));
            if (burst == 1)
                SpawnFireball(new Vector2(-fireballSpeed * 0.92f, 0.45f));

            yield return new WaitForSeconds(0.26f);
            if (!defeated && closedMouthSprite != null && sr != null) sr.sprite = closedMouthSprite;
            yield return new WaitForSeconds(0.28f);
        }
    }

    private void SpawnFireball(Vector2 velocity)
    {
        var fb = new GameObject("PopCatFireball");
        fb.transform.position = transform.position + new Vector3(-1.2f, -0.15f, 0f);
        fb.transform.localScale = new Vector3(0.55f, 0.55f, 1f);

        var fsr = fb.AddComponent<SpriteRenderer>();
        fsr.sprite = fireballSprite;
        fsr.sortingLayerName = "Player";
        fsr.sortingOrder = 7;

        var rb = fb.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = velocity;

        var col = fb.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.38f;

        fb.AddComponent<ProjectileHazard>();
    }

    public void TakeWeightDamage()
    {
        if (defeated) return;
        currentHP = Mathf.Max(0, currentHP - 1);
        GameManager.Instance?.AddScore(50);
        if (hitClip != null) AudioSource.PlayClipAtPoint(hitClip, transform.position, 1.0f);
        UpdateBossUI();
        StartCoroutine(FlashRedRoutine());

        if (currentHP <= 0)
        {
            defeated = true;
            if (appleCatCage != null) appleCatCage.SetActive(false);
            GameHUD.ShowNotice("Boss đã bị hạ! Hãy chạy tới chạm vào Apple Cat để chiến thắng!", 4.5f);
            gameObject.SetActive(false);
        }
    }

    private void UpdateBossUI()
    {
        if (bossHpText == null) return;
        string hearts = "";
        for (int i = 0; i < maxHP; i++)
            hearts += (i < currentHP) ? "♥ " : "♡ ";
        bossHpText.text = currentHP > 0 ? $"BOSS POP CAT: {hearts.Trim()}" : "BOSS POP CAT: ĐÃ BỊ HẠ!";
    }

    private IEnumerator FlashRedRoutine()
    {
        if (sr == null) yield break;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.25f);
        sr.color = Color.white;
    }
}
