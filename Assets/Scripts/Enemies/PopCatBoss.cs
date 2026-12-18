using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// Adaptive Boss AI (Decision Tree theo Phase & thói quen bật Khiên của người chơi) cho Boss Pop Cat.
/// - Phase 1 (3 HP): Bắn nhắm mục tiêu 2 nhịp Pop!
/// - Phase 2 (2 HP): Bắn quạt 3 tia (Fan Spread) + tăng nhịp độ.
/// - Phase 3 (1 HP - Enrage): Quạt 3 tia tốc độ cao + Mưa Cầu Lửa từ trần đấu trường.
/// - Shield-Bait AI: Nếu phát hiện người chơi bật Khiên (K), Boss chủ động nhử nhịp lệch để đánh lừa Khiên.
/// </summary>
public class PopCatBoss : MonoBehaviour
{
    public enum BossPhase { Phase1_Normal, Phase2_Spread, Phase3_Enrage }

    [Header("Sprites")]
    [SerializeField] private Sprite closedMouthSprite;
    [SerializeField] private Sprite openMouthSprite;
    [SerializeField] private Sprite fireballSprite;

    [Header("Audio")]
    [SerializeField] private AudioClip popClip;
    [SerializeField] private AudioClip hitClip;

    [Header("Combat & Adaptive AI")]
    [SerializeField] private int maxHP = 3;
    [SerializeField] private float fireInterval = 2.1f;
    [SerializeField] private float fireballSpeed = 7.2f;
    [SerializeField] private float arenaActivationRange = 18f;

    [Header("UI & Victory")]
    [SerializeField] private TextMeshProUGUI bossHpText;
    [SerializeField] private GameObject appleCatCage;
    [SerializeField] private GameObject victoryPanel;

    public bool IsDefeated => defeated;
    public BossPhase CurrentPhase => currentHP >= 3 ? BossPhase.Phase1_Normal :
                                     currentHP == 2 ? BossPhase.Phase2_Spread : BossPhase.Phase3_Enrage;

    private SpriteRenderer sr;
    private Transform playerTransform;
    private PlayerSkillsAndHealth playerSkills;
    private int currentHP;
    private bool defeated;
    private bool isAttacking;
    private float fireTimer;
    private Vector3 basePos;
    private int shieldCounterUses;
    private int attackIndex;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        currentHP = maxHP;
        basePos = transform.position;
        if (closedMouthSprite != null && sr != null) sr.sprite = closedMouthSprite;
        UpdateBossUI();
    }

    private void Start()
    {
        var p = GameObject.Find("Player");
        if (p != null)
        {
            playerTransform = p.transform;
            playerSkills = p.GetComponent<PlayerSkillsAndHealth>();
        }
    }

    private void Update()
    {
        if (defeated) return;

        float hoverSpeed = CurrentPhase == BossPhase.Phase3_Enrage ? 4.2f : 2.4f;
        float hover = Mathf.Sin(Time.time * hoverSpeed) * 0.24f;
        transform.position = new Vector3(basePos.x, basePos.y + hover, basePos.z);

        // Only attack when Player enters Boss Arena range
        if (playerTransform != null && Vector2.Distance(transform.position, playerTransform.position) > arenaActivationRange)
            return;

        if (isAttacking) return;

        float interval = CurrentPhase == BossPhase.Phase1_Normal ? fireInterval :
                         CurrentPhase == BossPhase.Phase2_Spread ? fireInterval * 0.82f : fireInterval * 0.68f;

        fireTimer += Time.deltaTime;
        if (fireTimer >= interval)
        {
            fireTimer = 0f;
            StartCoroutine(ExecuteAdaptiveAttack());
        }
    }

    private IEnumerator ExecuteAdaptiveAttack()
    {
        isAttacking = true;
        attackIndex++;

        // Decision Tree Branch 1: Shield-Bait Counter AI
        if (playerSkills != null && playerSkills.IsShieldActive)
        {
            shieldCounterUses++;
            yield return StartCoroutine(ShieldBaitRoutine());
            isAttacking = false;
            yield break;
        }

        // Decision Tree Branch 2: Phase-based Strategy
        switch (CurrentPhase)
        {
            case BossPhase.Phase1_Normal:
                yield return StartCoroutine(AimedDoublePopRoutine());
                break;

            case BossPhase.Phase2_Spread:
                if (attackIndex % 2 == 0) yield return StartCoroutine(FanSpreadVolleyRoutine(fireballSpeed * 1.05f));
                else yield return StartCoroutine(AimedDoublePopRoutine());
                break;

            case BossPhase.Phase3_Enrage:
                if (attackIndex % 2 == 0) yield return StartCoroutine(MeteorRainRoutine());
                else yield return StartCoroutine(FanSpreadVolleyRoutine(fireballSpeed * 1.18f));
                break;
        }

        isAttacking = false;
    }

    private IEnumerator AimedDoublePopRoutine()
    {
        for (int burst = 0; burst < 2; burst++)
        {
            if (defeated) yield break;
            OpenMouth();

            Vector2 dir = GetDirectionToPlayer();
            SpawnFireball(dir * fireballSpeed);

            yield return new WaitForSeconds(0.24f);
            CloseMouth();
            yield return new WaitForSeconds(0.26f);
        }
    }

    private IEnumerator ShieldBaitRoutine()
    {
        // Fire 1 bait shot, pause briefly while player's 2s shield drains, then punish with aimed spread!
        OpenMouth();
        SpawnFireball(GetDirectionToPlayer() * (fireballSpeed * 0.85f));
        yield return new WaitForSeconds(0.22f);
        CloseMouth();

        yield return new WaitForSeconds(1.1f);
        if (defeated) yield break;

        yield return StartCoroutine(FanSpreadVolleyRoutine(fireballSpeed * 1.1f));
    }

    private IEnumerator FanSpreadVolleyRoutine(float speed)
    {
        OpenMouth();
        Vector2 baseDir = GetDirectionToPlayer();
        float[] angles = { -16f, 0f, 16f };
        foreach (float deg in angles)
        {
            Vector2 rotated = Quaternion.Euler(0f, 0f, deg) * baseDir;
            SpawnFireball(rotated.normalized * speed);
        }
        yield return new WaitForSeconds(0.32f);
        CloseMouth();
    }

    private IEnumerator MeteorRainRoutine()
    {
        OpenMouth();
        // Summon 3 falling fireballs across the arena floor
        float centerX = playerTransform != null ? playerTransform.position.x : transform.position.x - 5f;
        float[] offsets = { -2.4f, 0f, 2.4f };
        foreach (float dx in offsets)
        {
            Vector3 skyPos = new Vector3(centerX + dx, transform.position.y + 5.8f, 0f);
            SpawnFireballAt(skyPos, new Vector2(0f, -fireballSpeed * 0.9f));
        }
        yield return new WaitForSeconds(0.35f);
        CloseMouth();
    }

    private Vector2 GetDirectionToPlayer()
    {
        if (playerTransform == null) return Vector2.left;
        Vector2 origin = transform.position + new Vector3(-1.1f, -0.15f, 0f);
        Vector2 dir = ((Vector2)playerTransform.position - origin).normalized;
        if (dir.x > -0.25f) dir.x = -0.25f;
        return dir.normalized;
    }

    private void OpenMouth()
    {
        if (openMouthSprite != null && sr != null) sr.sprite = openMouthSprite;
        if (popClip != null) AudioSource.PlayClipAtPoint(popClip, transform.position, 0.9f);
        else AudioManager.PlaySwitch();
    }

    private void CloseMouth()
    {
        if (!defeated && closedMouthSprite != null && sr != null) sr.sprite = closedMouthSprite;
    }

    private void SpawnFireball(Vector2 velocity)
    {
        SpawnFireballAt(transform.position + new Vector3(-1.2f, -0.15f, 0f), velocity);
    }

    private void SpawnFireballAt(Vector3 pos, Vector2 velocity)
    {
        var fb = new GameObject("PopCatFireball");
        fb.transform.position = pos;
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
        else AudioManager.PlayEnemyDefeat();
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

        string phaseTag = CurrentPhase == BossPhase.Phase3_Enrage ? " [ENRAGE]" :
                          CurrentPhase == BossPhase.Phase2_Spread ? " [P2]" : "";
        bossHpText.text = currentHP > 0 ? $"BOSS POP CAT{phaseTag}: {hearts.Trim()}" : "BOSS POP CAT: ĐÃ BỊ HẠ!";
    }

    private IEnumerator FlashRedRoutine()
    {
        if (sr == null) yield break;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.25f);
        sr.color = CurrentPhase == BossPhase.Phase3_Enrage ? new Color(1f, 0.72f, 0.65f, 1f) : Color.white;
    }
}
