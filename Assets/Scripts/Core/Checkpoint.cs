using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Color inactiveColor = new Color(0.85f, 0.85f, 0.9f, 0.85f);
    [SerializeField] private Color activeColor = new Color(0.28f, 1f, 0.62f, 1f);
    [SerializeField] private Vector3[] randomCorners;

    private SpriteRenderer sr;
    private bool activated;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = inactiveColor;
    }

    private void Start()
    {
        if (randomCorners != null && randomCorners.Length > 0)
        {
            transform.position = randomCorners[Random.Range(0, randomCorners.Length)];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;
        if (other.GetComponent<PlayerSkillsAndHealth>() == null && other.GetComponent<PlayerController>() == null) return;

        activated = true;
        AudioManager.PlaySwitch();
        if (sr != null) sr.color = activeColor;
        GameManager.Instance?.SetCheckpoint(transform.position + new Vector3(0f, 0.6f, 0f));
    }
}
