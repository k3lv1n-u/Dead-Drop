using UnityEngine;

public class SmoothDroneTargetFinderWithHover : MonoBehaviour
{
    public Transform target;  // The target the drone is searching for
    public float detectionRange = 50f;  // Range to detect the target
    public float speed = 5f;  // Speed of the drone's movement
    public float hoverHeight = 2f;  // Height to maintain above the ground
    public float hoverForce = 10f;  // Hover force to simulate levitation
    public float stabilizingSpeed = 3f;  // Speed at which the drone stabilizes
    public float smoothSpeed = 0.1f;  // Smooth factor for easing movement towards the target

    private Rigidbody rb;  // Rigidbody for the hover effect

    void Start()
    {
        // Get the Rigidbody component to apply physics for hover
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Raycast to detect if the target is in range
        RaycastHit hit;
        if (target != null)
        {
            Vector3 directionToTarget = target.position - transform.position;
            float distance = directionToTarget.magnitude;

            if (distance <= detectionRange)
            {
                // Raycast to check if the drone is clear to move towards the target
                if (Physics.Raycast(transform.position, directionToTarget.normalized, out hit, detectionRange))
                {
                    if (hit.transform == target)
                    {
                        // Smoothly move the drone towards the target
                        SmoothMoveTowardsTarget(directionToTarget);
                    }
                }
            }
        }

        // Apply hover effect to maintain constant height above the ground
        ApplyHoverEffect();
    }

    // Smooth function to move the drone towards the target
    private void SmoothMoveTowardsTarget(Vector3 direction)
    {
        // Smooth the movement by interpolating towards the target position
        Vector3 desiredPosition = Vector3.Lerp(transform.position, target.position, smoothSpeed);
        Vector3 directionToDesiredPosition = (desiredPosition - transform.position).normalized;

        // Move the drone in the direction of the target, but with smooth interpolation
        rb.linearVelocity = new Vector3(directionToDesiredPosition.x * speed, rb.linearVelocity.y, directionToDesiredPosition.z * speed);
    }

    // Function to simulate hover effect
    private void ApplyHoverEffect()
    {
        RaycastHit hit;

        // Raycast downward to detect the ground and maintain hover height
        if (Physics.Raycast(transform.position, Vector3.down, out hit, hoverHeight + 1f))
        {
            float currentHeight = hit.distance;

            // Calculate the difference between desired hover height and current height
            float hoverDifference = hoverHeight - currentHeight;

            // Apply force to the drone to stabilize its height
            rb.AddForce(Vector3.up * hoverForce * hoverDifference);
        }
        else
        {
            // If no ground is detected, apply a force to prevent falling
            rb.AddForce(Vector3.up * hoverForce);
        }
    }
}
