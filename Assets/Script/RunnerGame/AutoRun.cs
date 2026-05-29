using UnityEngine;
using UnityEngine.InputSystem;

public class AutoRun : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 8f;

    [Header("Input Setup")]
    public InputActionReference jumpAction;
    public InputActionReference slideAction;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    private bool isGrounded;

    [Header("Slide Settings")]
    public CapsuleCollider2D playerCollider;
    public Vector2 slideSize = new Vector2(0f, -0.23f);
    public Vector2 slideOffset = new Vector2(1.37f, 0.485f);
    private Vector2 originalSize;
    private Vector2 originalOffset;
    private bool isSliding = false;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (playerCollider != null)
        {
            originalSize = playerCollider.size;
            originalOffset = playerCollider.offset;
        }
    }

    private void OnEnable()
    {
        if (jumpAction != null && jumpAction.action != null)
        {
            jumpAction.action.Enable();
            jumpAction.action.performed += OnJumpPerformed;
        }

        if (slideAction != null && slideAction.action != null)
        {
            slideAction.action.Enable();
            slideAction.action.started += OnSlideStarted;
            slideAction.action.canceled += OnSlideCanceled;
        }
    }

    private void OnDisable()
    {
        if (jumpAction != null && jumpAction.action != null)
        {
            jumpAction.action.performed -= OnJumpPerformed;
            jumpAction.action.Disable();
        }

        if (slideAction != null && slideAction.action != null)
        {
            slideAction.action.started -= OnSlideStarted;
            slideAction.action.canceled -= OnSlideCanceled;
            slideAction.action.Disable();
        }
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx) => Jump();
    private void OnSlideStarted(InputAction.CallbackContext ctx) => Slide();
    private void OnSlideCanceled(InputAction.CallbackContext ctx) => StopSlide();

    public void PressJump() => Jump();
    public void PressSlide() => Slide();
    public void PressStopSlide() => StopSlide();

    void Update()
    {
        // 💥 เปลี่ยนมาเช็คสถานะว่าเกมหยุดทำงานอยู่ไหม ผ่าน RunnerGameManager (แกนสมองฉากวิ่ง)
        if (RunnerGameManager.instance == null || Time.timeScale == 0f)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (anim != null) anim.SetBool("isGrounded", isGrounded);

        // วิ่งไปข้างหน้าอัตโนมัติ
        rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
    }

    void Jump()
    {
        if (isGrounded && !isSliding)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (anim != null) anim.SetTrigger("jump");
        }
    }

    void Slide()
    {
        if (!isGrounded) return;

        isSliding = true;
        if (anim != null) anim.SetBool("isSlide", true);

        if (playerCollider != null)
        {
            playerCollider.size = slideSize;
            playerCollider.offset = slideOffset;
        }
    }

    void StopSlide()
    {
        isSliding = false;
        if (anim != null) anim.SetBool("isSlide", false);

        if (playerCollider != null)
        {
            playerCollider.size = originalSize;
            playerCollider.offset = originalOffset;
        }
    }
}