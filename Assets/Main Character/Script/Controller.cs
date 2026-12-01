using UnityEngine.InputSystem;
using UnityEngine;

public class Controller : MonoBehaviour
{
    // variabel stats
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    // variabel input
    [SerializeField] private float input;

    // variabel komponen
    [SerializeField] private Rigidbody2D rb;


    private void FixedUpdate()
    {
        Movement();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        input = ctx.ReadValue<float>();
    }
    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            rb.linearVelocityY = jumpForce;
        }
    }
    private void Movement()
    {
        rb.linearVelocityX = input * moveSpeed;
    }
    
    

}
