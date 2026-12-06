using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyMovement : MonoBehaviour
{
    [Tooltip("How fast the enemy walks left on its own")]
    public float walkSpeed = 2f;

    [Tooltip("Must match your world/log scrollSpeed so the ground feels solid under him")]
    public float worldScrollSpeed = 5f;

    public float bounceForce = 12f;
    public float destroyX = -20f;
    public string startMenuSceneName = "TitleCard";
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    //Physics safe update method
    void FixedUpdate()
    {
        //Combines the enemy's own left walk speed with your player's world scroll speed
        float totalSpeedLeft = walkSpeed + (PlayerMovement.HorizontalInput * worldScrollSpeed);

        //Keeps his vertical velocity intact so gravity still works normally
        rb.linearVelocity = new Vector2(-totalSpeedLeft, rb.linearVelocity.y);

        //Clean up once he drifts far offscreen to the left
        if (rb.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //check if it is the player that bumped into the enemy
        if (collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                //Normal points downward (-1) so check if we are coming down from the top on the enemy
                //less than -0.5 gives us some leeway ex. less than -0.5 until -1
                if (contact.normal.y < -0.5f)
                {
                    //Give the player a bounce
                    Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                    if (playerRb != null)
                    {
                        //Overwrite the downward falling speed (y force) with an upward velocity on the Y axis
                        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
                    }
                    
                    //Destroy the enemy
                    Destroy(gameObject);
                    return;
                }
            }
            //If none of the contact points were on top of the head, the player hit the side 
            SceneManager.LoadScene(startMenuSceneName);
        }
    }
}