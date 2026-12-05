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
    private Animator anim; //Store a reference to
    private bool isGrounded;
    private bool blockedRight = false;
    private bool blockedLeft = false;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //Animator attached to our player
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        //Draws a tiny invisible circle at player's feet to check if it touches the ground layer
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        HorizontalInput = 0f;
        
        if (Keyboard.current != null)
        {
            //get the current x direction input from the keypress
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
                HorizontalInput = -1f;
            else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
                HorizontalInput = 1f;

            //Cancel horizontal input if blocked by an obstacle
            if (HorizontalInput > 0 && blockedRight) HorizontalInput = 0f;
            if (HorizontalInput < 0 && blockedLeft) HorizontalInput = 0f;   

            //Only allow jumping if isGrounded is true
            if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) && isGrounded)
            {
                rb.linearVelocity = new Vector2(0f, jumpForce);
            }
        }

        //Send HorizontalInput (-1, 0, or 1) to the Animator's MoveX parameter
        anim.SetFloat("MoveX", HorizontalInput);
    }

    //We don't want moving objects such as the scrolling log platform to push our character off screen
    void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.x < -0.5f) 
            {
                blockedRight = true;
            }
            
            if (contact.normal.x > 0.5f) 
            {
                blockedLeft = true;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        blockedRight = false;
        blockedLeft = false;
    }

    //Draw a green sphere to help debugging
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) {
            return;
        }
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }
}