using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerSkillsAndHealth>();
        if (player != null)
        {
            player.FallIntoDeathZone();
            return;
        }

        // Enemies falling into Death Zone grant +50 Score!
        var cheems = other.GetComponent<CheemsChaser>();
        if (cheems != null)
        {
            GameManager.Instance?.AddScore(50);
            Destroy(other.gameObject);
        }
    }
}
