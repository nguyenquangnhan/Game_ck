using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public int LastRunScore { get; private set; }
    public int MaxHP { get; } = 3;
    public int CurrentHP { get; private set; } = 3;
    public Vector3 CurrentCheckpoint { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        if (transform.parent == null) DontDestroyOnLoad(gameObject);
        CurrentHP = MaxHP;
    }

    public void SetCheckpoint(Vector3 pos)
    {
        CurrentCheckpoint = pos;
    }

    public void AddScore(int amount)
    {
        Score = Mathf.Max(0, Score + amount);
    }

    public bool TakeDamage(int amount = 1)
    {
        CurrentHP = Mathf.Max(0, CurrentHP - amount);
        if (CurrentHP <= 0)
        {
            TriggerGameOver();
            return true;
        }
        return false;
    }

    public void RecordVictory()
    {
        LastRunScore = Score;
        SaveManager.SaveRunResult(Score, true, "Level 4 (Hoàn thành)");
    }

    public void TriggerGameOver()
    {
        LastRunScore = Score;
        SaveManager.SaveRunResult(Score, false, SceneManager.GetActiveScene().name);

        if (Application.CanStreamedLevelBeLoaded("GameOver"))
        {
            SceneManager.LoadScene("GameOver");
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void ResetStatsForNewRun()
    {
        Score = 0;
        CurrentHP = MaxHP;
    }
}
