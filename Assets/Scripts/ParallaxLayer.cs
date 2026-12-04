using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("Higher = faster (closer to player), Lower = slower (far in distance)")]
    public float scrollSpeed = 2f;

    private float length;
    private float startPos;

    void Start()
    {
        startPos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x / 3f;
    }

    void Update()
    {
        // Move opposite to player input (pressing Right scrolls world Left)
        float moveAmount = -PlayerMovement.HorizontalInput * scrollSpeed * Time.deltaTime;
        transform.position += new Vector3(moveAmount, 0f, 0f);

        // Seamlessly wrap around when shifted by one full sprite width
        if (transform.position.x <= startPos - length)
        {
            transform.position += new Vector3(length, 0f, 0f);
        }
        else if (transform.position.x >= startPos + length)
        {
            transform.position -= new Vector3(length, 0f, 0f);
        }
    }
}