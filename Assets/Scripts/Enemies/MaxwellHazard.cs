using UnityEngine;

public class MaxwellHazard : MonoBehaviour
{
    [SerializeField] private float patrolDistance = 2.5f;
    [SerializeField] private float moveSpeed = 1.8f;
    [SerializeField] private float spinSpeed = 180f;
    [SerializeField] private Sprite[] spinFrames;
    [SerializeField] private float frameRate = 12f;

    private Vector3 startPos;
    private int dir = 1;
    private SpriteRenderer sr;
    private float animTimer;
    private int frameIndex;

    private void Start()
    {
        startPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        transform.position += new Vector3(dir * moveSpeed * Time.deltaTime, 0f, 0f);
        if (transform.position.x >= startPos.x + patrolDistance) dir = -1;
        else if (transform.position.x <= startPos.x - patrolDistance) dir = 1;

        if (spinFrames != null && spinFrames.Length > 0 && sr != null)
        {
            animTimer += Time.deltaTime;
            if (animTimer >= 1f / Mathf.Max(1f, frameRate))
            {
                animTimer = 0f;
                frameIndex = (frameIndex + 1) % spinFrames.Length;
                sr.sprite = spinFrames[frameIndex];
            }
        }
        else
        {
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerSkillsAndHealth>();
        if (player != null)
        {
            player.TakeHit(transform.position);
        }
    }
}
