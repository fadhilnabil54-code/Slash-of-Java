using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Controller : MonoBehaviour
{
    // --- Movement settings ---
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    // --- Ground check settings ---
    [SerializeField] private float groundCheckSize = 0.5f;
    [SerializeField] private LayerMask groundLayer;

    // --- Dash settings ---
    [SerializeField] private float dashPower = 10f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    // --- Input ---
    [SerializeField] private float input;
    [SerializeField] private bool isGrounded;
    private float facingDirection = 1f;
    private bool canDash = true;
    private bool isDashing;

    // --- Components ---
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;

    private void Awake()
    {
        if (rb == null)
        {
            rb = GetComponentInParent<Rigidbody2D>();
        }

        if (groundCheck == null && transform.parent != null)
        {
            groundCheck = transform.parent.Find("Ground Check");
        }

        if (groundLayer == 0)
        {
            groundLayer = LayerMask.GetMask("Ground");
        }
    }

    private void FixedUpdate()
    {
        Movement();
        GroundCheck();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        input = ctx.ReadValue<float>();
        if (input != 0f)
        {
            facingDirection = Mathf.Sign(input);
        }
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && isGrounded && !isDashing)
        {
            rb.linearVelocityY = jumpForce;
        }
    }

    public void OnDash(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && canDash && !isDashing && rb != null)
        {
            StartCoroutine(Dash());
        }
    }

    private void Movement()
    {
        if (isDashing)
        {
            return;
        }

        rb.linearVelocityX = input * moveSpeed;
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(facingDirection * dashPower, 0f);

        yield return new WaitForSeconds(dashDuration);

        rb.gravityScale = originalGravity;
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private void GroundCheck()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckSize,
            groundLayer
        ) != null;
    }

    private void OnDrawGizmos()
    {
        if (groundCheck == null)
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckSize);
    }

}
