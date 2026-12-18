using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDustEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem dustParticles;
    private Rigidbody2D rb;
    private float prevVelY;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (dustParticles == null) return;

        float velY = rb.linearVelocity.y;
        // Emit puff on jump launch or landing impact
        bool launched = prevVelY <= 0.5f && velY > 6f;
        bool landed = prevVelY < -6f && Mathf.Abs(velY) < 0.5f;

        if (launched || landed)
        {
            dustParticles.Emit(launched ? 8 : 10);
        }
        prevVelY = velY;
    }
}
