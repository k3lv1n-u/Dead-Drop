using AdvancedPeopleSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CreateTreasureByMission : MonoBehaviour
{
    public MCharacterController Male, Female;
    public GameObject ShaderManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (CharacterCustomization.GetHumanType(Application.streamingAssetsPath + "/Kelvin.json").settingsName == "MaleSettings")
        {
            Female.gameObject.SetActive(false);
            Male.gameObject.SetActive(true);
        }
        else
        {
            Male.gameObject.SetActive(false);
            Female.gameObject.SetActive(true);
        }
        ShaderManager.SetActive(true);
        foreach (Mission mission in MissionManager.Instance.currentMission.missions)
        {
            print($"{mission.targetScene} : {SceneManager.GetActiveScene().name}");
            if(mission.targetScene == SceneManager.GetActiveScene().name)
            {
                Instantiate(mission.treasurePrefab, mission.treasurePosition, Quaternion.identity);
            }
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
