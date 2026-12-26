using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerMovement2D : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;

    [Header("Horizontal Movement")]
    [SerializeField] private float maxMoveSpeed = 7f;
    [SerializeField] private float accelerationForce = 45f;
    [SerializeField] private float airAccelerationMultiplier = 0.55f;

    [Header("Damping / Inertia Feel")]
    [SerializeField] private float movingLinearDamping = 1.2f;
    [SerializeField] private float stoppingLinearDamping = 5.5f;
    [SerializeField] private float airLinearDamping = 0.4f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 11f;
    [SerializeField] private bool resetVerticalVelocityOnJump = true;
    [Tooltip("How long after walking off a ledge a jump still counts.")]
    [SerializeField, Min(0f)] private float coyoteTime = 0.1f;
    [Tooltip("How long before landing a jump press is remembered.")]
    [SerializeField, Min(0f)] private float jumpBufferTime = 0.1f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private float groundCheckRadius = 0.28f;
    [SerializeField] private float groundCheckDistance = 0.08f;
    [SerializeField] private LayerMask groundLayer;

    // The ground check reaches a little below the feet, so without this a double tap could jump twice.
    private const float MinTimeBetweenJumps = 0.15f;

    private Rigidbody2D rb;

    private float moveInput;
    private bool isGrounded;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private float jumpCooldownTimer;

    public bool IsGrounded => isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }

    private void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>().x;

        if (jumpAction.action.WasPressedThisFrame())
            jumpBufferTimer = jumpBufferTime + Time.fixedDeltaTime;
    }

    private void FixedUpdate()
    {
        CheckGrounded();
        ApplyDamping();
        ApplyHorizontalMovement();
        LimitHorizontalSpeed();
        ApplyJump();
    }

    private void CheckGrounded()
    {
        RaycastHit2D hit = Physics2D.CircleCast(
            GroundCheckOrigin,
            groundCheckRadius,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );

        isGrounded = hit.collider != null;
        coyoteTimer = isGrounded ? coyoteTime : coyoteTimer - Time.fixedDeltaTime;
    }

    private void ApplyDamping()
    {
        if (!isGrounded)
            rb.linearDamping = airLinearDamping;
        else
            rb.linearDamping = Mathf.Abs(moveInput) > 0.01f ? movingLinearDamping : stoppingLinearDamping;
    }

    private void ApplyHorizontalMovement()
    {
        if (Mathf.Abs(moveInput) <= 0.01f)
            return;

        float acceleration = isGrounded
            ? accelerationForce
            : accelerationForce * airAccelerationMultiplier;

        rb.AddForce(Vector2.right * (moveInput * acceleration), ForceMode2D.Force);
    }

    private void LimitHorizontalSpeed()
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.x = Mathf.Clamp(velocity.x, -maxMoveSpeed, maxMoveSpeed);
        rb.linearVelocity = velocity;
    }

    private void ApplyJump()
    {
        jumpCooldownTimer -= Time.fixedDeltaTime;

        bool wantsToJump = jumpBufferTimer > 0f;
        jumpBufferTimer -= Time.fixedDeltaTime;

        bool canJump = (isGrounded || coyoteTimer > 0f) && jumpCooldownTimer <= 0f;

        if (!wantsToJump || !canJump)
            return;

        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        jumpCooldownTimer = MinTimeBetweenJumps;

        if (resetVerticalVelocityOnJump)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private Vector2 GroundCheckOrigin =>
        groundCheckPoint != null ? groundCheckPoint.position : transform.position;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(GroundCheckOrigin + Vector2.down * groundCheckDistance, groundCheckRadius);
    }
}
