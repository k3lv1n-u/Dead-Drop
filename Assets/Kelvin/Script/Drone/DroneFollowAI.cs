using UnityEngine;
using UnityEngine.UI;
public class DroneFollowAI : MonoBehaviour
{
    public float detectionRadius = 20f;  // How far the drone can detect targets
    public float moveSpeed = 5f;         // Movement speed of the drone
    public float rotationSpeed = 2f;     // How fast the drone rotates to face the target
    public string targetTag = "Target";  // Tag of the objects the drone will look for

    private Transform currentTarget;
    private float initialY;  // To store the initial Y position

    void Start()
    {
        // initialY = transform.position.y;  // Store the initial Y position when the game starts
        initialY = 8;  // Store the initial Y position when the game starts
        HoverEffect();

    }

    void Update()
    {
        // Hovering effect
        // HoverEffect();

        // If no target, find one
        if (currentTarget == null)
        {
            FindTarget();
        }
        else
        {
            MoveToTarget();
        }
    }

    void FindTarget()
    {
        // Find all objects with the "Target" tag
        GameObject[] targets = GameObject.FindGameObjectsWithTag(targetTag);
        float closestDistance = detectionRadius;
        Transform closestTarget = null;

        foreach (GameObject target in targets)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = target.transform;
            }
        }

        if (closestTarget != null)
        {
            currentTarget = closestTarget;
            Debug.Log("Target acquired: " + currentTarget.name);
        }
    }

    void MoveToTarget()
    {
        if (currentTarget != null)
        {
            Vector3 direction = (currentTarget.position - transform.position).normalized;
            direction.y = 0;  // Fix Y movement to keep it constant

            // Move towards the target
            transform.position += direction * moveSpeed * Time.deltaTime;

            // Rotate to face the target
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Perform raycast to check for obstacles ahead
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.forward, out hit, detectionRadius))
            {
                // If an obstacle is detected, rotate the flyer to avoid it
                Vector3 avoidDirection = Vector3.Cross(hit.normal, Vector3.up).normalized;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(avoidDirection), rotationSpeed * Time.deltaTime);
            }

            // Check if the drone reached close to the target
            if (Vector3.Distance(new Vector3(transform.position.x, 0, transform.position.z), new Vector3(currentTarget.position.x, 0, currentTarget.position.z)) < 1f)
            {
                Debug.Log("Target reached!");
                currentTarget = null;  // Reset target to search for the next one
            }
        }

    }

    void HoverEffect()
    {
        float hoverHeight = Mathf.Sin(Time.deltaTime * 2f) * 0.5f;  // Sine wave for smooth hover
        // float hoverHeight = 4;
        transform.position = new Vector3(transform.position.x, initialY + hoverHeight, transform.position.z);  // Keep Y hovering around the initial value
    }

}
