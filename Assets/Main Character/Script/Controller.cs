using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Controller : MonoBehaviour
{
    // --- Data ---
    [SerializeField] private PlayerData playerData;

    // --- Ground check settings ---
    [SerializeField] private float groundCheckSize = 0.5f;
    [SerializeField] private LayerMask groundLayer;

    // --- Input ---
    [SerializeField] private float input;
    [SerializeField] private bool isGrounded;
    private float facingDirection = 1f;
    private bool canDash = true;
    private bool isDashing;
    private float currentStamina;
   

    // --- Components ---
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;

    private float MoveSpeed => playerData != null ? playerData.moveSpeed : 5f;
    private float JumpForce => playerData != null ? playerData.jumpForce : 5f;
    private float DashPower => playerData != null ? playerData.dashPower : 10f;
    private float DashDuration => playerData != null ? playerData.dashDuration : 0.2f;
    private float DashCooldown => playerData != null ? playerData.dashCooldown : 1f;
    public int MaxStamina => playerData != null ? playerData.maxStamina : 100;
    private int DashStamina => playerData != null ? playerData.dashStamina : 10;
    public float CurrentStamina => currentStamina;

    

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

        if (playerData == null)
        {
            Debug.LogWarning("PlayerData belum dipasang di Controller. Menggunakan nilai default.", this);
        }

        if(currentStamina != MaxStamina)
        {
            currentStamina = MaxStamina;
        }
    }

    private void FixedUpdate()
    {
        Movement();
        GroundCheck();
    }
    private void Update()
    {
        StaminaController();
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
            rb.linearVelocityY = JumpForce;
        }
    }

    public void OnDash(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && canDash && !isDashing && rb != null)
        {
            StartCoroutine(DashLaunch());
            Dash();
        }
    }
    private void StaminaController()
    {
        if (currentStamina != MaxStamina)
            currentStamina += playerData.staminaRegeneration * Time.deltaTime;
    }
    private void Movement()
    {
        if (isDashing)
        {
            return;
        }

        rb.linearVelocityX = input * MoveSpeed;
    }
    private void Dash()
    {
        currentStamina -= DashStamina;
    }
    private IEnumerator DashLaunch()
    {
        canDash = false;
        isDashing = true;

        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(facingDirection * DashPower, 0f);

        yield return new WaitForSeconds(DashDuration);

        rb.gravityScale = originalGravity;
        isDashing = false;

        yield return new WaitForSeconds(DashCooldown);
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
