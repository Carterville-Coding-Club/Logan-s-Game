using UnityEngine;
using UnityEngine.InputSystem; // Required for Keyboard input

public class Move : MonoBehaviour 
{ 
    public float speed = 5f; 
    public float jumpForce = 12f; // Reduced from 24f slightly so your player doesn't fly off-screen!
    
    private Rigidbody2D rb; 
    private Collider2D coll;      
    private float horizontalInput; 
    private bool jumpRequested;    

    void Awake() 
    { 
        rb = GetComponent<Rigidbody2D>(); 
        coll = GetComponent<Collider2D>(); 
    } 

    void Update() 
    { 
        horizontalInput = 0f;

        if (Keyboard.current != null)
        {
            // Horizontal Movement
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1f;

            // Jump Input
            if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded())
            {
                jumpRequested = true;
            }
        }
    } 

    void FixedUpdate() 
    { 
        float yVelocity = rb.linearVelocity.y;

        if (jumpRequested)
        {
            yVelocity = jumpForce;
            jumpRequested = false; 
        }

        rb.linearVelocity = new Vector2(horizontalInput * speed, yVelocity); 
    } 
    private bool IsGrounded()
    {
        if (coll == null) return false;

        // Start the ray slightly BELOW the player's feet (coll.bounds.min.y)
        Vector2 rayStart = new Vector2(coll.bounds.center.x, coll.bounds.min.y - 0.02f);
        
        // Shoot a tiny ray downwards (only 0.05 units long)
        float rayLength = 0.05f;
        RaycastHit2D hit = Physics2D.Raycast(rayStart, Vector2.down, rayLength);

        // Draw an invisible line in the editor scene view to help you debug it
        Debug.DrawRay(rayStart, Vector2.down * rayLength, Color.red);

        // If it hits anything at all, it's the floor!
        return hit.collider != null;
    }
}