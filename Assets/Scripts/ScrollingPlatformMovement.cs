using UnityEngine;
using UnityEngine.InputSystem;

public class ScrollingPlatform : MonoBehaviour
{
    public float scrollSpeed = 5f;
    public float destroyX = -20f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        //Physics safe update method on rigidbody for scrolling platform
        float moveAmount = -PlayerMovement.HorizontalInput * scrollSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + new Vector2(moveAmount, 0f));

        //Automatically remove the log once it goes far offscreen to the left
        if (rb.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}