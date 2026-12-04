using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float jumpForce = 18f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;

    public static float HorizontalInput { get; private set; }

    private Rigidbody2D rb;
    private Animator anim; // 1. Store a reference to
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // 2. Grab the Animator attached to PlayerElf
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Draws a tiny invisible circle at PlayerElf's feet to check if it touches the Ground layer
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        HorizontalInput = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
                HorizontalInput = -1f;
            else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
                HorizontalInput = 1f;

            // Only allow jumping if isGrounded is true!
            if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) && isGrounded)
            {
                rb.linearVelocity = new Vector2(0f, jumpForce);
            }
        }

        // 3. Send HorizontalInput (-1, 0, or 1) to the Animator's MoveX parameter
        anim.SetFloat("MoveX", HorizontalInput);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) {
            return;
        }
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }
}