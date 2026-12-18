using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameHUD : MonoBehaviour
{
    private static GameHUD activeHud;

    [Header("Left Stats Panel")]
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bananaText;

    [Header("Right Skills Panel")]
    [SerializeField] private TextMeshProUGUI skillsText;
    [SerializeField] private Image tearBarFill;
    [SerializeField] private TextMeshProUGUI tearValueText;
    [SerializeField] private Image shieldBarFill;
    [SerializeField] private TextMeshProUGUI shieldStatusText;

    [Header("References")]
    [SerializeField] private PlayerSkillsAndHealth playerSkills;

    private TextMeshProUGUI noticeText;
    private float noticeTimer;

    private void Awake()
    {
        activeHud = this;
    }

    private void Start()
    {
        if (playerSkills == null)
        {
            var p = GameObject.Find("Player");
            if (p != null) playerSkills = p.GetComponent<PlayerSkillsAndHealth>();
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null)
        {
            if (hpText != null)
            {
                string hearts = "";
                for (int i = 0; i < GameManager.Instance.MaxHP; i++)
                {
                    hearts += (i < GameManager.Instance.CurrentHP)
                        ? "<color=#FF5A6E>♥</color> "
                        : "<color=#5A6275>♡</color> ";
                }
                hpText.text = hearts.Trim();
            }

            if (scoreText != null)
            {
                scoreText.text = $"ĐIỂM  <color=#FFF3B0>{GameManager.Instance.Score}</color>";
            }

            if (bananaText != null)
            {
                if (BananaCollectible.TotalInLevel > 0)
                {
                    bool allDone = BananaCollectible.RemainingInLevel <= 0;
                    string col = allDone ? "#52F29D" : "#FFE066";
                    bananaText.text = $"<color={col}>{BananaCollectible.CollectedInLevel}/{BananaCollectible.TotalInLevel}</color>";
                }
                else
                {
                    bananaText.text = "—";
                }
            }
        }

        if (playerSkills != null)
        {
            float tearRatio = Mathf.Clamp01(playerSkills.TearMeter / Mathf.Max(1f, playerSkills.MaxTearMeter));
            if (tearBarFill != null)
            {
                tearBarFill.fillAmount = tearRatio;
                tearBarFill.color = tearRatio >= 0.35f
                    ? new Color(0.24f, 0.85f, 1f, 1f)
                    : new Color(0.45f, 0.56f, 0.72f, 1f);
            }
            if (tearValueText != null)
                tearValueText.text = $"{Mathf.RoundToInt(playerSkills.TearMeter)}%";

            if (shieldBarFill != null)
            {
                if (playerSkills.IsShieldActive)
                {
                    shieldBarFill.fillAmount = 1f;
                    shieldBarFill.color = new Color(1f, 0.86f, 0.30f, 1f);
                }
                else if (playerSkills.ShieldCooldownRemaining > 0f)
                {
                    shieldBarFill.fillAmount = Mathf.Clamp01(1f - (playerSkills.ShieldCooldownRemaining / 5f));
                    shieldBarFill.color = new Color(0.48f, 0.60f, 0.86f, 1f);
                }
                else
                {
                    shieldBarFill.fillAmount = 1f;
                    shieldBarFill.color = new Color(0.24f, 0.88f, 0.56f, 1f);
                }
            }

            if (shieldStatusText != null)
            {
                shieldStatusText.text = playerSkills.IsShieldActive
                    ? "<color=#FFE066>ĐANG BẬT!</color>"
                    : (playerSkills.ShieldCooldownRemaining > 0f
                        ? $"<color=#A8B8D8>Hồi {playerSkills.ShieldCooldownRemaining:0.0}s</color>"
                        : "<color=#5CF2A4>Sẵn sàng</color>");
            }

            if (skillsText != null)
            {
                string shieldState = playerSkills.IsShieldActive
                    ? "ĐANG BẬT!"
                    : (playerSkills.ShieldCooldownRemaining > 0f ? $"Hồi {playerSkills.ShieldCooldownRemaining:0.0}s" : "Sẵn sàng");
                skillsText.text = $"[J] Nước Mắt: {Mathf.RoundToInt(playerSkills.TearMeter)}/100   |   [K] Khiên: {shieldState}";
            }
        }

        if (noticeText != null && noticeTimer > 0f)
        {
            noticeTimer -= Time.deltaTime;
            if (noticeTimer <= 0f) noticeText.gameObject.SetActive(false);
        }
    }

    public static void ShowNotice(string message, float duration = 2.5f)
    {
        if (activeHud == null) return;
        activeHud.DisplayNotice(message, duration);
    }

    private void DisplayNotice(string message, float duration)
    {
        if (noticeText == null)
        {
            var go = new GameObject("GoalNotice");
            go.transform.SetParent(transform, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -124f);
            rt.sizeDelta = new Vector2(820f, 64f);

            noticeText = go.AddComponent<TextMeshProUGUI>();
            if (scoreText != null) noticeText.font = scoreText.font;
            noticeText.fontSize = 30f;
            noticeText.color = new Color(1f, 0.92f, 0.45f, 1f);
            noticeText.alignment = TextAlignmentOptions.Center;
            noticeText.raycastTarget = false;

            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.75f);
            sh.effectDistance = new Vector2(0f, -3f);
        }

        noticeText.text = message;
        noticeText.gameObject.SetActive(true);
        noticeTimer = duration;
    }
}
