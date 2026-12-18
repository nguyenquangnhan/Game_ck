using UnityEngine;
using UnityEngine.InputSystem;

public class LadderClimb : MonoBehaviour
{
    [SerializeField] private float climbSpeed = 5.5f;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        var rb = other.GetComponent<Rigidbody2D>();
        var kb = Keyboard.current;
        if (rb == null || kb == null) return;

        float v = 0f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v = 1f;
        else if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v = -1f;

        if (Mathf.Abs(v) > 0.01f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, v * climbSpeed);
        }
    }
}
