using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGoal : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "level 2";
    [SerializeField] private bool requireAllBananas = true;

    private SpriteRenderer sr;
    private bool triggered;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (sr == null || !requireAllBananas) return;
        bool unlocked = BananaCollectible.RemainingInLevel <= 0;
        sr.color = unlocked ? Color.white : new Color(0.65f, 0.65f, 0.7f, 0.65f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        if (requireAllBananas && BananaCollectible.RemainingInLevel > 0)
        {
            GameHUD.ShowNotice($"Cần ăn hết chuối để qua màn! (còn {BananaCollectible.RemainingInLevel} quả)", 2.5f);
            return;
        }

        triggered = true;
        if (!string.IsNullOrEmpty(nextSceneName) && Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
