using UnityEngine;

public class CryPuddle : MonoBehaviour
{
    [SerializeField] private float lifetime = 6f;
    [SerializeField] private float slideImpulse = 14f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var cheems = other.GetComponent<CheemsChaser>();
        if (cheems != null)
        {
            cheems.TriggerSlip(slideImpulse);
        }
    }
}
