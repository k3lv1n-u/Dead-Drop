using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public UserInfo CurrentUser;
    public UserUI UserInterface;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize user
            CurrentUser = new UserInfo("Player1");
            CurrentUser.RestoreAll();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UserInterface.Initialize(CurrentUser);
    }

    // Example mission complete method
    public void CompleteMission(float difficultyMultiplier)
    {
        float baseXP = 50f;
        float xpReward = baseXP * difficultyMultiplier * CurrentUser.Level;
        UserInterface.ShowMissionComplete(xpReward);
    }
}