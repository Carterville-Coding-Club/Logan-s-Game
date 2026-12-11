using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Setup")]
    public Transform target;       // Drag your Player object into this slot in the Inspector

    [Header("Settings")]
    public float smoothSpeed = 5f; // Adjust this to make the camera tracking tighter or smoother
    public float xOffset = 0f;     // Change this if you want the camera to look slightly ahead of the player

    private float fixedY;          // Stores the initial height of the camera
    private float fixedZ;          // Stores the initial depth of the camera

    void Start()
    {
        // Remember the starting height and depth of your camera
        fixedY = transform.position.y;
        fixedZ = transform.position.z;
    }

    void LateUpdate() // LateUpdate runs after character movement, keeping the camera smooth and jitter-free
    {
        if (target == null) return;

        // Calculate the target position (Only changing X, keeping Y and Z frozen)
        float targetX = target.position.x + xOffset;
        Vector3 targetPosition = new Vector3(targetX, fixedY, fixedZ);

        // Linearly interpolate (Lerp) towards the target position for smooth motion
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}
