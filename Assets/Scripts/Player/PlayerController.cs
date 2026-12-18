using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Jump Settings")]
    [SerializeField] private float JumpForce = 15f;
    [SerializeField] private int maxJumps = 2; // Double Jump
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;

    [Header("Jump Game Feel")]
    [Tooltip("Khoảng thời gian người chơi vẫn có thể nhảy sau khi vừa rời khỏi mặt đất")]
    [SerializeField] private float coyoteTime = 0.15f;
    [Tooltip("Lưu tạm nút nhảy nếu người chơi bấm trước khi chạm đất một khoảng ngắn")]
    [SerializeField] private float jumpBufferTime = 0.15f;
    [Tooltip("Hệ số giảm vận tốc khi nhả nút nhảy sớm (tạo cảm giác nhảy ngắn/cao)")]
    [Range(0f, 1f)]
    [SerializeField] private float jumpCutMultiplier = 0.5f;

    // Components
    private Rigidbody2D rb;
    private Animator animator;

    // State Variables
    private bool isGrounded;
    private int jumpsRemaining;
    private float horizontalInput;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    public float FacingDirection { get; private set; } = 1f;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // 1. Nhận input di chuyển (New Input System)
        horizontalInput = ReadHorizontalInput();

        // 2. Kiểm tra mặt đất trước tiên
        CheckGrounded();

        // 3. Xử lý thời gian Coyote Time & Jump Buffer
        HandleJumpTimers();

        // 4. Xử lý logic nhảy
        HandleJump();

        // 5. Cập nhật xoay hướng nhân vật & Animation
        HandleFacingDirection();
        UpdateAnimation();
    }

    private float ReadHorizontalInput()
    {
        float x = 0f;
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
        }
        var gp = Gamepad.current;
        if (x == 0f && gp != null)
        {
            float stick = gp.leftStick.x.ReadValue();
            if (Mathf.Abs(stick) > 0.2f) x = Mathf.Sign(stick);
            else if (gp.dpad.left.isPressed) x = -1f;
            else if (gp.dpad.right.isPressed) x = 1f;
        }
        return x;
    }

    private bool WasJumpPressed()
    {
        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame))
            return true;
        var gp = Gamepad.current;
        return gp != null && gp.buttonSouth.wasPressedThisFrame;
    }

    private bool WasJumpReleased()
    {
        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasReleasedThisFrame || kb.wKey.wasReleasedThisFrame || kb.upArrowKey.wasReleasedThisFrame))
            return true;
        var gp = Gamepad.current;
        return gp != null && gp.buttonSouth.wasReleasedThisFrame;
    }

    private void FixedUpdate()
    {
        // Xử lý vận tốc di chuyển trong FixedUpdate để đảm bảo vật lý mượt mà
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private void CheckGrounded()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }
        else
        {
            isGrounded = false;
        }
    }

    private void HandleJumpTimers()
    {
        // Coyote Time: nếu đang ở trên đất thì reset bộ đếm & số lần nhảy đúp
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            jumpsRemaining = maxJumps;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // Jump Buffer: khi người chơi bấm Space/Jump, kích hoạt bộ đếm lưu lệnh nhảy
        if (WasJumpPressed())
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    private void HandleJump()
    {
        // Nhảy lần 1 (có Coyote Time) hoặc Nhảy đúp trên không (Double Jump)
        if (jumpBufferCounter > 0f && (coyoteTimeCounter > 0f || jumpsRemaining > 0))
        {
            bool usedGroundJump = coyoteTimeCounter > 0f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpForce);
            AudioManager.PlayJump(!usedGroundJump);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
            jumpsRemaining = usedGroundJump ? Mathf.Max(0, maxJumps - 1) : Mathf.Max(0, jumpsRemaining - 1);
        }

        // Variable Jump: khi nhả nút nhảy sớm khi nhân vật đang bay lên, giảm vận tốc Y để nhảy thấp hơn
        if (WasJumpReleased() && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }
    }

    private void HandleFacingDirection()
    {
        if (horizontalInput > 0)
        {
            FacingDirection = 1f;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (horizontalInput < 0)
        {
            FacingDirection = -1f;
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;

        bool isRunning = Mathf.Abs(horizontalInput) > 0.01f;
        bool isJumping = !isGrounded;

        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isJumping", isJumping);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
