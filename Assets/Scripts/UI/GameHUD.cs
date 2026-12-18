using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    private static GameHUD activeHud;

    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI skillsText;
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
                    hearts += (i < GameManager.Instance.CurrentHP) ? "♥ " : "♡ ";
                hpText.text = $"HP: {hearts.Trim()}";
            }
            if (scoreText != null)
            {
                if (BananaCollectible.TotalInLevel > 0)
                    scoreText.text = $"ĐIỂM: {GameManager.Instance.Score} • {BananaCollectible.CollectedInLevel}/{BananaCollectible.TotalInLevel}";
                else
                    scoreText.text = $"ĐIỂM: {GameManager.Instance.Score}";
            }
        }

        if (playerSkills != null && skillsText != null)
        {
            string shieldState = playerSkills.IsShieldActive
                ? "ĐANG BẬT!"
                : (playerSkills.ShieldCooldownRemaining > 0f ? $"Hồi {playerSkills.ShieldCooldownRemaining:0.0}s" : "Sẵn sàng");
            skillsText.text = $"[J] Nước Mắt: {Mathf.RoundToInt(playerSkills.TearMeter)}/100   |   [K] Khiên: {shieldState}";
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
            rt.anchoredPosition = new Vector2(0f, -110f);
            rt.sizeDelta = new Vector2(760f, 64f);

            noticeText = go.AddComponent<TextMeshProUGUI>();
            if (scoreText != null) noticeText.font = scoreText.font;
            noticeText.fontSize = 30f;
            noticeText.color = new Color(1f, 0.92f, 0.45f, 1f);
            noticeText.alignment = TextAlignmentOptions.Center;
            noticeText.raycastTarget = false;
        }

        noticeText.text = message;
        noticeText.gameObject.SetActive(true);
        noticeTimer = duration;
    }
}
