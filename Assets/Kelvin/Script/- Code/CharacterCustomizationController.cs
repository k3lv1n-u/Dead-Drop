using AdvancedPeopleSystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharacterCustomizationController : MonoBehaviour
{
    public static CharacterCustomizationController instance;
    public CharacterCustomization Character;
    public void Awake()
    {
        instance = this;
        //Menu.instance.CharacterCustomizationUI.GetComponent<UIControllerDEMO>().CharacterCustomization = Character;
    }
    public void GotoHome()
    {
        bl_SceneLoaderManager.LoadScene("House");
    }
}
