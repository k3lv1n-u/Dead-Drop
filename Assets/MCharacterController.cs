
using AdvancedPeopleSystem;
using Invector.vCharacterController.TopDownShooter;
using Invector.vItemManager;
using RageRunGames.EasyFlyingSystem;
using TMPro;
using UnityEngine;

public class MCharacterController : MonoBehaviour
{
    public GameObject mainBody;
    public vInventory characterInventory;
    public vEquipArea characterEquipArea;
    public vItem characterGun;
    public vItemListData characterItemList;
    public vItemManager characterItemManager;
    public vItemManager characterItemReference;
    public GameObject Dron, DronCamera;
    public GameObject MainCamera;
    public Transform DronPos;
    public GameObject DronParent;
    public UnityEngine.UI.Toggle hasgun, hasdrone, viewMap;
    public static MCharacterController instance;
    public GameObject miniMapCamera;
    public GameObject totalMap,miniMap,showMapBtn;
    public TextMeshProUGUI coordinateX, coordinateY, totalMapX, totalMapY;
    public CharacterCustomization Character;
    //public RuntimeAnimatorController controller;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        initializeCharacter();
    }
    public void initializeCharacter()
    {
            Character.LoadCharacterFromFile(Application.streamingAssetsPath + "/Kelvin.json");
        //Destroy(Character.gameObject.transform.GetComponent<Animator>());
    }
    // Update is called once per frame
    //void Update()
    //{
    //    miniMapCamera.transform.position = mainBody.transform.position;
    //    coordinateX.text = mainBody.transform.position.x.ToString();
    //    coordinateY.text = mainBody.transform.position.z.ToString();
    //    totalMapX.text = mainBody.transform.position.x.ToString();
    //    totalMapY.text = mainBody.transform.position.z.ToString();
    //}
    public void EquipeGun()
    {
        if (hasgun.isOn)
        {
            characterItemManager.AddItem(new ItemReference(10));
        }
        else
        {
            characterItemManager.DestroyItem(characterItemManager.items[0]);
        }
        //characterGun = characterItemList.items[10];
        //characterEquipArea.onEquipItem.Invoke(characterEquipArea, characterGun);
        //onUnequipItem.Invoke(characterEquipArea, lastEquippedItem);
    }
    public void UnEquipeGun()
    {
        
    }

    public void UsingDron()
    {
        
        if (hasdrone.isOn)
        {
            DisableCharacterInput();
            MainCamera.SetActive(false);
            GameObject parent = Instantiate(new GameObject(), DronParent.transform);
            parent.transform.position = DronParent.transform.position;
            GameObject dronCamera = Instantiate(DronCamera, parent.transform);
            GameObject dron = Instantiate(Dron, parent.transform);
            dronCamera.GetComponent<CameraController>().target = dron.transform;
        }
        else
        {
            EnableCharacterInput();
            MainCamera.SetActive(true);
            DestroyImmediate(DronParent.transform.GetChild(0).gameObject);
        }
    }
    public void DisableCharacterInput()
    {
        this.GetComponent<vTopDownShooterInput>().horizontalInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().verticalInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().sprintInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().crouchInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().jumpInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().rollInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().rotateCameraXInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().rotateCameraYInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().cameraZoomInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().weakAttackInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().strongAttackInput.useInput = false;
        this.GetComponent<vTopDownShooterInput>().blockInput.useInput = false;
    }
    public void EnableCharacterInput()
    {
        this.GetComponent<vTopDownShooterInput>().horizontalInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().verticalInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().sprintInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().crouchInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().jumpInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().rollInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().rotateCameraXInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().rotateCameraYInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().cameraZoomInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().weakAttackInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().strongAttackInput.useInput = true;
        this.GetComponent<vTopDownShooterInput>().blockInput.useInput = true;
    }
    public void ViewTotalMap()
    {
        totalMap.gameObject.SetActive(true);
        miniMap.gameObject.SetActive(false);
        showMapBtn.SetActive(false);
    }
    public void ViewMiniMap()
    {
        totalMap.gameObject.SetActive(false);
        miniMap.gameObject.SetActive(true);
        showMapBtn.SetActive(true);
    }
}
