
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    public Rigidbody2D rb;
    public Animator anim;

    private bool isGrounded;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        Movement();
        Jump();
    }

    void Movement()
    {
        float speedX = 0f;

        if (Keyboard.current.aKey.isPressed)
        {
            if (Keyboard.current.leftShiftKey.isPressed)
                moveSpeed = 20f;
            else
            {
                moveSpeed = 10f;
            }
            speedX = -moveSpeed;
            transform.localScale = new Vector3(-1, 1, 1);
            anim.SetBool("running", true);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            if (Keyboard.current.leftShiftKey.isPressed)
                    moveSpeed = 20f;
                else
                {
                    moveSpeed = 10f;
                }
            speedX = moveSpeed;
            transform.localScale = new Vector3(1, 1, 1);
            anim.SetBool("running", true);
        }
        else
        {
            anim.SetBool("running", false);
        }
        rb.linearVelocity = new Vector2(
            speedX,
            rb.linearVelocity.y
        );
    }

    void Jump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            isGrounded = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
