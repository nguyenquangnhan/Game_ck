using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerSkillsAndHealth : MonoBehaviour
{
    [Header("Cry Puddle Skill (Key J)")]
    [SerializeField] private Sprite puddleSprite;
    [SerializeField] private PhysicsMaterial2D zeroFrictionMat;
    [SerializeField] private float maxTearMeter = 100f;
    [SerializeField] private float tearCost = 35f;
    [SerializeField] private float tearRegenPerSec = 8f;

    [Header("Shield Skill (Key K)")]
    [SerializeField] private Sprite shieldSprite;
    [SerializeField] private float shieldDuration = 2f;
    [SerializeField] private float shieldCooldown = 5f;

    [Header("Health & Anti-Camp")]
    [SerializeField] private float iFrameDuration = 1.5f;
    [SerializeField] private float knockbackForce = 8f;
    [SerializeField] private float antiCampThreshold = 10f;

    public float TearMeter { get; private set; }
    public float MaxTearMeter => maxTearMeter;
    public bool IsShieldActive { get; private set; }
    public float ShieldCooldownRemaining { get; private set; }
    public float IdleTimer { get; private set; }

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private GameObject shieldVisual;
    private bool isInvincible;
    private Vector3 lastPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        TearMeter = maxTearMeter;
        lastPosition = transform.position;
        CreateShieldVisual();
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetCheckpoint(transform.position);
        }
    }

    private void Update()
    {
        // Regen Tear Meter
        TearMeter = Mathf.Min(maxTearMeter, TearMeter + tearRegenPerSec * Time.deltaTime);

        // Shield cooldown
        if (ShieldCooldownRemaining > 0f)
            ShieldCooldownRemaining = Mathf.Max(0f, ShieldCooldownRemaining - Time.deltaTime);

        var kb = Keyboard.current;
        if (kb != null)
        {
            // J: Khóc Ròng (Cry Puddle)
            if (kb.jKey.wasPressedThisFrame && TearMeter >= tearCost)
            {
                CastCryPuddle();
            }

            // K: Khiên Bảo Vệ (Shield 2s, CD 5s)
            if (kb.kKey.wasPressedThisFrame && !IsShieldActive && ShieldCooldownRemaining <= 0f)
            {
                StartCoroutine(ActivateShieldRoutine());
            }
        }

        // Anti-camp: đứng yên liên tục > 10 giây trừ 5 điểm
        if (Vector3.Distance(transform.position, lastPosition) < 0.05f && rb.linearVelocity.magnitude < 0.1f)
        {
            IdleTimer += Time.deltaTime;
            if (IdleTimer >= antiCampThreshold)
            {
                IdleTimer = 0f;
                GameManager.Instance?.AddScore(-5);
            }
        }
        else
        {
            IdleTimer = 0f;
            lastPosition = transform.position;
        }
    }

    public void RefillTears(float amount)
    {
        TearMeter = Mathf.Min(maxTearMeter, TearMeter + amount);
    }

    private void CastCryPuddle()
    {
        TearMeter -= tearCost;
        AudioManager.PlayCry();
        var puddle = new GameObject("CryPuddle");
        puddle.transform.position = new Vector3(transform.position.x, transform.position.y - 0.55f, 0f);
        puddle.transform.localScale = new Vector3(1.6f, 0.9f, 1f);

        var psr = puddle.AddComponent<SpriteRenderer>();
        psr.sprite = puddleSprite;
        psr.sortingLayerName = "Ground";
        psr.sortingOrder = 5;

        var col = puddle.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.4f, 0.45f);
        if (zeroFrictionMat != null) col.sharedMaterial = zeroFrictionMat;

        puddle.AddComponent<CryPuddle>();
    }

    private IEnumerator ActivateShieldRoutine()
    {
        IsShieldActive = true;
        ShieldCooldownRemaining = shieldCooldown;
        AudioManager.PlayShield();
        if (shieldVisual != null) shieldVisual.SetActive(true);

        yield return new WaitForSeconds(shieldDuration);

        IsShieldActive = false;
        if (shieldVisual != null) shieldVisual.SetActive(false);
    }

    public void TakeHit(Vector2 hitSourcePos)
    {
        if (IsShieldActive || isInvincible) return;

        AudioManager.PlayHurt();
        bool dead = GameManager.Instance != null && GameManager.Instance.TakeDamage(1);
        if (dead) return;

        // Knockback
        float pushDir = transform.position.x >= hitSourcePos.x ? 1f : -1f;
        rb.linearVelocity = new Vector2(pushDir * knockbackForce, knockbackForce * 0.7f);

        StartCoroutine(IFrameBlinkRoutine());
    }

    public void FallIntoDeathZone()
    {
        AudioManager.PlayHurt();
        bool dead = GameManager.Instance != null && GameManager.Instance.TakeDamage(1);
        if (dead) return;

        rb.linearVelocity = Vector2.zero;
        if (GameManager.Instance != null)
            transform.position = GameManager.Instance.CurrentCheckpoint;

        StartCoroutine(IFrameBlinkRoutine());
    }

    private IEnumerator IFrameBlinkRoutine()
    {
        isInvincible = true;
        float elapsed = 0f;
        while (elapsed < iFrameDuration)
        {
            if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }
        if (sr != null) sr.enabled = true;
        isInvincible = false;
    }

    private void CreateShieldVisual()
    {
        shieldVisual = new GameObject("ShieldAura");
        shieldVisual.transform.SetParent(transform, false);
        shieldVisual.transform.localPosition = Vector3.zero;
        shieldVisual.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
        var ssr = shieldVisual.AddComponent<SpriteRenderer>();
        ssr.sprite = shieldSprite;
        ssr.sortingLayerName = "Player";
        ssr.sortingOrder = 10;
        shieldVisual.SetActive(false);
    }
}
