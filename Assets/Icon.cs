using UnityEngine;
using UnityEngine.EventSystems;

public class Icon : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        MCharacterController.instance.DisableCharacterInput();
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if(MCharacterController.instance.hasdrone.isOn == false){

            MCharacterController.instance.EnableCharacterInput();
        }
    }
}
