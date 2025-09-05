using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class SwitchCameraOnClick : MonoBehaviour
{
    // public GameObject Camera_Parent;
    // public Camera camera1;
    // public Camera camera2;
    // public Button switchButton;
    // public float transitionDuration = 2f;  // Duration of the transition

    // private bool isCamera1Active = true;  // Keep track of the active camera
    // private bool isTransitioning = false;  // To prevent multiple transitions at once

    // void Start()
    // {
    //     if (switchButton != null)
    //     {
    //         switchButton.onClick.AddListener(() =>
    //         {
    //             if (!isTransitioning)
    //                 StartCoroutine(SmoothSwitch());
    //         });
    //     }

    //     // Set initial active camera
    //     if (camera1 != null && camera2 != null)
    //     {
    //         camera1.enabled = true;
    //         camera2.enabled = false;
    //     }
    // }

    // IEnumerator SmoothSwitch()
    // {
    //     isTransitioning = true;

    //     // Determine which camera to switch to
    //     Camera fromCamera = isCamera1Active ? camera1 : camera2;
    //     Camera toCamera = isCamera1Active ? camera2 : camera1;

    //     // Activate the target camera to get its position/rotation but disable its rendering
    //     toCamera.enabled = false;
    //     toCamera.gameObject.SetActive(true);

    //     float elapsedTime = 0.5f;

    //     // Store start and end positions/rotations
    //     Vector3 startPos = Camera_Parent.transform.position;
    //     Quaternion startRot = Camera_Parent.transform.rotation;
    //     Vector3 endPos = toCamera.transform.position;
    //     Quaternion endRot = toCamera.transform.rotation;

    //     Debug.Log("Position: " + startPos);

    //     // Perform the transition
    //     while (elapsedTime < transitionDuration)
    //     {
    //         // float t = elapsedTime / transitionDuration;
    //         float t = 0.2f;
    //         // float smoothT = Mathf.SmoothStep(0, 1, t);

    //         // Camera_Parent.transform.position = Vector3.Lerp(startPos, endPos, smoothT);
    //         // Camera_Parent.transform.rotation = Quaternion.Slerp(startRot, endRot, smoothT);

    //         // Smooth interpolation
    //         toCamera.transform.position = Vector3.Lerp(startPos, endPos, t);
    //         toCamera.transform.rotation = Quaternion.Slerp(startRot, endRot, t);

    //         elapsedTime += Time.deltaTime;
    //         yield return null;
    //     }

    //     // Ensure final position/rotation is set
    //     Camera_Parent.transform.position = endPos;
    //     Camera_Parent.transform.rotation = endRot;

    //     // Disable the previous camera and enable the new one
    //     fromCamera.enabled = false;
    //     toCamera.enabled = true;

    //     isCamera1Active = !isCamera1Active;
    //     isTransitioning = false;

    //     Debug.Log("Camera switched smoothly.");
    // }

    public Camera camera1;
    public Camera camera2;
    public Button switchButton;
    public float transitionSpeed = 2.0f;  // Speed of the camera transition

    private bool isSwitching = false;
    private Camera currentCamera;

    void Start()
    {
        // Initially set the first camera as active
        camera1.gameObject.SetActive(true);
        camera2.gameObject.SetActive(false);
        currentCamera = camera1;

        // Add listener to the button
        switchButton.onClick.AddListener(SwitchCamera);
    }

    void Update()
    {
        // If a switch is in progress, interpolate the position and rotation of the cameras
        if (isSwitching)
        {
            currentCamera.transform.position = Vector3.Lerp(currentCamera.transform.position, 
                camera2.transform.position, Time.deltaTime * transitionSpeed);
            currentCamera.transform.rotation = Quaternion.Lerp(currentCamera.transform.rotation, 
                camera2.transform.rotation, Time.deltaTime * transitionSpeed);
            
            // If transition is complete, stop switching
            if (Vector3.Distance(currentCamera.transform.position, camera2.transform.position) < 0.1f)
            {
                isSwitching = false;
            }
        }
    }

    void SwitchCamera()
    {
        // Begin the camera switch process
        isSwitching = true;
        camera1.gameObject.SetActive(!camera1.gameObject.activeSelf);
        camera2.gameObject.SetActive(!camera2.gameObject.activeSelf);

        // Set the current camera to the active one
        currentCamera = camera1.gameObject.activeSelf ? camera1 : camera2;
    }
}
