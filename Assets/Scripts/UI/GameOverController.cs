using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    private void Start()
    {
        // On GameOver scene, show run score & saved High Score automatically
        if (SceneManager.GetActiveScene().name == "GameOver")
        {
            var subObj = GameObject.Find("GameOverCard/Subtitle");
            if (subObj != null)
            {
                var tmp = subObj.GetComponent<TextMeshProUGUI>();
                if (tmp != null)
                {
                    int runScore = GameManager.Instance != null ? GameManager.Instance.LastRunScore : 0;
                    int best = SaveManager.LoadData().highScore;
                    tmp.text = $"Banana Cat đã mất hết 3 trái tim...\n<color=#FFE066>Điểm lượt này: {runScore}</color>   •   <color=#5CF2A4>Kỷ lục cao nhất: {best}</color>";
                }
            }
        }
    }

    public void RetryGame()
    {
        GameManager.Instance?.ResetStatsForNewRun();
        SceneManager.LoadScene("level 1");
    }

    public void ReturnToMenu()
    {
        GameManager.Instance?.ResetStatsForNewRun();
        SceneManager.LoadScene("Introduction");
    }
}
