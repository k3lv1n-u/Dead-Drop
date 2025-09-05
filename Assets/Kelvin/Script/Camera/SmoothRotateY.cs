using UnityEngine;

public class SmoothRotateY : MonoBehaviour
{
    public float rotationSpeed = 100f; 
    public float minYAngle = -45f; 
    public float maxYAngle = 45f; 
    public float inertiaDampening = 5f;  

    private float currentYAngle = 130f;  
    private float currentRotationVelocity = 0f; 
    private bool isRotating = false;  

    void Update()
    {
        //if (Input.GetMouseButton(0) && ViewCharater.instance.canMove)
        //{
        //    isRotating = true;

           
        //    float mouseX = Input.GetAxis("Mouse X");

           
        //    currentRotationVelocity = mouseX * rotationSpeed;

           
        //    float desiredRotation = currentYAngle + currentRotationVelocity * Time.deltaTime;

        //    // Clamp the rotation within the limits
        //    currentYAngle = Mathf.Clamp(desiredRotation, minYAngle, maxYAngle);
        //}
        //else if (isRotating)
        //{
        //    // Gradually reduce the rotation velocity when the mouse is released
        //    currentRotationVelocity = Mathf.Lerp(currentRotationVelocity, 0, inertiaDampening * Time.deltaTime);

        //    // Apply the remaining rotation velocity
        //    float desiredRotation = currentYAngle + currentRotationVelocity * Time.deltaTime;

        //    // Clamp the rotation within the limits
        //    currentYAngle = Mathf.Clamp(desiredRotation, minYAngle, maxYAngle);

        //    // Stop rotation entirely if velocity becomes very small
        //    if (Mathf.Abs(currentRotationVelocity) < 0.01f)
        //    {
        //        isRotating = false;
        //        currentRotationVelocity = 0;
        //    }
        //}
        //transform.rotation = Quaternion.Euler(0, currentYAngle, 0);
    }
}
