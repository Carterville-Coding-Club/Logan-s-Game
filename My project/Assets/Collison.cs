using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Runs once exactly when the two 2D colliders touch
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Hit an object named: " + collision.gameObject.name);

        // Example: Check if the hit object has a specific Tag
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Ouch! Took damage.");
        }
    }

    // Runs every single frame while the objects remain touching
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Useful for continuous effects like standing on lava
    }

    // Runs once exactly when the two objects separate
    private void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log("No longer touching the object.");
    }
}
