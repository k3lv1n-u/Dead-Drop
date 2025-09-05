using UnityEngine;

public class Menu : MonoBehaviour
{
    public static Menu instance;
    public GameObject menuScene;
    public GameObject mainMenu;
    public GameObject optionMenu;
    public GameObject saveMenu;
    public GameObject exitMenu;
    public GameObject cameraMain;
    public GameObject CharacterCustomizationUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void NewStartPlay()
    {
        menuScene.SetActive(false);
        cameraMain.GetComponent<Animation>().Play("firstSceneCameraMovement");  
    }
    public void ViewOption()
    {
        mainMenu.SetActive(false);
        optionMenu.SetActive(true);
    }
    public void ViewSave()
    {
        mainMenu.SetActive(false);
        saveMenu.SetActive(true);
    }
    public void ViewExit()
    {
        mainMenu.SetActive(false);
        exitMenu.SetActive(true);
    }
    public void BackMenu()
    {
        mainMenu.SetActive(true);
        saveMenu.SetActive(false);
        optionMenu.SetActive(false);
        exitMenu.SetActive(false);
    }
    public void Customization_Character()
    {
        CharacterCustomizationUI.SetActive(true);
    }
    public void ExitCharacterUI()
    {
        CharacterCustomizationUI.SetActive(false);

    }
}
