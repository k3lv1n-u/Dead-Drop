using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;  // The object the camera will follow
    public Vector3 offset = new Vector3(0, 5, -10); // Default camera offset
    public float followSpeed = 5f; // How fast the camera follows the target
    public float rotationSpeed = 5f; // How fast the camera rotates

    void FixedUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.fixedDeltaTime);

        Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }

}
