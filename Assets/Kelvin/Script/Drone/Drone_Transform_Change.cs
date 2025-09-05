using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Drone_Transform_Change : MonoBehaviour
{
    public GameObject movableObject;  // The object to move
    // public Vector3 newPosition = new Vector3(5, 0, 0);  // New position to move to
    public GameObject heightTarget;
    public Button moveButton;  // The UI Button

    IEnumerator MoveSmoothly()
    {
        Vector3 startPosition = movableObject.transform.position;
        Vector3 endPosition = heightTarget.transform.position;
        float elapsedTime = 0f;
        float duration = 2f;  // Duration of movement in seconds

        while (elapsedTime < duration)
        {
            movableObject.transform.position = Vector3.Lerp(startPosition, endPosition, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        movableObject.transform.position = endPosition;
    }

    void Start()
    {
        if (moveButton != null)
        {
            moveButton.onClick.AddListener(MoveObject);
        }
    }

    void MoveObject()
    {
        if (movableObject != null)
        {
            StartCoroutine(MoveSmoothly());
            Debug.Log("Object is moving...");
        }
    }

}
