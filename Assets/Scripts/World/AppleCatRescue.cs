using UnityEngine;

public class AppleCatRescue : MonoBehaviour
{
    [SerializeField] private PopCatBoss boss;
    [SerializeField] private GameObject victoryPanel;

    private bool rescued;
    private Vector3 basePos;

    private void Start()
    {
        basePos = transform.position;
    }

    private void Update()
    {
        // Gentle happy bounce once Boss is defeated and cage is open
        if (boss == null || boss.IsDefeated)
        {
            float hop = Mathf.Abs(Mathf.Sin(Time.time * 4.5f)) * 0.22f;
            transform.position = new Vector3(basePos.x, basePos.y + hop, basePos.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (rescued) return;
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        if (boss != null && !boss.IsDefeated)
        {
            GameHUD.ShowNotice("Hãy đánh bại Boss Pop Cat để mở lồng giải cứu Apple Cat!", 2.5f);
            return;
        }

        rescued = true;
        AudioManager.PlayVictory();
        GameManager.Instance?.AddScore(100);
        GameManager.Instance?.RecordVictory();
        if (victoryPanel != null) victoryPanel.SetActive(true);
    }
}
