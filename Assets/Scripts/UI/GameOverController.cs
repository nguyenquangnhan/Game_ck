using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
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
