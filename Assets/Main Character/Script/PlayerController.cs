using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // --- Data ---
    [SerializeField] private PlayerData playerData;

    // --- Animator ---
    [SerializeField] private Animator animator;
    [SerializeField] private Transform gfx;
    private static readonly int SpeedHash = Animator.StringToHash("speed");
    
    // --- Ground check settings ---
    [SerializeField] private float groundCheckSize = 0.5f;
    [SerializeField] private LayerMask groundLayer;

    // --- State ---
    private enum Mode
    {
        Idle,
        Attack
    }

    [SerializeField] private Mode currentMode;
    [SerializeField] private float attackModeDuration = 3f;
    [SerializeField] private float currentDuration;

    // --- Attack ---
    private bool isAttacking;
    private static readonly int AttackHash = Animator.StringToHash("attack");
    private static readonly int AttackModeHash = Animator.StringToHash("attackMode");

    // --- Jump ---
    [SerializeField] private bool isJump;
    private bool isFall;
    [SerializeField] private float fallDuration = 1f;
    [SerializeField] private float currentFallDuration;
    private bool canLanding;
    private static readonly int LandingHash = Animator.StringToHash("landing");

    // --- Input ---
    [SerializeField] private float input;
    [SerializeField] private bool isGrounded;
    private float facingDirection = 1f;
    private bool canDash = true;
    private bool isDashing;
    [SerializeField] private float currentStamina;
    private bool isFacingRight = true;
    private static readonly int JumpHash = Animator.StringToHash("isJump");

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

        if (currentStamina != MaxStamina)
        {
            currentStamina = MaxStamina;
        }

        if (gfx == null)
        {
            gfx = gameObject.transform.parent.Find("Gfx");
        }

        if (animator == null)
        {
            animator = gfx.GetComponent<Animator>();
        }

        currentMode = Mode.Idle;
    }

    private void Update()
    {
        StaminaController();
        AnimationController();
        ModeController();
        Flip();
    }
    private void FixedUpdate()
    {
        Movement();
        GroundCheck();
        Jumping();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        input = ctx.ReadValue<float>();
        if (input != 0f)
        {
            facingDirection = Mathf.Sign(input);
        }
    }
    private void Movement()
    {
        if (isDashing)
        {
            return;
        }

        rb.linearVelocityX = input * MoveSpeed;
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && isGrounded && !isDashing)
        {
            isJump = true;
            rb.linearVelocityY = JumpForce;
        }
    }
    private void Jumping()
    {
        animator.SetBool(JumpHash, isJump);
        Debug.Log(currentFallDuration);
    }
    public void OnDash(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && canDash && !isDashing && rb != null && currentStamina >= DashStamina)
        {
            StartCoroutine(DashLaunch());
            Dash();
        }
    }
    private void Dash()
    {
        currentStamina = Mathf.Max(currentStamina - DashStamina, 0f);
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

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && !isAttacking && !isDashing && animator != null)
        {
            StartCoroutine(PerformAttack());
            ChangeMode(Mode.Attack);
            currentDuration = attackModeDuration;
        }
    }
    private IEnumerator PerformAttack()
    {
        isAttacking = true;
        animator.ResetTrigger(AttackHash);
        animator.SetTrigger(AttackHash);

        while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            yield return null;
        }

        while (animator.GetCurrentAnimatorStateInfo(0).IsName("Attack") ||
               animator.IsInTransition(0))
        {
            yield return null;
        }

        isAttacking = false;
    }
    private void ModeController()
    {
        if (animator == null)
            return;

        if (currentDuration > 0)
        {
            currentDuration = Mathf.Max(currentDuration - Time.deltaTime, 0);
        }
        else
            ChangeMode(Mode.Idle);

        animator.SetBool("attackMode", currentMode == Mode.Attack);
    }
    private void ChangeMode(Mode m)
    {
        if (m == currentMode)
        {
            return;
        }
        currentMode = m;
    }

    private void StaminaController()
    {
        if (currentStamina < MaxStamina)
            currentStamina = Mathf.Min(currentStamina += playerData.staminaRegeneration * Time.deltaTime, MaxStamina);
    }

    private void AnimationController()
    {
        animator.SetFloat(SpeedHash, Mathf.Abs(rb.linearVelocityX));
    }

    private void GroundCheck()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        bool wasGrounded = isGrounded;

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckSize,
            groundLayer
        ) != null;

        if (!isGrounded)
        {
            if (rb.linearVelocityY < 0)
            {
                isFall = true;
                currentFallDuration += Time.fixedDeltaTime;
            }
            if (currentFallDuration >= fallDuration)
            {
                canLanding = true;
            }
        }
        else
        {
            if (!wasGrounded && canLanding && animator != null)
            {
                animator.SetTrigger(LandingHash);
                canLanding = false;
            }

            if (rb.linearVelocityY <= 0.001f)
            {
                isJump = false;
            }
            isFall = false;
            currentFallDuration = 0f;
        }

    }

    private void Flip()
    {   
        Vector3 localScale;
        if(isFacingRight && facingDirection <0 || !isFacingRight&& facingDirection > 0)
        {
            isFacingRight = !isFacingRight;
            localScale = gfx.localScale;
            localScale.x *= -1;
            gfx.localScale = localScale;   
        }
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
