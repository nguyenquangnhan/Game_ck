using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroMenuController : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string firstLevelScene = "level 1";

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject guidePanel;
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private GameObject characterPanel;

    private void Start()
    {
        ShowMainMenu();
    }

    public void OnPlayClicked()
    {
        if (!string.IsNullOrEmpty(firstLevelScene))
        {
            SceneManager.LoadScene(firstLevelScene);
        }
    }

    public void OnGuideClicked()
    {
        OpenSubPanel(guidePanel);
    }

    public void OnLeaderboardClicked()
    {
        OpenSubPanel(leaderboardPanel);
        RefreshLeaderboardUI();
    }

    private void RefreshLeaderboardUI()
    {
        if (leaderboardPanel == null) return;
        var bodyTransform = leaderboardPanel.transform.Find("Body");
        if (bodyTransform != null)
        {
            var bodyTxt = bodyTransform.GetComponent<TextMeshProUGUI>();
            if (bodyTxt != null) bodyTxt.text = SaveManager.FormatLeaderboardText();
        }
    }

    public void OnCharacterClicked()
    {
        OpenSubPanel(characterPanel);
    }

    public void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (titlePanel != null) titlePanel.SetActive(true);
        if (guidePanel != null) guidePanel.SetActive(false);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);
        if (characterPanel != null) characterPanel.SetActive(false);
    }

    public void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OpenSubPanel(GameObject panel)
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (titlePanel != null) titlePanel.SetActive(false);
        if (guidePanel != null) guidePanel.SetActive(panel == guidePanel);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(panel == leaderboardPanel);
        if (characterPanel != null) characterPanel.SetActive(panel == characterPanel);
    }
}
