using UnityEngine;

public class SpikeHazard : MonoBehaviour
{
    [SerializeField] private Vector3 respawnPoint = new Vector3(2.5f, 3.0f, 0f);

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Cheems slipping into spikes grants +50 Score!
        var cheems = other.GetComponent<CheemsChaser>();
        if (cheems != null)
        {
            GameManager.Instance?.AddScore(50);
            Destroy(other.gameObject);
            return;
        }

        var skills = other.GetComponent<PlayerSkillsAndHealth>();
        if (skills != null)
        {
            skills.TakeHit(transform.position);
            return;
        }

        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;
        var rb = other.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;
        other.transform.position = respawnPoint;
    }
}
